using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float movementSpeed;
    public Rigidbody astroPhysics;
    public GameObject astroMen;
    public bool onGround, jumpBool;
   
    public float basePositionX, basePositionZ; 
    public Camera cam;
    public Vector3 directionForewardBackward, directionHorizontal; 
    public Vector3 appliedForce;

    public Animator animator;
    // Start is called before the first frame update
    void Start()
    {    
        onGround = true;
        appliedForce = new Vector3(0, 0, 0);
        basePositionX = astroMen.transform.position.x;
        basePositionZ = astroMen.transform.position.z;
        animator = astroMen.GetComponent<Animator>();
        astroPhysics = GetComponent<Rigidbody>();
        movementSpeed = 10;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        directionForewardBackward = new Vector3(0,0,Time.fixedDeltaTime * movementSpeed * Input.GetAxis("Vertical"));
        directionHorizontal = new Vector3( Time.fixedDeltaTime * movementSpeed * Input.GetAxis("Horizontal"), 0, 0);
        transform.Translate(-directionForewardBackward);
        transform.Translate(-directionHorizontal);

         
        if(Input.GetButton("Jump") && onGround){
            astroPhysics.AddForce(appliedForce, ForceMode.Impulse);
            onGround = false;
            Debug.Log("Our Astronaut Jumped!");
            
        }

         ////Do Animations walking fore/backwards, ///////////actual default is idle can't be changed

        if ((Input.GetAxis("Vertical") == 0f &&  Input.GetAxis("Horizontal") == 0f)){
            animator.SetBool("isRunning", false);
            animator.SetBool("isRunningBack", false);
             animator.SetBool("isJumping", false);   
            

        }
        if ((Input.GetAxis("Vertical") < -0.1f && Input.GetAxis("Vertical") >= -2f)){
            movementSpeed = 0.5f;
            animator.SetBool("isRunningBack", true);
            animator.SetBool("isJumping", false);

        } 

        if ((Input.GetAxis("Vertical") > 0.1f && Input.GetAxis("Vertical") <= 2f) ){ /// to walk then run when alternate is true
            movementSpeed = 1.25f;              
            animator.SetBool("isRunning", true);
            animator.SetBool("isJumping", false);
        }
        
        if ((Input.GetAxis("Horizontal") > 0.1f && Input.GetAxis("Horizontal") <= 2f) ){
            movementSpeed = 1;
            
            animator.SetBool("isJumping", false);
           
        } 
        if ((Input.GetAxis("Horizontal") < -0.1f && Input.GetAxis("Horizontal") >= -2f)){
            movementSpeed = 1;
            
            animator.SetBool("isJumping", false);

        } 
    }

}
