using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorTransport : MonoBehaviour
{
    public GameObject UIfloorBut;
    public Transform floorOne;
    public Transform floorTwo;
    public Transform floorThree;

    private Transform playerTrans;

    public void transToFloorOne()
    {
        playerTrans.transform.position = floorOne.transform.position;
    }
    public void transToFloorTwo()
    {
        playerTrans.transform.position = floorTwo.transform.position;
    }
    public void transToFloorThree()
    {
        playerTrans.transform.position = floorThree.transform.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UIfloorBut.gameObject.SetActive(true);
            playerTrans = other.GetComponent<Transform>();            
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UIfloorBut.gameObject.SetActive(false);
        }
    }
}
