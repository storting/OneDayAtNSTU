using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOutMura : MonoBehaviour
{
    public GameObject panelFill;
    public GameObject but;
    public Transform playerTrn;
    public Transform MuraOutPointTrn;
    public Animator animFillScreen;

    public void StartAnim()
    {
        panelFill.SetActive(true);
        animFillScreen.Play("fillOut");
    }
    public void DisActivePanel()
    {
        panelFill.SetActive(false);
    }
    public void MuraOutTeleportPoint()
    {
        playerTrn.transform.position = MuraOutPointTrn.transform.position;
        but.SetActive(false);
    }

}
