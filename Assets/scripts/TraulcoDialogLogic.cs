using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class TraulckoDialogLogic : Sounds
{
    public GameObject ButOutTraul;
    public GameObject TroulAeraDialog;
    public GameObject textObj;
    public GameObject buttonObj;
    public int NumText = 0;
    public TextMeshProUGUI text;
    public Transform NPSPos;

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
            if (!_diologGoing)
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
                    if (_i % 2 == 0)
                    {
                        PlaySound(sounds[0], volume: 0.8f);
                    }
                }
                else
                {
                    buttonObj.SetActive(true);
                    _diologGoing = false;
                    if (Input.GetKeyUp(KeyCode.Space))
                    {
                        SwitchText();
                    }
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
            PlaySound(sounds[1], p1: 1.2f, p2: 1.2f);
        }
        else if (NumText == 2)
        {
            StopSound(sounds[1]);
            _i = 0;
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            _textIndex++;
            NumText = 3;
            PlaySound(sounds[1], p1: 1.2f, p2: 1.2f);
        }
        else if (NumText == 3)
        {
            StopSound(sounds[1]);
            _i = 0;
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            _textIndex++;
            NumText = 4;
            PlaySound(sounds[1], p1: 1.2f, p2: 1.2f);
        }
        else if (NumText == 4)
        {
            StopSound(sounds[1]);
            _i = 0;
            _diologGoing = true;
            text.text = "";
            buttonObj.SetActive(false);
            _textIndex++;
            NumText = 0;
            PlaySound(sounds[1], p1: 1.2f, p2: 1.2f);
        }
        else if (NumText == 0)
        {
            scrpt._dialogeGoing = false;
            ButOutTraul.SetActive(true);
            Destroy(textObj);
            Destroy(TroulAeraDialog);
            scrpt._stopMove = false;
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            string[] words = new string[4];
            words[0] = "Здравствуйте, как у вас дела, что вам?";
            words[1] = "А почему опаздываете?";
            words[2] = "Спите ночью и просыпать не будете. У вас экзамены скоро, знаете об этом ?";
            words[3] = "Пишите объяснительную.";
            scrpt = other.GetComponent<playerMovement>();
            scrpt._stopMove = true;
            scrpt._dialogeGoing = true;
            scrpt.NPStrans = NPSPos.transform;
            textObj.SetActive(true);
            _i = 0;
            _textIndex = 0;
            _textArray = words;
            _startTimer = Speed;
            SwitchText();
        }
    }
}