using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FrameSwitchFloor : MonoBehaviour
{
    public GameObject activeFrame;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            activeFrame.SetActive(true);
            Debug.Log("Player entered " + activeFrame.name + " frame");
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            activeFrame.SetActive(false);
            Debug.Log("Player exit " + activeFrame.name + " frame");
        }
    }
}
