using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTraulScrp : Sounds
{
    public GameObject panelFill;
    public GameObject but;
    public Transform playerTrn;
    public Transform TraulPointTrn;
    public Transform TraulOutPointTrn;
    public Animator animFillScreen;   

    public void StartAnim()
    {
        panelFill.SetActive(true);
        animFillScreen.Play("fill 1");
    }
    public void StartAnimOut()
    {
        panelFill.SetActive(true);
        animFillScreen.Play("fillOut 1");
    }
    public void DisActivePanel()
    {
        panelFill.SetActive(false);
    }
    public void TraulTeleportPoint()
    {        
        playerTrn.transform.position = TraulPointTrn.transform.position;
        Destroy(but);
    }
    public void TraulOutTeleportPoint()
    {
        playerTrn.transform.position = TraulOutPointTrn.transform.position;
        but.SetActive(false);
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
