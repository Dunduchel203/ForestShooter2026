// Dit script is voor het wapen object dat aan de FirstPersonControler hangt.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boog : MonoBehaviour
{

    private ForestShooterGameManager gameScript; 
    private GameObject deGameManager;


    // Start is called before the first frame update
    void Start()
    {
        deGameManager = GameObject.Find("GameManager");
        gameScript = deGameManager.GetComponent<ForestShooterGameManager>();

        if (this.GetComponent<AudioSource>() == null)
        {
            Debug.Log("FOUT:   De boog heeft geen AUDIO SOURCE component !!!!!");
        }

        //CheckAantalPijlen();
    }

    // Update is called once per frame
    void Update()
    {    
        //if (Input.GetMouseButtonDown(0))
        //{
        //    GetComponent<AudioSource>().PlayOneShot(gameScript.boog);
        //}    

        // Als de linkermuisknop wordt ingedrukt dan....
        if (Input.GetMouseButtonDown(0))
        {
            if (gameScript.aantalPijlen > 0 && GameObject.Find("QuickMenu") == null && GameObject.Find("WinMenu") == null)
            {
                // Creëer een nieuwe pijl op mijn locatie (locatie van het object waar dit script aan hangt)
                if (gameScript.pijl != null)
                {
                    Instantiate(gameScript.pijl, transform.position, transform.rotation);
                    gameScript.aantalPijlen -= 1;
                    if (gameScript.schiet != null) { GetComponent<AudioSource>().PlayOneShot(gameScript.schiet); }
                    gameScript.HUDupdate();
                }

            }

        }
        /*
        if (Input.GetKeyDown(KeyCode.G))
        {
            if (gameScript.aantalBommen > 0 && GameObject.Find("QuickMenu") == null && GameObject.Find("WinMenu") == null)
            {
                // Creëer een nieuwe bom op mijn locatie (locatie van het object waar dit script aan hangt)
                Instantiate(gameScript.bom, transform.position, transform.rotation);
                gameScript.aantalBommen -= 1;
                //if (gameScript.schiet != null) { GetComponent<AudioSource>().PlayOneShot(gameScript.schiet); }
                gameScript.HUDupdate();

            }

        }
        */


    }

    






}
