using OpenCvSharp;
using OpenCvSharp.Demo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class cam : WebCamera
{
    [SerializeField] private FlipMode ImageFlip; //反転モード
    [SerializeField] private float Treshold = 150f; //画像処理の閾値
    [SerializeField] private bool ShowprocessingImage = true; //処理画像の表示
    [SerializeField] private float MinArea = 2000f; //認識する領域の最小値
    [SerializeField] private int ShadeThickness = 2; //輪郭線の太さ

    private Mat image; //Webカメラからの入力
    private Mat processimage = new Mat();//処理後の画像
    private Mat binary = new Mat();//二値化画像
    private bool isCupDetected = false; //コップが検出されているかどうか
    private Point[][] countours; //画像から検出される輪郭
    private HierarchyIndex[] hierarchy; //輪郭の階層情報
    private List<Point> cupCenters = new List<Point>(); //現在のフレームで検出


    protected override bool ProcessTexture(WebCamTexture input, ref Texture2D output)
    {
        //Webカメラ→Matに
        image = OpenCvSharp.Unity.TextureToMat(input);
        //画像反転
        //Cv2.Flip(image, image, ImageFlip);
        //グレースケールに変換
        Cv2.CvtColor(image, processimage, ColorConversionCodes.BGR2GRAY);
        //二値化
        Cv2.Threshold(processimage, binary, Treshold, 255, ThresholdTypes.Binary);
        //輪郭を見つける
        Cv2.FindContours(binary, out countours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
        //複数の中心点を格納するリストの作成
        cupCenters.Clear(); //現在フレームの中心点のリストをリセット

        foreach (var contour in countours)
        {
            double area = Cv2.ContourArea(contour);
            if (area < MinArea)
                continue;

            //輪郭の描写
            Cv2.DrawContours(image, new[] { contour }, -1, new Scalar(0.255, 0), ShadeThickness);
            //重心の計算
            Moments m = Cv2.Moments(contour);
            if (m.M00 != 0)
            {
                int cx = (int)(m.M10 / m.M00);
                int cy = (int)(m.M01 / m.M00);
                cupCenters.Add(new Point(cx, cy));

                //中心点を描画
                Cv2.Circle(image, new Point(cx, cy), 5, new Scalar(0, 0, 255), -1);
                Cv2.PutText(image, $"({cx},{cy})", new Point(cx + 10, cy), HersheyFonts.HersheySimplex, 0.6f, new Scalar(255, 0, 0), 1);

                //Unityコンソールに出力
                Debug.Log($"Contour center({cx},{cy}),area:{area:F1}");
            }
        }

        if (output == null)
            output = OpenCvSharp.Unity.MatToTexture(ShowprocessingImage ? binary : image);
        else
            OpenCvSharp.Unity.MatToTexture(ShowprocessingImage ? binary : image, output);

        return true;
    }
}

