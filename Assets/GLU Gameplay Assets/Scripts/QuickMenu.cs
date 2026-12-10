using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickMenu : MonoBehaviour
{

    public bool quickMenuZichtbaar;
    public GameObject quickMenu;
    public GameObject winMenu;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NaarHoofdmenu()
    {
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }

    public void StopSpel()
    {
        Application.Quit();
    }


    public void QuickMenuZichtbaarheid(bool quickM)
    {
        if (quickM == true)
        {
            quickMenu.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (quickM == false)
        {
            quickMenu.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void WinMenuZichtbaarheid(bool winM)
    {
        if (winM == true)
        {
            winMenu.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (winM == false)
        {
            winMenu.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }


}
