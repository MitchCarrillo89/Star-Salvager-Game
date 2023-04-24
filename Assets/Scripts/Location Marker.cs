using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocationMarker : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            ShipController ship = other.gameObject.GetComponent<ShipController>();
            ship.currLocation = name;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals("Player"))
        {
            ShipController ship = other.gameObject.GetComponent<ShipController>();
            ship.currLocation = name;
        }
    }
}
