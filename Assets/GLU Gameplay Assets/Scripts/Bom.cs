using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bom : MonoBehaviour
{

    //public AudioClip pickup;

    public float timer = 4f;
    public float radius = 5.0F;
    public float power = 10.0F;

    private ForestShooterGameManager gameScript;
    private GameObject deGameManager;

    public float grenadeSpeed = 300f;

    // Start is called before the first frame update
    void Start()
    {
        deGameManager = GameObject.Find("GameManager");
        gameScript = deGameManager.GetComponent<ForestShooterGameManager>();

        //gameObject.GetComponent<Rigidbody>().AddRelativeTorque(10f, 0, 3f);
        gameObject.GetComponent<Rigidbody>().AddRelativeTorque(Random.Range(-30f, 30f), 0, Random.Range(-15f, 15f));
        gameObject.transform.Rotate(-10, 0, 0, Space.Self);
        gameObject.GetComponent<Rigidbody>().AddForce(transform.forward * grenadeSpeed);
        gameObject.GetComponent<Rigidbody>().AddTorque(transform.right * 1);

        //gameObject.GetComponent<Rigidbody>().AddTorque(1,0,1);
        GetComponent<AudioSource>().spatialBlend = 1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= 1 * Time.deltaTime;
        if (timer < 0)
        {
            Explosie();
        }
    }

    private void Explosie()
    {
        //GetComponent<Collider>().enabled = false;
        Vector3 explosionPos = transform.position;
        Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);
        foreach (Collider hit in colliders)
        {
            Rigidbody rb = hit.GetComponent<Rigidbody>();

            if (rb != null)
                rb.AddExplosionForce(power, explosionPos, radius, 3.0F);
                //rb.AddForce(power, explosionPos, radius, 3.0F);
        }
        //en speelt een geluidje af
        if (gameScript.hit != null) { GetComponent<AudioSource>().PlayOneShot(gameScript.bomExplosie); }
    }

    // Deze functie start wanneer de pijl botst met een ander object
    private void OnCollisionEnter(Collision collision)
    {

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
        if (other.gameObject.tag == "Player")
        {
            // voeg één pijl toe aan mijn aantal pijlen
            gameScript.PijlPickup(1);
            //en verwijder deze pijl
            Destroy(gameObject);
        }
    }


}