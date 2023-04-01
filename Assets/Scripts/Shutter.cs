using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shutter : MonoBehaviour
{
    public void toggleWindow()
    {
        Boolean windowStatus = gameObject.GetComponent<MeshRenderer>().enabled;
        gameObject.GetComponent<MeshRenderer>().enabled = !windowStatus;
    }
}
