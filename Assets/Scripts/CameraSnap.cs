using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSnap : MonoBehaviour
{
    private int rotationRemaining;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (rotationRemaining > 0)
        {
            rotationRemaining-=2;
            transform.Rotate(Vector3.up,2);
        }
        if (rotationRemaining < 0)
        {
            rotationRemaining+=2;
            transform.Rotate(Vector3.up,-2);
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            rotationRemaining += 60;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            rotationRemaining -= 60;
        }
    }

    private void FixedUpdate()
    {
        
        /*
        
        */
    }
}
