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
    private float health = 100;
    private float o2 = 100;
    public int found;
    public int total;
    public float time;

    public float resetTimer;
    public Light lamp;
    public Boolean dead;
    public EyeController eye;

    public String currLocation;


    public void Start()
    {
        found = 0;
        updateObjective();
        coords.text = "X: " + transform.position.x + " Y: " + transform.position.z;
        ship = gameObject.GetComponent<Rigidbody>();
        currLocation = "Docking";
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
    }
    
    public void toggleWindow()
    {
        open = !open;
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
    }
    
    public void forwardOff()
    {
        Fo = false;
        ship.velocity = Vector3.zero;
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
    }
    
    public void backwardOff()
    {
        Ba = false;
        ship.velocity = Vector3.zero;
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
        

        updateLocation();
        coords.text = "Location\n" + currLocation +" \nX: " + String.Format("{0:0.00}", transform.position.x) + " \nY: " + String.Format("{0:0.00}", transform.position.z);
        if (Fo && forward.interactable)
        {
            var locVel = transform.InverseTransformDirection(ship.velocity);
            locVel.z = -10;
            ship.velocity = transform.TransformDirection(locVel);
        }

        if (Ba && back.interactable)
        {
            
            var locVel = transform.InverseTransformDirection(ship.velocity);
            locVel.z = 10;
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
        if (!open && o2 < 100)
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
            if (o2 <= 0)
            {
                SceneManager.LoadScene("EndOx");
            }

            else if (health <= 0)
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

    private void choke()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        health -= 10;
        if (health == 0)
        {
            selfDestruct();
        }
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

    public void updateObjective()
    {
        if (found < total)
        {
            GameObject collectable = GameObject.FindGameObjectWithTag("Collectable");
            collectable.transform.GetChild(0).GetComponent<MeshRenderer>().enabled = true;
            collectable.transform.GetChild(1).GetComponent<MeshRenderer>().enabled = true;
            Collectable loc = collectable.GetComponent<Collectable>();
            next.text = "Goal: " + found + "/"  + total + "\n" + loc.location + "\nX: " +  String.Format("{0:0.00}",collectable.transform.position.x) + " \nY: " +  String.Format("{0:0.00}",collectable.transform.position.z);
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

    public void updateLocation()
    {
        if (transform.position.x > 110f)
        {
            currLocation = "Docking";
        }
        if (transform.position.x < 110f && transform.position.x > 55f && transform.position.z > 0f && transform.position.z < 50f)
        {
            currLocation = "Engineering";
        }
        if (transform.position.x < 80f && transform.position.x > 20f &&  transform.position.z > 50f)
        {
            currLocation = "Factory";
        }
        if (transform.position.x < 10f && transform.position.x > -85f &&  transform.position.z > 60f)
        {
            currLocation = "Cafeteria";
        }
        if (transform.position.x < -40f && transform.position.x > -110f &&  transform.position.z > 0f &&  transform.position.z < 65f)
        {
            currLocation = "Restroom A";
        }
        if (transform.position.x < 55f && transform.position.x > 0f &&  transform.position.z > -20f &&  transform.position.z < 20f)
        {
            currLocation = "Atrium";
        }
        
        if (transform.position.x < 110f && transform.position.x > 55f && transform.position.z < 0f && transform.position.z > -50f)
        {
            currLocation = "Research";
        }
        
        if (transform.position.x < 90f && transform.position.x > 20f && transform.position.z < -100f)
        {
            currLocation = "Barracks";
        }
        
        if (transform.position.x < 80f && transform.position.x > -60f && transform.position.z < -60f && transform.position.z > -125f)
        {
            currLocation = "Library";
        }
        
        if (transform.position.x < -60f && transform.position.x > -90f && transform.position.z < -55f && transform.position.z > -100f)
        {
            currLocation = "Medical";
        }
        
        if (transform.position.x < -30f && transform.position.x > -125f && transform.position.z < -100f && transform.position.z > -150f)
        {
            currLocation = "Restroom B";
        }
    }
}
