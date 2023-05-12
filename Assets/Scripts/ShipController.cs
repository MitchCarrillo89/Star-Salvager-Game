using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using Unity;
using TMPro;
using UnityEngine.SceneManagement;

public class ShipController : MonoBehaviour
{
    public RawImage wipe;
    public AudioSource boom;
    public GameObject collector;
    // Start is called before the first frame update

    private Boolean Fo = false;
    private Boolean Le = false;
    private Boolean Ri = false;
    private Boolean Ba = false;
    private Boolean open = false;

    public Button left;
    public Button right;
    public Button forward;
    public Button back;
    public Button collecting;
    
    public Button leftBreaker;
    public Button rightBreaker;
    public Button forwardBreaker;
    public Button backBreaker;
    public Button collectBreaker;

    public Button mapBreaker;
    public Button offButton;

    public Texture offScreen;
    public Texture onScreen;
    public RawImage screen;

    private Rigidbody ship;
    public TextMeshPro coords;
    public TextMeshPro next;

    public Slider hp;
    public Slider ox;
    public float health = 100;
    public float o2 = 100;
    public int found;
    public int total;
    public float time;

    public float resetTimer;
    public float iFrames;
    public Light lamp;
    public Boolean dead;
    public EyeController eye;

    public String currLocation;
    
    float speedMod;

    public GameObject shutDownSound;
    public GameObject turnOnSound;
    public GameObject doorOpenSound;
    public GameObject doorCloseSound;
    public GameObject smashSound;
    public GameObject engineSound;


    public void Start()
    {
        found = 0;
        updateObjective();
        coords.text = "X: " + transform.position.x + " Y: " + transform.position.z;
        ship = gameObject.GetComponent<Rigidbody>();
        currLocation = "Docking";
        speedMod = 1;
    }

    public void collect()
    {
        GameObject collection = Instantiate(collector, new Vector3(transform.position.x, transform.position.y, transform.position.z),
            transform.rotation);
        collection.transform.parent = gameObject.transform;
        collection.transform.localPosition =
            new Vector3(1.51f, 1.9f, -12.66f);
    }

    public void shutDown()
    {
        screen.texture = offScreen;
        collecting.interactable = false;
        forward.interactable = false;
        back.interactable = false;
        left.interactable = false;
        right.interactable = false;
        resetTimer = 10;
        health -= 10;
        lamp.intensity = 0;
        dead = true;
        eye.hiddenShip = true;
        offButton.interactable = false;
        shutDownSound.GetComponent<AudioSource>().Play();

    }

    public void powerOn()
    {
        screen.texture = onScreen;
        collecting.interactable = true;
        forward.interactable = true;
        back.interactable = true;
        left.interactable = true;
        right.interactable = true;
        lamp.intensity = 2;
        dead = false;
        eye.hiddenShip = false;
        offButton.interactable = true;
        shutDownSound.GetComponent<AudioSource>().Stop();
        turnOnSound.GetComponent<AudioSource>().Play();
    }
    
    public void toggleWindow()
    {
        open = !open;
        if (open)
        {
            doorOpenSound.GetComponent<AudioSource>().Play();
            doorCloseSound.GetComponent<AudioSource>().Play();
        }
        else
        {
            doorOpenSound.GetComponent<AudioSource>().Stop();
            doorCloseSound.GetComponent<AudioSource>().Play();
        }
    }
    public void screenEnable()
    {
        screen.texture = onScreen;
        mapBreaker.interactable = false;
    }
    
    public void screenDisable()
    {
        screen.texture = offScreen;
        mapBreaker.interactable = true;
    }
    
    public void collectEnable()
    {
        collecting.interactable = true;
        collectBreaker.interactable = false;
    }
    
    public void collectDisable()
    {
        collecting.interactable = false;
        collectBreaker.interactable = true;
    }
    
    public void forwardOn()
    {
        Fo = true;
        engineSound.GetComponent<AudioSource>().Play();
    }
    
