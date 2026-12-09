using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("ScenarioDatas")]
    public ScenarioData gameOverScenario;
    public ScenarioData gameOverScenario2;
    public ScenarioData goalScenario;

    [Header("Texts")]
    public TextMeshProUGUI countText;
    public TextMeshProUGUI messageText;

    [Header("gameObejcts")]
    [SerializeField] GameObject UIs;
    [SerializeField] GameObject Panel;

    [Header("LoadingDatas")]
    public LoadingData TimeUpLoading;
    public LoadingData HPZeroLoading;
    public LoadingData GettingGoalLoading;

    public bool canPlay = false;
    public bool startPhase = false;

    [Header("SEs")]
    public AudioClip StartSE1;
    public AudioClip StartSE2;
    public AudioClip ClearSE;
    public AudioClip GameOverSE1;
    public AudioClip GameOverSE2;

    [Header("BGMs")]
    public AudioClip GameBGM;

    public RandomUI randomUI;

    public BlumiEye blumiEye;


    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        //SoundManager.Instance.StopBGM();
        Panel.SetActive(true);
        UIs.SetActive(false);
        countText.gameObject.SetActive(false);
        messageText.gameObject.SetActive(false);
        StartCoroutine(StartCountdown());
    }

    public void GameOver1()
    {
        SoundManager.Instance.PlaySE(GameOverSE1);
        StartCoroutine(TimeUp());
    }

    public void GameOver2()
    {
        SoundManager.Instance.PlaySE(GameOverSE2);
        StartCoroutine(HPZero());
    }

    public void Clear()
    {
        blumiEye.EyePanel.SetActive(false);

        blumiEye.ASprite.color = new Color32(255, 255, 255, 0);
        blumiEye.BSprite.color = new Color32(255, 255, 255, 0);
        blumiEye.CSprite.color = new Color32(255, 255, 255, 0);
        blumiEye.DSprite.color = new Color32(255, 255, 255, 0);
        blumiEye.ESprite.color = new Color32(255, 255, 255, 0);
        blumiEye.FSprite.color = new Color32(255, 255, 255, 255);

        blumiEye.isOnEye = false;
        SoundManager.Instance.PlaySE(ClearSE);
        StartCoroutine(ReachToGoal());
    }

    IEnumerator StartCountdown()
    {
        startPhase = true;
        canPlay = false;
        SoundManager.Instance.StopBGM();

        countText.gameObject.SetActive(true);

        countText.text = "3";
        SoundManager.Instance.PlaySE(StartSE1);
        yield return new WaitForSeconds(0.7f);

        countText.text = "2";
        SoundManager.Instance.PlaySE(StartSE1);
        yield return new WaitForSeconds(1f);

        countText.text = "1";
        SoundManager.Instance.PlaySE(StartSE1);
        yield return new WaitForSeconds(1f);

        countText.text = "START!";
        SoundManager.Instance.PlaySE(StartSE2);

        yield return new WaitForSeconds(0.5f);
        SoundManager.Instance.PlayBGM(GameBGM);
        countText.gameObject.SetActive(false);
        Panel.SetActive(false);
        UIs.SetActive(true);
        randomUI.LogStart();
        canPlay = true;
        startPhase = false;
    }

    IEnumerator TimeUp()
    {
        canPlay = false;
        UIs.SetActive(false);
        Panel.SetActive(true);

        messageText.text = "TIME UP!";

        messageText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2);

        ScenarioLoader.nextScenario = gameOverScenario;
        LoadingLoader.nextLoading = TimeUpLoading;
        LoadingLoader.nextScene = "ScenarioScene";
        SceneManager.LoadScene("LoadingScene");
    }

    IEnumerator HPZero()
    {
        canPlay = false;
        UIs.SetActive(false);
        Panel.SetActive(false);

        yield return new WaitForSeconds(2);

        ScenarioLoader.nextScenario = gameOverScenario2;
        LoadingLoader.nextLoading = HPZeroLoading;
        LoadingLoader.nextScene = "ScenarioScene";
        SceneManager.LoadScene("LoadingScene");
    }

    IEnumerator ReachToGoal()
    {
        canPlay = false;
        UIs.SetActive(false);
        Panel.SetActive(true);

        countText.text = "NICE HOPPE!";
        countText.gameObject.SetActive(true);

        yield return new WaitForSeconds(2);

        ScenarioLoader.nextScenario = goalScenario;
        LoadingLoader.nextLoading = GettingGoalLoading;
        LoadingLoader.nextScene = "ScenarioScene";
        SceneManager.LoadScene("LoadingScene");
    }
}
