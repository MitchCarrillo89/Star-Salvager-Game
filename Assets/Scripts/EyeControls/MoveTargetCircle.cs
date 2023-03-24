using UnityEngine;

public class MoveTargetCircle : MonoBehaviour
{
    public float radius = 5f; // radius of the circle
    public float speed = 2f; // speed of the target object

    private Vector3 center; // center of the circle
    private float angle = 0f; // current angle of the target object

    private void Start()
    {
        center = transform.position; // set center of circle to target object's initial position
    }

    private void Update()
    {
        // calculate new position on circle based on angle
        Vector3 newPos = new Vector3(
            center.x + radius * Mathf.Cos(angle * Mathf.Deg2Rad),
            center.y,
            center.z + radius * Mathf.Sin(angle * Mathf.Deg2Rad)
        );

        // move target object to new position
        transform.position = newPos;

        // update angle for next frame
        angle += speed * Time.deltaTime;

        // keep angle within 0-360 range
        if (angle > 360f)
        {
            angle -= 360f;
        }
    }
}
