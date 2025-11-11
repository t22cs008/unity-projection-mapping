using OpenCvSharp;
using OpenCvSharp.Demo;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cam_tr : WebCamera
{
    [SerializeField] private float Threshold = 150f;
    [SerializeField] private bool ShowProcessing = true;
    [SerializeField] private float MinArea = 2000f;
    [SerializeField] private int MarkSize = 5;
    //[SerializeField] private MarkerManager mm;

    private Mat image;
    private Mat gray = new Mat();
    private Mat binary = new Mat();

    private List<Vector3> cup_pos = new List<Vector3>();
    private int before_cup_num = 0;

    protected override bool ProcessTexture(WebCamTexture input, ref Texture2D output)
    {
        image = OpenCvSharp.Unity.TextureToMat(input);
        Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);

        // 二値化
        Cv2.Threshold(gray, binary, Threshold, 255, ThresholdTypes.Binary);

        // ノイズ除去（開閉処理）
        Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new OpenCvSharp.Size(5, 5));
        Cv2.MorphologyEx(binary, binary, MorphTypes.Open, kernel);
        Cv2.MorphologyEx(binary, binary, MorphTypes.Close, kernel);

        // --- 距離変換 ---
        Mat dist = new Mat();
        Cv2.DistanceTransform(binary, dist, DistanceTypes.L2, DistanceMaskSize.Mask5);
        Cv2.Normalize(dist, dist, 0, 1.0, NormTypes.MinMax);

        // --- 局所最大値を検出 ---
        Mat dist8u = new Mat();
        dist.ConvertTo(dist8u, MatType.CV_8U, 255);

        // 二値化してピーク位置を抽出
        Mat localMax = new Mat();
        Cv2.Threshold(dist, localMax, 0.5, 1.0, ThresholdTypes.Binary);
        localMax.ConvertTo(localMax, MatType.CV_8U, 255);

        // 各ピーク（紙コップの重心候補）を検出
        Point[][] contours;
        HierarchyIndex[] hierarchy;
        Cv2.FindContours(localMax, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

        int index = 0;
        List<Vector3> cup_pos = new List<Vector3>();
        Vector3 pos;
        foreach (var contour in contours)
        {
            Moments m = Cv2.Moments(contour);
            if (m.M00 == 0) continue;
            int cx = (int)(m.M10 / m.M00);
            int cy = (int)(m.M01 / m.M00);

            // 重心を描画
            Cv2.Circle(image, new Point(cx, cy), MarkSize, new Scalar(0, 0, 255), -1);
            Cv2.PutText(image, $"Cup {++index}", new Point(cx + 10, cy),
                        HersheyFonts.HersheySimplex, 0.5, new Scalar(255, 0, 0), 1);

            
            pos.x = cx - 320;
            pos.y = 240 - cy;
            pos.z = 0;

            cup_pos.Add(pos);
            //Debug.Log($"[Cup {index}] Center = ({cup_pos[index].x},{cup_pos[index].y})");
        }

        MarkerManager mm = FindObjectOfType<MarkerManager>();
        mm.cup_num = index;
        mm.cup_pos = new List<Vector3>(cup_pos);

        if(before_cup_num != index)
        {
           //mm.cup = mm.FindRightIndex();
        }

        //marker.clone_marker_pos(cup_pos);

        // 表示
        if (output == null)
            output = OpenCvSharp.Unity.MatToTexture(ShowProcessing ? image : binary);
        else
            OpenCvSharp.Unity.MatToTexture(ShowProcessing ? image : binary, output);

        return true;
    }
}
