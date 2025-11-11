using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class change_color : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] MarkerManager mm;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(mm.visit[0] != null)
        {
            for(int i = 0; i < mm.visit.Count; i++)
            {
                Vector3 pos =this. GetComponent<RectTransform>().anchoredPosition;
                if (Vector3.Distance(pos, mm.visit[i]) < 3)
                {
                    GetComponent<Image>().color = new Color32(242, 108, 216, 255 );
                }
            }
        }
    }
}
