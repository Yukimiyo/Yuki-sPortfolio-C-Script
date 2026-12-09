using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    [Header("制限時間")]
    public static float timeLimit = 100f;

    [Header("UI")]
    public TextMeshProUGUI timerText;

    private bool isTimeUp = false;

    private void Start()
    {
        timeLimit = 100f;
    }

    private void Update()
    {
        if(!GameManager.Instance.canPlay)
        {
            return;
        }

        if(isTimeUp)
        {
            return;
        }

        timeLimit -= Time.deltaTime;

        if(timeLimit  <= 0)
        {
            timeLimit = 0;
            isTimeUp = true;
            TimeUp();
        }

        timerText.text = Mathf.CeilToInt(timeLimit).ToString();
    }

    void TimeUp()
    {
        Debug.Log("エーリアース…サービス終了…");
        GameManager.Instance.GameOver1();
    }

}
