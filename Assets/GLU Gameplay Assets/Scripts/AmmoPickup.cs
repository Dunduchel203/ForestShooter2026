// Dit script kun je aan een gameObject toevoegen om er een pijlen pickup van te maken.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    public int aantalPijlen = 10;

    public float animatieHoogte = 0.5f;
    public float rotatieSterkte = 0.1f;

    private Vector3 startpositie;

    // Start is called before the first frame update
    void Start()
    {
        startpositie = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = startpositie + new Vector3(0.0f, (Mathf.Sin(Time.time) * animatieHoogte), 0.0f);
        //Debug.Log(transform.position);
        transform.Rotate(0, (Mathf.Sin(Time.time) * rotatieSterkte), 0);
    }

    private void OnCollisionEnter(Collision collision)
    {

        // voor het oppakken van afgeschoten pijlen. Als de collider de speler is....
        if (collision.gameObject.tag == "Player")
        {
            // voeg pijl toe aan mijn aantal pijlen
            GameObject.Find("GameManager").GetComponent<ForestShooterGameManager>().PijlPickup(aantalPijlen);
            //en verwijder deze pijl
            Destroy(gameObject);
        }
    }


}
