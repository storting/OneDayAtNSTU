using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOutTraulScrp : MonoBehaviour
{
    public GameObject panelFill;
    public GameObject but;
    public Transform playerTrn;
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
    public void TraulOutTeleportPoint()
    {
        playerTrn.transform.position = TraulOutPointTrn.transform.position;
        but.SetActive(false);
    }
}
