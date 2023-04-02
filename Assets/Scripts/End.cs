using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class End : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag.Equals("Player") && other.gameObject.GetComponent<ShipController>().total == other.gameObject.GetComponent<ShipController>().found)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
