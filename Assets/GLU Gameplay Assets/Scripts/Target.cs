using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    
    private int aantalPunten = 10;
    private bool isGeraakt;

    // Start is called before the first frame update
    void Start()
    {
        GameObject.Find("GameManager").GetComponent<ForestShooterGameManager>().TelTarget();
        isGeraakt = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Pijl")
        {
            GameObject.Find("GameManager").GetComponent<ForestShooterGameManager>().TargetHit(aantalPunten, isGeraakt);
            isGeraakt = true;
        }
    }



}
