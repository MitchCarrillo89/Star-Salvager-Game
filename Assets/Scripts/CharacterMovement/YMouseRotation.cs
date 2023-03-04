using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YMouseRotation : MonoBehaviour
{
    public Vector2 yAxisMouse;
    public float firstDegrees;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        yAxisMouse.y = Input.GetAxis("Mouse Y") * firstDegrees ;
        transform.Rotate(Vector3.right, -yAxisMouse.y/100);
    }
}
