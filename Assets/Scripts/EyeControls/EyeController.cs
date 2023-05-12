using System;
using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
public class EyeController : MonoBehaviour
{
    public List<Transform> targetObjects;
    private int currTarget = 0;

    private NavMeshAgent eyeMonster;

    public float distanceThreshold;
    public float timer = 0f;
    public float timeThreshold = 10f;

    public Transform mainTarget;
    public float followDistance = 5f;
    public float hearingDistance;

    public bool foundTarget = false;
    public bool forgot = true;

    private float blindTimer = 0f; // new variable to keep track of the blind time
    private bool isBlind = false; // new variable to keep track of whether the agent is blind
    public bool hiddenShip = false;

    public ShakeScript shakeScript;

    public GameObject doomSound;

    public Boolean doom = false;
    
    public GameObject deathSound;

    public Boolean death = false;
    //Shake script for when Monster sees target

    private void Start()
    {
        //Initialize shakescript
        shakeScript = GetComponent<ShakeScript>();
        
        // Select a random target object from the list
        int randomTargetIndex = UnityEngine.Random.Range(0, targetObjects.Count);
        Transform randomTarget = targetObjects[randomTargetIndex];

        // Set the position of the monster to the position of the random target object
        transform.position = randomTarget.position;

        // Set the destination of the monster to the random target object
        eyeMonster = GetComponent<NavMeshAgent>();
        eyeMonster.destination = randomTarget.position;

    }

    private void Update()
    {
        float distanceToMainTarget = Vector3.Distance(transform.position, mainTarget.position);
        if (distanceToMainTarget < hearingDistance)
        {
            if (!doom)
            {
                doom = true;
                doomSound.GetComponent<AudioSource>().Play();
            }
        }
        else
        {
            doom = false;
            doomSound.GetComponent<AudioSource>().Stop();
        }
        if (foundTarget)
        {
            if (!death)
            {
                death = true;
                deathSound.GetComponent<AudioSource>().Play();
            }
        }
        else
        {
            death = false;
            deathSound.GetComponent<AudioSource>().Stop();
        }
        if (  !isBlind && !hiddenShip)
        {
            // Check if the eyeMonster has reached its current target
            if (eyeMonster.remainingDistance < distanceThreshold)
            {
                // Increment the timer
                timer += Time.deltaTime;

                // Check if enough time has passed
                if (timer > timeThreshold)
                {
                    forgot = true;
                    // Move on to the next target
                    currTarget = getNextTarget();
                    eyeMonster.destination = targetObjects[currTarget].position;
                    timer = 0f;
                }
            }

            // Check the distance between the agent and the main target
            
            if (distanceToMainTarget < followDistance)
            {
                // Set the destination of the agent to the position of the main target
                eyeMonster.destination = mainTarget.position;
                foundTarget = true;
                shakeScript.shouldShake = true;
                Debug.Log("found target");
                timer = 0f;

            }
        }
        else if (foundTarget && !isBlind && !hiddenShip)
        {
            // Check if the agent has reached the main target
            if (eyeMonster.remainingDistance < distanceThreshold)
            {
                // Start the blind timer
                isBlind = true;
                blindTimer = 0f;
                //Move somewhere else, Monster is blind, go to a different target
                eyeMonster.destination = targetObjects[currTarget].position;
            }
        }
        else if (isBlind)
        {
            // Increment the blind timer
            blindTimer += Time.deltaTime;

            // Check if the blind time is up
            if (blindTimer > 5f)
            {
                // Move on to the next target
                foundTarget = false;
                shakeScript.shouldShake = false;
                isBlind = false;
                currTarget = getNextTarget();
                eyeMonster.destination = targetObjects[currTarget].position;
                timer = 0f;
                //Debug.Log("switching targets: timer =" + timer);
            }
        }
    }

    private int getNextTarget()
    {
        currTarget++;
        if (currTarget >= targetObjects.Count)
        {
            currTarget = 0;
        }
        return currTarget;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag.Equals("Player"))
        {
            foundTarget = false;
            shakeScript.shouldShake = false;
            isBlind = true;
            blindTimer = 0f;
            currTarget = getNextTarget();
            eyeMonster.destination = targetObjects[currTarget].position;
            timer = 0f;
        }
    }
}
