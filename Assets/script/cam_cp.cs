using UnityEngine;
using UnityEngine.UI;
using OpenCvSharp;
using System.Collections.Generic;

public class CupCenterEstimator : MonoBehaviour
{
    public RawImage display;       // ← インスペクタに RawImage を割り当てる
    private WebCamTexture webcam;  // カメラ入力
    private Texture2D outputTex;   // 表示用テクスチャ

    void Start()
    {
        // --- カメラ初期化 ---
        if (WebCamTexture.devices.Length == 0)
        {
            Debug.LogError("Webカメラが見つかりません。");
            return;
        }

        webcam = new WebCamTexture(WebCamTexture.devices[1].name, 1280, 720);
        webcam.Play();

        // --- 出力テクスチャの初期化 ---
        outputTex = new Texture2D(webcam.width, webcam.height, TextureFormat.RGBA32, false);
        display.texture = outputTex;
        display.rectTransform.sizeDelta = new Vector2(webcam.width, webcam.height);
        Debug.Log("Webカメラを開始しました。");
    }

    void Update()
    {
        if (webcam == null || !webcam.isPlaying || !webcam.didUpdateThisFrame)
            return;

        // Step 1: カメラ画像をMatに変換
        Mat frame = OpenCvSharp.Unity.TextureToMat(webcam);
        if (frame.Empty()) return;

        // Step 2: グレースケール + 二値化
        Mat gray = new Mat();
        Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.GaussianBlur(gray, gray, new Size(5, 5), 0);
        Cv2.Threshold(gray, gray, 120, 255, ThresholdTypes.BinaryInv);

        // Step 3: モルフォロジーでノイズ除去
        Mat kernel = Cv2.GetStructuringElement(MorphShapes.Ellipse, new Size(3, 3));
        Cv2.MorphologyEx(gray, gray, MorphTypes.Open, kernel);
        Cv2.MorphologyEx(gray, gray, MorphTypes.Close, kernel);

        // Step 4: 距離変換
        Mat dist = new Mat();
        Cv2.DistanceTransform(gray, dist, DistanceTypes.L2, DistanceMaskSize.Mask3);
        Cv2.Normalize(dist, dist, 0, 1.0, NormTypes.MinMax);

        // Step 5: 局所極大点を抽出（InRangeで比較）
        Mat dist8u = new Mat();
        dist.ConvertTo(dist8u, MatType.CV_8U, 255);
        Mat dilated = new Mat();
        Cv2.Dilate(dist8u, dilated, kernel);
        Mat localMax = new Mat();
        Cv2.InRange(dist8u, dilated, dilated, localMax);

        // Step 6: 小さいノイズを削除
        Mat sureFg = new Mat();
        Cv2.Threshold(dist, sureFg, 0.6, 1.0, ThresholdTypes.Binary);
        sureFg.ConvertTo(sureFg, MatType.CV_8U);
        Cv2.BitwiseAnd(localMax, sureFg, localMax);

        // Step 7: ConnectedComponents で中心検出
        Mat labels = new Mat();
        int nLabels = Cv2.ConnectedComponents(localMax, labels);
        List<Point> centers = new List<Point>();

        for (int i = 1; i < nLabels; i++)
        {
            Mat mask = new Mat();
            Cv2.InRange(labels, new Scalar(i), new Scalar(i), mask);
            Moments m = Cv2.Moments(mask, true);
            if (m.M00 > 0)
            {
                int cx = (int)(m.M10 / m.M00);
                int cy = (int)(m.M01 / m.M00);
                centers.Add(new Point(cx, cy));
            }
            mask.Dispose();
        }

        // Step 8: 検出結果を描画
        foreach (var c in centers)
        {
            Cv2.Circle(frame, c, 8, new Scalar(0, 0, 255), -1);
            Cv2.PutText(frame, "Cup", new Point(c.X - 20, c.Y - 10),
                HersheyFonts.HersheySimplex, 0.5, new Scalar(255, 255, 255), 1);
        }

        // Step 9: Unityに転送して表示
        OpenCvSharp.Unity.MatToTexture(frame, outputTex);
        display.texture = outputTex;

        // リソース開放
        frame.Dispose();
        gray.Dispose();
        dist.Dispose();
        dist8u.Dispose();
        dilated.Dispose();
        localMax.Dispose();
        sureFg.Dispose();
        labels.Dispose();
        kernel.Dispose();
    }

    void OnDestroy()
    {
        if (webcam != null)
        {
            webcam.Stop();
            Destroy(webcam);
        }
    }
}

