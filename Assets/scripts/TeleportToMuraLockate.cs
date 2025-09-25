using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportToMuraLockate : MonoBehaviour
{
    public Transform playerTrn;
    public Transform MuraPointTrn;

    private void MuraTeleportPoint()
    {
        playerTrn.transform.position = MuraPointTrn.transform.position;
    }
}
