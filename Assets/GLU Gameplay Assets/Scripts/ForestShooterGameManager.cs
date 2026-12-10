using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

// Dit script hoort bij de game manager prefab. Niet zelf gebruiken op eigen objecten.
public class ForestShooterGameManager : MonoBehaviour
{
    public GameObject pijl;
    //public GameObject bom;
    public int aantalPijlen = 20;
    //public int aantalBommen = 20;
    public int puntenTotaal;
    private int hudForce;
    public bool quickMenu;
    public bool winMenu;

    public AudioClip boog;
    public AudioClip schiet;
    public AudioClip hit;
    public AudioClip hitTarget;
    public AudioClip hitTargetScore;
    public AudioClip pickup;
    public AudioClip achtergrondGeluid;
    public AudioClip winGeluid;
    public AudioClip hitFout;
    public AudioClip gooiBom;
    public AudioClip bomExplosie;

    private int aantalTargetsInScene;
    private int aantalTargetsGeraakt;
    private float percentScore;

    private GUIStyle guiStyle = new GUIStyle(); //create a new variable

    // Start is called before the first frame update
    void Start()
    {
        //Time.fixedDeltaTime = 0.01f;
        //aantalPijlen = 20;
        aantalTargetsGeraakt = 0;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        quickMenu = false;
        winMenu = false;
        ToggleQuickMenu();
        ToggleWinMenu();

        if(pijl == null)
        {
            Debug.Log("FOUT:   Er zit geen pijl prefab in de game manager !!!!!");
        }
        if (pijl.tag != "Pijl")
        {
            Debug.Log("FOUT:   De pijl prefab heeft geen Pijl TAG !!!!!");
        }
        if (pijl.GetComponent<Collider>() == null)
        {
            Debug.Log("FOUT:   De pijl prefab heeft geen COLLIDER component !!!!!");
        }
        if (pijl.GetComponent<AudioSource>() == null)
        {
            Debug.Log("FOUT:   De pijl prefab heeft geen AUDIO SOURCE component !!!!!");
        }
        if (pijl.GetComponent<Rigidbody>() == null)
        {
            Debug.Log("FOUT:   De pijl prefab heeft geen RIGIDBODY component !!!!!");
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && winMenu == false)
        {
            ToggleQuickMenu();
            Debug.Log("Escape key was pressed");
        }
    }

    void SetHudForce()
    {

    }

    public void ToggleQuickMenu()
    {
        if (GameObject.Find("HUD_Canvas") != null)
        {
        GameObject.Find("HUD_Canvas").GetComponent<QuickMenu>().QuickMenuZichtbaarheid(quickMenu);
        quickMenu = !quickMenu;
        }

    }

    public void ToggleWinMenu()   //NIEUW NIEUW
    {
        if (GameObject.Find("HUD_Canvas") != null)
        {
            GameObject.Find("HUD_Canvas").GetComponent<QuickMenu>().WinMenuZichtbaarheid(winMenu);
            //winMenu = !winMenu;
        }

    }

    public void PijlPickup(int plusPijlen)
    {
        if (pickup != null) { GetComponent<AudioSource>().PlayOneShot(pickup); }
        aantalPijlen += plusPijlen;
        HUDupdate();
    }

    void OnGUI()  //als er geen canvas is....
    {
        if (GameObject.Find("HUD_Canvas") == null)
        {
            guiStyle.fontSize = 20; //change the font size
            guiStyle.normal.textColor = Color.white;
            GUI.Label(new Rect(10, 10, 500, 20), "Aantal pijlen = " + aantalPijlen, guiStyle);
            GUI.Label(new Rect(10, 40, 500, 20), "Score = " + puntenTotaal, guiStyle);
        }
    }

    public void TargetHit(int punten, bool isGeraakt)
    {
        if (hitTarget != null) { GetComponent<AudioSource>().PlayOneShot(hitTarget); }

        if (isGeraakt == false)
        {
            if (hitTargetScore != null) { GetComponent<AudioSource>().PlayOneShot(hitTargetScore); }
            puntenTotaal += punten;
            aantalTargetsGeraakt += 1;
            BerekenScore();
            //HUDupdate();
        }
    }

   public void HUDupdate()
   {
       if(GameObject.Find("HUD_Canvas") != null)
       {
            string scoreText = percentScore.ToString() + "%";
            GameObject.Find("ScoreGetal").GetComponent<TextMeshProUGUI>().text = scoreText;
            string arrowsText = aantalPijlen.ToString();
            GameObject.Find("ArrowsGetal").GetComponent<TextMeshProUGUI>().text = arrowsText;
            //string bombsText = aantalBommen.ToString();
            //GameObject.Find("BomGetal").GetComponent<TextMeshProUGUI>().text = bombsText;
        }
   }



    public void TelTarget()
    {
        aantalTargetsInScene += 1;
        Debug.Log("aantal targets = " +aantalTargetsInScene);
    }

    public void BerekenScore()
    {
        percentScore = Mathf.Round((float)aantalTargetsGeraakt / (float)aantalTargetsInScene * 100f);        
        Debug.Log("percentage = "+percentScore);
        HUDupdate();

        if (percentScore == 100 || aantalTargetsInScene < 1)
        {
            winMenu = true;
            ToggleWinMenu();
            if(winGeluid != null) { GetComponent<AudioSource>().PlayOneShot(winGeluid); }
        }

    }




}