    public void forwardOff()
    {
        Fo = false;
        ship.velocity = Vector3.zero;
        engineSound.GetComponent<AudioSource>().Stop();
    }

    public void forwardEnable()
    {
        forward.interactable = true;
        forwardBreaker.interactable = false;
    }
    
    public void forwardDisable()
    {
        forward.interactable = false;
        forwardBreaker.interactable = true;
    }
    public void backwardOn()
    {
        Ba = true;
        engineSound.GetComponent<AudioSource>().Play();
    }
    
    public void backwardOff()
    {
        Ba = false;
        ship.velocity = Vector3.zero;
        engineSound.GetComponent<AudioSource>().Stop();
    }
    
    public void backwardEnable()
    {
        back.interactable = true;
        backBreaker.interactable = false;
    }
    
    public void backwardDisable()
    {
        back.interactable = false;
        backBreaker.interactable = true;
    }
    
    public void leftOn()
    {
        Le = true;
    }
    
    public void leftOff()
    {
        Le = false;
    }
    
    public void leftEnable()
    {
        left.interactable = true;
        leftBreaker.interactable = false;
    }
    
    public void leftDisable()
    {
        left.interactable = false;
        leftBreaker.interactable = true;
    }
    
    public void rightOn()
    {
        Ri = true;
    }
    
    public void rightOff()
    {
        Ri = false;
    }
    public void rightEnable()
    {
        right.interactable = true;
        rightBreaker.interactable = false;
    }
    
    public void rightDisable()
    {
        right.interactable = false;
        rightBreaker.interactable = true;
    }

    public void fastSpeed()
    {
        speedMod = 4;
    }

    public void standardSpeed()
    {
        speedMod = 2;
    }
    
    public void slowSpeed()
    {
        speedMod = 1f;
    }
    
    private void FixedUpdate()
    {
        if (resetTimer > 0)
        {
            resetTimer-= Time.deltaTime;;
        }
        else if (dead)
        {
            powerOn();
        }

        if (iFrames > 0)
        {
            iFrames -= Time.deltaTime;
        }

        updateObjective();
        ox.value = o2 / 100;

        RawImage o = ox.fillRect.GetComponent<RawImage>();
        if (o2 > 66)
        {
            o.color = Color.green;
        }
        else if (o2 > 33)
        {
            o.color = Color.yellow;
        }
        else
        {
            o.color = Color.red;
            
        }
        
        hp.value = health / 100;
        
        RawImage h = hp.fillRect.GetComponent<RawImage>();
        if (health > 66)
        {
            h.color = Color.green;
        }
        else if (health > 33)
        {
            h.color = Color.yellow;
        }
        else
        {
            h.color = Color.red;
            
        }

        
        coords.text = "Location\n" + currLocation +" \nX: " + String.Format("{0:0.00}", transform.position.x) + " \nY: " + String.Format("{0:0.00}", transform.position.z);
        if (Fo && forward.interactable)
        {
            var locVel = transform.InverseTransformDirection(ship.velocity);
            locVel.z = -10*speedMod;
            ship.velocity = transform.TransformDirection(locVel);
        }

        if (Ba && back.interactable)
        {
            
            var locVel = transform.InverseTransformDirection(ship.velocity);
            locVel.z = 10*speedMod;
            ship.velocity = transform.TransformDirection(locVel);
        }

        if (Le && left.interactable)
        {
            transform.Rotate(Vector3.down,1);
        }

        if (Ri && right.interactable)
        {
            transform.Rotate(Vector3.up,1);
        }
        
        if (open && o2 > 0)
        {
            o2 -= Time.deltaTime*10;
        }
        if (!boom.enabled && !open && o2 < 100)
        {
            o2 += Time.deltaTime*5;
        }
        if (o2 > 100)
        {
            o2 = 100;
        }
        if (time > 0 && boom.enabled)
        {
            time -= Time.deltaTime;
        }
        
        if (open&& o2 <= 0)
        {
            open = false;
            selfDestruct();
        }
        if (boom.enabled && time <= 0)
        {
            if (o2 <= 1)
            {
                SceneManager.LoadScene("EndOx");
            }

            else if (health <= 1)
            {
                SceneManager.LoadScene("EndHull");
            }
            else
            {
                SceneManager.LoadScene("EndButt");
            }
            
        }
            
        
        /*
        if (Input.GetKey(KeyCode.Space))
        {
            transform.position = new Vector3(transform.position.x,transform.position.y + 0.5f,transform.position.z);
        }
        if (Input.GetKey(KeyCode.LeftShift))
        {
            transform.position = new Vector3(transform.position.x,transform.position.y - 0.5f,transform.position.z);
        }
        */


    }

