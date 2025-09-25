using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LastWriteLeave : Sounds
{
    public GameObject but;
    public GameObject LastFade;
    public GameObject EnterPanel;
    playerMovement playerMovement;
    private void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<playerMovement>();
    }
    public void Appearance()
    {
        gameObject.SetActive(true);
        Destroy( but );
    }
    public void Fade()
    {
        PlaySoundUnder(sounds[0], pos: playerMovement.gameObject.transform);
        LastFade.SetActive(true);
    }
    public void EnterPane()
    {
        EnterPanel.SetActive(false);
        Destroy(EnterPanel);
    }

    public void LastScene()
    {
        SceneManager.LoadScene(1);
    }

}
