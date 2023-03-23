using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSnap : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            transform.Rotate(Vector3.up,75);
        }
        
        else if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            transform.Rotate(Vector3.up,-75);
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            transform.Rotate(Vector3.down,75);
        }
        else if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            transform.Rotate(Vector3.down,-75);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            transform.Rotate(Vector3.down,180);
        }
    }

    private void FixedUpdate()
    {
        
        /*
        
        */
    }
}
