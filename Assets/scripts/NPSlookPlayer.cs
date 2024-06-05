using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPSlookPlayer : MonoBehaviour
{
    public Transform PlayerTransform;

    private SpriteRenderer srNPS;

    private void Start()
    {
        srNPS = gameObject.GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if(PlayerTransform.position.x < transform.position.x)
        {
            srNPS.flipX = true;
        }
        else
        {
            srNPS.flipX = false;
        }
    }
}
