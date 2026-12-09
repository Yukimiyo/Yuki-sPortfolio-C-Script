using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundChecker : MonoBehaviour
{
    [SerializeField] PlayerMove playerMove;

    public bool isJump;
    private string groundTag = "Ground";

    public AudioClip TyakutiSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == groundTag)
        {
            SoundManager.Instance.PlaySE(TyakutiSound);
            isJump = true;
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == groundTag)
        {
 
            isJump = false;

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == groundTag)
        {
            isJump = true;
        }
    }
}
