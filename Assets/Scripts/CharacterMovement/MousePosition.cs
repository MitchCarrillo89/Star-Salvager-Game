using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class MousePosition : MonoBehaviour
{
            // public GameObject target;
            public Vector3 mousePlacement, point;
            public Vector2 mousePos;
            public Camera cam;
            public float speed;
            public float rotationZAxis;
            public float basePositionX, basePositionZ; 
            


            // Start is called before the first frame update
            void Start()
            {   

                
                Cursor.visible = false;
                
                cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
                basePositionX = cam.transform.position.x;
                basePositionZ = cam.transform.position.z;

            }

            // Update is called once per frame
            void FixedUpdate()
            {
                
                OnGUI(); 

            }

            public void OnGUI()
            {
            
                Event   currentEvent = Event.current;
                

                // Get the mouse position from Event.
                // Note that the y position from Event is inverted.
                mousePos.x = currentEvent.mousePosition.x;
                mousePos.y = cam.pixelHeight - currentEvent.mousePosition.y;

                point = cam.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, cam.nearClipPlane));
                mousePlacement = cam.ScreenToWorldPoint(point); ///MousePosition at world point, has to be a vector3
                Vector3 rotation = mousePlacement - transform.position;
                rotationZAxis = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg * speed * Time.fixedDeltaTime * -mousePos.x;
                transform.Rotate(Vector3.up, rotationZAxis);
                
                
                


                GUILayout.BeginArea(new Rect(20, 20, 250, 120)); 
                GUILayout.Label("Screen pixels: " + cam.pixelWidth + ":" + cam.pixelHeight);
                GUILayout.Label("Mouse position: " + mousePos);
                GUILayout.Label("World position: " + point.ToString("F3"));
                GUILayout.EndArea();
            }
}
        
        
        


   
    
    



