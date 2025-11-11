using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class moveraw : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            Debug.Log("AAA");
            transform.SetAsFirstSibling();
        }

        if (Input.GetKeyDown(KeyCode.F2))
        {

            Debug.Log("BBB");
            transform.SetSiblingIndex(1);
        }
    }
}
