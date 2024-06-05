using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButESCmune : Sounds
{
    playerMovement playerMovement;
    private void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<playerMovement>();
    }

    public void Resume()
    {
        playerMovement.OffESC();
        PlaySoundUnder(sounds[0], pos:playerMovement.gameObject.transform);
    }

    public void StartOver()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("StartOver");
        PlaySoundUnder(sounds[0], pos: playerMovement.gameObject.transform);
    }

    public void Exit()
    {
        Application.Quit();
        Debug.Log("Exit");
        PlaySoundUnder(sounds[0], pos: playerMovement.gameObject.transform);
    }
}
