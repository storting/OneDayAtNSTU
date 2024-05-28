using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;
public class KarpDialogLogic : MonoBehaviour
{
    public GameObject KarpAeraDialog;
    public GameObject textObj;
    public GameObject buttonObj;
    public int NumText = 0;
    public Text text;

    playerMovement scrpt;
    private float _startTimer;
    private float _timer;
    private bool _diologGoing = false;
    private int _i;
    private int _textIndex;
    private string[] textDig;
    private string[] _textArray;
    public float Speed;

    private void FixedUpdate()
    {
        if (Input.GetKeyUp(KeyCode.Space))
        {
            if(!_diologGoing)
            {
                SwitchText();
                _diologGoing = true;
            }
            
        }
        if (_diologGoing)
        {
            if (_timer <= 0)
            {
                if (_i < _textArray[_textIndex].Length)
                {
                    _i++;
                    _timer = _startTimer;
                    text.text += _textArray[_textIndex].Substring(_i - 1, 1);
                }
                else
                {
                    buttonObj.SetActive(true);
                    _diologGoing = false;
                }
            }
            else
            {
                _timer -= Time.fixedDeltaTime;
            }
        } 
    }

    public void SwitchText()
    {
        if (NumText == 1)
        {
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            NumText = 2;
        }
        else if (NumText == 2)
        {
            _i = 0;
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            _textIndex++;
            NumText = 3;
        }
        else if (NumText == 3)
        {
            _i = 0;
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            _textIndex++;
            NumText = 4;
        }
        else if (NumText == 4)
        {
            _i = 0;
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            _textIndex++;
            NumText = 0;
        }
        else if (NumText == 0)
        {
            Destroy(textObj);
            Destroy(KarpAeraDialog);
            scrpt._stopMove = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            string[] words = new string[4];
            words[0] = "Привет, че какая пара?";
            words[1] = "Аааа, ну и чего вы опаздываете, вы вообще на математике не были?";
            words[2] = "Нельзя пары пропускать!";
            words[3] = "Пора уже понять, что пара начинается в 10-15 а не в 11 часов!";
            scrpt = other.GetComponent<playerMovement>();
            scrpt._stopMove = true;
            textObj.SetActive(true);
            _i = 0;
            _textIndex = 0;
            _textArray = words;
            _startTimer = Speed;
            SwitchText();
        }
    }
}