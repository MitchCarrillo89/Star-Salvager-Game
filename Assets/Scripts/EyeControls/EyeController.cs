using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
public class EyeController : MonoBehaviour
{
    //[SerializeField] private Transform targetObject;

    public List<Transform> targetObjects;
    private int currTarget = 0;

    private NavMeshAgent eyeMonster;

    public float distanceThreshold = 1f;
    public float timer = 0f;
    public float timeThreshold = 10f;


    private void Start(){

        // Get the NavMesheyeMonster component attached to the object
        eyeMonster = GetComponent<NavMeshAgent>();

        // Set the initial destination of the eyeMonster to the position of the target object
        eyeMonster.destination = targetObjects[getNextTarget()].position;
    }

    private void Update()
    {
        // Update the target position if it has moved
        // Set the destination of the eyeMonster to the new position of the target object
        eyeMonster.destination = targetObjects[currTarget].position;

                // Check if the eyeMonster has reached its current target
        if (eyeMonster.remainingDistance < distanceThreshold)
        {
            // Increment the timer
            timer += Time.deltaTime;

            // Check if enough time has passed
            if (timer > timeThreshold)
            {
                // Move on to the next target
                eyeMonster.destination = targetObjects[getNextTarget()].position;
                timer = 0f;
            }
        }
    }

    private int getNextTarget(){
        currTarget++;
        if (currTarget >= targetObjects.Count){
            currTarget = 0;
        }
        return currTarget;
    }




}
