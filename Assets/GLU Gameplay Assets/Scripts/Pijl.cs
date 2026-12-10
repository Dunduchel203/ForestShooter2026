//Dit script is voor je pijl prefab.
//De pijl heeft verder ook de volgende components nodig: collider, rigidbody, audio listener
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pijl : MonoBehaviour
{

    //public AudioClip pickup;

    private ForestShooterGameManager gameScript;
    private GameObject deGameManager;

    public float pijlSpeed = 1000f;

    // Start is called before the first frame update
    void Start()
    {
        deGameManager = GameObject.Find("GameManager");
        gameScript = deGameManager.GetComponent<ForestShooterGameManager>();

        //gameObject.GetComponent<Rigidbody>().AddRelativeTorque(0, 0, 0.2f);
        gameObject.transform.Rotate(-10,0,0, Space.Self);
        gameObject.GetComponent<Rigidbody>().AddForce(transform.forward * pijlSpeed);
        gameObject.GetComponent<Rigidbody>().AddTorque(transform.right * 1);

        //gameObject.GetComponent<Rigidbody>().AddTorque(1,0,1);
        GetComponent<AudioSource>().spatialBlend = 1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Deze functie start wanneer de pijl botst met een ander object
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Pijl")  // alleen als ik geen pijl raak...
        {
            // na een collision stopt de pijl met bewegen
            gameObject.GetComponent<Rigidbody>().isKinematic = true;
            //gameObject.GetComponent<Rigidbody>().SetActive(false);
            Destroy(GetComponent<Rigidbody>());
            gameObject.GetComponent<Collider>().isTrigger = true;

            // De pijl wordt een child object van het beschoten object.
            gameObject.transform.parent = collision.transform;

            //en speelt een geluidje af
            if (gameScript.hit != null) { GetComponent<AudioSource>().PlayOneShot(gameScript.hit); }
        }

        // voor het oppakken van afgeschoten pijlen. Als de collider de speler is....
        if (collision.gameObject.tag == "Player")
        {
            // voeg één pijl toe aan mijn aantal pijlen
            gameScript.PijlPickup(1);
            //en verwijder deze pijl
            Destroy(gameObject);
        }
    }


    void OnTriggerEnter(Collider other)
    {
        Debug.Log("collision met pijl " + other.gameObject.tag);
        if (other.gameObject.tag == "Player")
        {
            // voeg één pijl toe aan mijn aantal pijlen
            gameScript.PijlPickup(1);
            //en verwijder deze pijl
            Destroy(gameObject);
        }

    }


}
