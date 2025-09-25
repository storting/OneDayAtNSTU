using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ElevatorTransport : Sounds
{
    public GameObject UIfloorBut;
    public Transform floorOne;
    public Transform floorTwo;
    public Transform floorThree;
    public Button _floorOne;
    public Button _floorTwo;
    public Button _floorThree;
    public Animator AnimatorElevator;
    public BaseEventData _eventSystem;

    private float _time = 0.2f;
    private Transform playerTrans;
    private bool InEl = false;

    private void Update()
    {
        if (InEl)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _floorOne.onClick.Invoke();
                _floorOne.OnSubmit(_eventSystem);
                
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _floorTwo.onClick.Invoke();
                _floorTwo.OnSubmit(_eventSystem);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                _floorThree.onClick.Invoke();
                _floorThree.OnSubmit(_eventSystem);
            }
        }        
    }

    public void transToFloorOne()
    {
        playerTrans.transform.position = floorOne.transform.position;
        PlaySoundUnder(sounds[0], pos:playerTrans);
    }
    public void transToFloorTwo()
    {
        playerTrans.transform.position = floorTwo.transform.position;
        PlaySoundUnder(sounds[0], pos: playerTrans);
    }
    public void transToFloorThree()
    {
        playerTrans.transform.position = floorThree.transform.position;
        PlaySoundUnder(sounds[0], pos: playerTrans);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UIfloorBut.gameObject.SetActive(true);
            playerTrans = other.GetComponent<Transform>();
            AnimatorElevator.Play("Open");
            InEl = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UIfloorBut.gameObject.SetActive(false);
            AnimatorElevator.Play("Closed");
            InEl = false;
        }
    }
}