    private void OnCollisionEnter(Collision collision)
    {
        if (health <= 1)
        {
            selfDestruct();
        }
        if (!dead && iFrames <= 0)
        {
            smashSound.GetComponent<AudioSource>().Play();
            iFrames = 1;
            health -= 10;
            int breakage = Random.Range(0, 6);
            switch (breakage)
            {
                case 0:
                    backwardDisable();
                    break;
                case 1:
                    forwardDisable();
                    break;
                case 2:
                    leftDisable();
                    break;
                case 3:
                    rightDisable();
                    break;
                case 4:
                    screenDisable();
                    break;
                default:
                    collectDisable();
                    break;
            }
        }
    }

    public void updateObjective()
    {
        if (found < total)
        {
            GameObject collectable = GameObject.FindGameObjectWithTag("Collectable");
            collectable.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
            collectable.transform.GetChild(1).GetComponent<MeshRenderer>().enabled = true;
            String location = collectable.name;
            next.text = "Goal: " + found + "/"  + total + "\n" + location + "\nX: " +  String.Format("{0:0.00}",collectable.transform.position.x) + " \nY: " +  String.Format("{0:0.00}",collectable.transform.position.z);
        }
        else
        {
            next.text = "All Objectives\nFound Return \nto Start for Evac";
        }

        


    }

    public void selfDestruct()
    {
        time = 4;
        wipe.enabled = true;
        boom.enabled = true;
    }

    public String updateLocation(float x, float z)
    {
        int place = 1;
        String newLoc = "";
        if (x > 110f)
        {
            place = 4;
        }
        if (x < 110f && x > 55f && z > 0f && z < 50f)
        {
            place = 2;
        }
        if (x < 80f && x > 20f &&  z > 50f)
        {
            place = 6;
        }
        if (x < 10f && x > -85f &&  z > 60f)
        {
            place = 8;
        }
        if (x < -40f && x > -110f &&  z > 0f &&  z < 65f)
        {
            place = 10;
        }
        if (x < 55f && x > 0f &&  z > -20f &&  z < 20f)
        {
            place = 1;
        }
        
        if (x < 110f && x > 55f && z < 0f && z > -50f)
        {
            place = 3;
        }
        
        if (x < 90f && x > 20f && z < -100f)
        {
            place = 7;
        }
        
        if (x < 80f && x > -60f && z < -60f && z > -125f)
        {
            place = 9;
        }
        
        if (x < -60f && x > -90f && z < -55f && z > -100f)
        {
            place = 11;
        }
        
        if (x < -30f && x > -125f && z < -100f && z > -150f)
        {
            place = 12;
        }


        switch (place)
        {
            case 1:
                newLoc = "Atrium";
                break;
            case 2:
                newLoc = "Engineering";
                break;
            case 3:
                newLoc = "Research";
                break;
            case 4:
                newLoc = "Docking";
                break;
            case 5:
                newLoc = "Botany";
                break;
            case 6:
                newLoc = "Factory";
                break;
            case 7:
                newLoc = "Barracks";
                break;
            case 8:
                newLoc = "Cafeteria";
                break;
            case 9:
                newLoc = "Library";
                break;
            case 10:
                newLoc = "Restroom A";
                break;
            case 11:
                newLoc = "Medical";
                break;
            case 12:
                newLoc = "Restroom B";
                break;
            default:
                break;
        }

        return newLoc;
    }
}
