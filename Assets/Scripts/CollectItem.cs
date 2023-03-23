using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class CollectItem : MonoBehaviour
{
    public int delay = 1;
    private void FixedUpdate()
    {
        if (delay > 0)
        {
            delay--;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals("Collectable"))
        {
            Destroy(other.gameObject);
        }
    }
}
