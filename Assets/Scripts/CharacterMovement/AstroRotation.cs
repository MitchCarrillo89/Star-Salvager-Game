using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AstroRotation : MonoBehaviour
{
    
    public GameObject astroMen;
    public float xAxisMouse, mouseSpeed;
    public float firstDegrees;
    public float basePositionX, basePositionZ;
   
    // Start is called before the first frame update
    void Start()
    {
        
        basePositionX = astroMen.transform.position.x;
        basePositionZ = astroMen.transform.position.z;

        
    }

    // Update is called once per frame
    void Update()
    {
        basePositionX = astroMen.transform.position.x;
        basePositionZ = astroMen.transform.position.z;
         
        xAxisMouse += Input.GetAxis("Mouse X")  * firstDegrees;
        transform.rotation = Quaternion.Euler(0, xAxisMouse , 0);
        
        

    }
}
