using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class move_canvas : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] public TMP_Text text;
    private Vector3 pos = new Vector3();
    void Start()
    {
        pos = this.GetComponent<RectTransform>().anchoredPosition;
        pos.x = -36f;
        pos.y = -72f;
        pos.z = 233f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))//左に移動
        {
            pos.x += -1.0f;
        }

        if (Input.GetKey(KeyCode.RightArrow))//右に移動
        {
            pos.x += 1.0f;
        }

        if (Input.GetKey(KeyCode.UpArrow))//上に移動
        {
            pos.y += 1.0f;
        }

        if (Input.GetKey(KeyCode.DownArrow))//下に移動
        {
            pos.y += -1.0f;
        }

        if (Input.GetKey(KeyCode.LeftShift))//奥に移動
        {
            Debug.Log("AAA");
            pos.z += 1.0f;
        }

        if (Input.GetKey(KeyCode.LeftControl))//手前に移動
        {
            Debug.Log("BBB");
            pos.z += -1.0f;
        }

        if (Input.GetKeyDown(KeyCode.Space))//座標取り出し
        {
            text.text = $"{pos.x},{pos.y},{pos.z}";
        }

        this.GetComponent<RectTransform>().anchoredPosition3D = pos;
    }
}
