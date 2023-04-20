using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShakeScript : MonoBehaviour
{
    public bool shouldShake = false;
    public float shakeSpeed = 1.0f;
    public float shakeAngle = 10.0f;

    private float shakeTimer = 0.0f;
    private Quaternion originalRotation;

    // Start is called before the first frame update
    void Start()
    {
        //originalRotation = transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        

        if (shouldShake)
        {
            // Calculate the shake rotation
            float shakeAmount = Mathf.Sin(shakeTimer * shakeSpeed) * shakeAngle;
            Quaternion shakeRotation = Quaternion.Euler(0.0f, shakeAmount, 0.0f);

            // Apply the shake rotation
            transform.localRotation = originalRotation * shakeRotation;

            // Increment the shake timer
            shakeTimer += Time.deltaTime;
            originalRotation = transform.localRotation;
        }
        else
        {
            // Reset to original rotation
            originalRotation = transform.localRotation;
            shakeTimer = 0.0f;
        }
    }
}
