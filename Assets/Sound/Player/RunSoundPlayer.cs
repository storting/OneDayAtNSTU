using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunSoundPlayer : Sounds
{
    public playerMovement playerMovement;

    private void Start()
    {
        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<playerMovement>();
    }
    private void Top()
    {
        if (playerMovement._isGraunded)
        {
            PlaySound(sounds[0]);
        }
        
    }
}
