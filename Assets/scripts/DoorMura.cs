using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorMura : Sounds
{
    public GameObject panelFill;
    public GameObject but;
    public Transform playerTrn;
    public Transform MuraPointTrn;
    public Transform MuraOutPointTrn;
    public Animator animFillScreen;

    public void StartAnim()
    {
        panelFill.SetActive(true);
        animFillScreen.Play("fill");
    }

    public void DisActivePanel()
    {
        panelFill.SetActive(false);
    }
    public void MuraTeleportPoint()
    {
        playerTrn.transform.position = MuraPointTrn.transform.position;
        Destroy(but);
        
    }
    public void MuraOutTeleportPoint()
    {
        playerTrn.transform.position = MuraOutPointTrn.transform.position;
        but.SetActive(false);;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && but)
        {
            but.SetActive(true);
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && but)
        {
            but.SetActive(false);
        }
    }
}
