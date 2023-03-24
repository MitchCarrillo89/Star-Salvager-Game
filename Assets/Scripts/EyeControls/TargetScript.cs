using UnityEngine;

public class TargetScript: MonoBehaviour
{
    public bool hasChanged = false;

    private void Update()
    {
        // Set hasChanged to true if the position has changed
        if (transform.hasChanged)
        {
            hasChanged = true;
            transform.hasChanged = false;
        }
    }
}
