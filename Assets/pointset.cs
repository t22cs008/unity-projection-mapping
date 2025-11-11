using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIWorldMarkerManager : MonoBehaviour
{
    [SerializeField] private Canvas targetCanvas;      // World Space or Camera Space Canvas
    [SerializeField] private Image markerPrefab;       // 配置するUIマーカー(Image)
    [SerializeField] private Camera worldCamera;       // ワールド空間を投影するカメラ

    private List<Image> markers = new List<Image>();

    /// <summary>
    /// ワールド座標のリストをCanvasローカル座標に変換してマーカーを配置
    /// </summary>
    public void UpdateMarkers(List<Vector3> worldPositions)
    {
        if (worldPositions == null || worldPositions.Count == 0) return;

        RectTransform canvasRect = targetCanvas.transform as RectTransform;

        // マーカー数を調整
        while (markers.Count < worldPositions.Count)
        {
            Image newMarker = Instantiate(markerPrefab, targetCanvas.transform);
            markers.Add(newMarker);
        }

        // 各ワールド座標をCanvas上に配置
        for (int i = 0; i < worldPositions.Count; i++)
        {
            markers[i].gameObject.SetActive(true);

            Vector3 worldPos = markers[i].GetComponent<RectTransform>().anchoredPosition;
            worldPos = worldPositions[i];
            markers[i].GetComponent<RectTransform>().anchoredPosition = worldPos;
        }

        // 余分なマーカーを非表示
        for (int i = worldPositions.Count; i < markers.Count; i++)
            markers[i].gameObject.SetActive(false);
    }
}


