using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class CollectItem : MonoBehaviour
{
    private ShipController ship;
    private void Start()
    {
        
        ship = GameObject.FindGameObjectWithTag("Player").GetComponent<ShipController>();
    }

    public float delay = 20f;
    private void FixedUpdate()
    {
        if (delay > 0)
        {
            delay-=Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (other.gameObject.tag.Equals("Collectable"))
        {
            Destroy(other.gameObject.transform.parent.gameObject);
            ShipController ship = player.GetComponent<ShipController>();
            ship.found++;

        }
    }
}
