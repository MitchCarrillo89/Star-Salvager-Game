using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipController : MonoBehaviour
{
    public GameObject collector;
    // Start is called before the first frame update

    private Boolean Fo = false;
    private Boolean Le = false;
    private Boolean Ri = false;
    private Boolean Ba = false;

    public void collect()
    {
        GameObject collection = Instantiate(collector, new Vector3(transform.position.x, transform.position.y, transform.position.z),
            transform.rotation);
        collection.transform.parent = gameObject.transform;
        collection.transform.localPosition =
            new Vector3(1.51f, 1.9f, -12.66f);
    }
    
    public void forwardOn()
    {
        Fo = true;
    }
    
    public void forwardOff()
    {
        Fo = false;
    }
    public void backwardOn()
    {
        Ba = true;
    }
    
    public void backwardOff()
    {
        Ba = false;
    }
    
    public void leftOn()
    {
        Le = true;
    }
    
    public void leftOff()
    {
        Le = false;
    }
    
    public void rightOn()
    {
        Ri = true;
    }
    
    public void rightOff()
    {
        Ri = false;
    }
    private void FixedUpdate()
    {
        if (Fo)
        {
            transform.Translate(0,0,-0.5f);
        }

        if (Ba)
        {
            transform.Translate(0,0,0.5f);
        }

        if (Le)
        {
            transform.Rotate(Vector3.down,1);
        }

        if (Ri)
        {
            transform.Rotate(Vector3.up,1);
        }

        /*
        if (Input.GetKey(KeyCode.Space))
        {
            transform.position = new Vector3(transform.position.x,transform.position.y + 0.5f,transform.position.z);
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            transform.position = new Vector3(transform.position.x,transform.position.y - 0.5f,transform.position.z);
        }
        */


    }
}
