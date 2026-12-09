using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BlumiEye : MonoBehaviour
{
    public GameObject EyePanel;

    public bool isOnEye;

    public SpriteRenderer ASprite;
    public SpriteRenderer BSprite;
    public SpriteRenderer CSprite;
    public SpriteRenderer DSprite;
    public SpriteRenderer ESprite;
    public SpriteRenderer FSprite;

    public AudioClip OpenSE;
    public AudioClip CloseSE;

    public GameObject Blumi;

    void Start()
    {
        EyePanel.SetActive(false);
        Blumi.SetActive(false);

        ASprite.color = new Color32(255, 255, 255, 0);
        BSprite.color = new Color32(255, 255, 255, 0);
        CSprite.color = new Color32(255, 255, 255, 0);
        DSprite.color = new Color32(255, 255, 255, 0);
        ESprite.color = new Color32(255, 255, 255, 0);
        FSprite.color = new Color32(255, 255, 255, 255);

        isOnEye = false;
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(1))
        {
            if(isOnEye)
            {
                SoundManager.Instance.PlaySE(CloseSE);
                Blumi.SetActive(false);
                EyePanel.SetActive(false);

                ASprite.color = new Color32(255, 255, 255, 0);
                BSprite.color = new Color32(255, 255, 255, 0);
                CSprite.color = new Color32(255, 255, 255, 0);
                DSprite.color = new Color32(255, 255, 255, 0);
                ESprite.color = new Color32(255, 255, 255, 0);
                FSprite.color = new Color32(255, 255, 255, 255);

                isOnEye = false;
            }
            else
            {
                SoundManager.Instance.PlaySE(OpenSE);
                Blumi.SetActive(true);
                EyePanel.SetActive(true);

                ASprite.color = new Color32(255, 255, 255, 255);
                BSprite.color = new Color32(255, 255, 255, 255);
                CSprite.color = new Color32(255, 255, 255, 255);
                DSprite.color = new Color32(255, 255, 255, 255);
                ESprite.color = new Color32(255, 255, 255, 255);
                FSprite.color = new Color32(130, 130, 130, 255);

                isOnEye = true;
            }
        }
    }
}
