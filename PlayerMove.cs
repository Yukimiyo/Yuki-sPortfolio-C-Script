using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMove : MonoBehaviour
{

    Rigidbody2D rb;
    SpriteRenderer sr;

    public float maxJumpPower = 7f;
    public float minJumpPower = 2f;
    public float chargeSpeed = 5f;

    public float moveSpeed = 5f;
    public float CMovespeed = 5f;

    private float currentCharge;
    private bool isCharging;


    [SerializeField] GroundChecker groundChecker;
    [SerializeField] Slider chargeGauge;

    public AudioClip JumpSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        groundChecker.isJump = false;

    }

    void Update()
    {
        if (!GameManager.Instance.canPlay)
        {
           return;
        }

        float moveX = Input.GetAxisRaw("Horizontal");

        if(isCharging)
        {
            rb.velocity = new Vector2(moveX * CMovespeed, rb.velocity.y);
        }
        else
        {
            rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y); //‰¡ˆÚ“®;
        }

        if(Input.GetKey(KeyCode.D))
        {
            sr.flipX = false;
        }
        else if(Input.GetKey(KeyCode.A))
        {
            sr.flipX = true;
        }


        if(SettingPanelGame1.IsSpace)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                HoverCheck.isHover = false;

                if (!groundChecker.isJump && !isCharging)
                {
                    isCharging = true;
                    chargeGauge.gameObject.SetActive(true);
                    currentCharge = minJumpPower;
                }
                else
                {
                    //rb.velocity = Vector2.zero;
                }
            }
        }

        if (isCharging)
        {
            currentCharge += chargeSpeed * Time.deltaTime;
            chargeGauge.value = Mathf.InverseLerp(minJumpPower, maxJumpPower, currentCharge);

            currentCharge = Mathf.Clamp(currentCharge, minJumpPower, maxJumpPower);
        }

        if(SettingPanelGame1.IsSpace && isCharging)
        {
            if (Input.GetKeyUp(KeyCode.Space))
            {

                if (isCharging)
                {
                    SoundManager.Instance.PlaySE(JumpSound);
                    rb.velocity = new Vector2(rb.velocity.x, currentCharge);
                }

                chargeGauge.value = 0;
                isCharging = false;
                chargeGauge.gameObject.SetActive(false);
            }
        }
        //____________________________________________________________________________________

        if(HoverCheck.isHover && !SettingPanelGame1.IsSpace)
        {
            if (Input.GetMouseButton(0))
            {

                if (!groundChecker.isJump && !isCharging)
                {
                    isCharging = true;
                    chargeGauge.gameObject.SetActive(true);
                    currentCharge = minJumpPower;
                }
                else
                {
                    //rb.velocity = Vector2.zero;
                }
            }
        }

        if (isCharging)
        {
            currentCharge += chargeSpeed * Time.deltaTime;
            chargeGauge.value = Mathf.InverseLerp(minJumpPower, maxJumpPower, currentCharge);

            currentCharge = Mathf.Clamp(currentCharge, minJumpPower, maxJumpPower);
        }

        if(HoverCheck.isHover && isCharging && !SettingPanelGame1.IsSpace)
        {
            if (Input.GetMouseButtonUp(0))
            {
                if (isCharging)
                {
                    SoundManager.Instance.PlaySE(JumpSound);
                    rb.velocity = new Vector2(rb.velocity.x, currentCharge);
                }

                chargeGauge.value = 0;
                isCharging = false;
                chargeGauge.gameObject.SetActive(false);
            }
        }
    }

    //public void Stay()
    //{
    //rb.velocity = Vector2.zero;
    //}
}