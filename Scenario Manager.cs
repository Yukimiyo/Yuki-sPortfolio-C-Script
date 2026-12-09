using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public enum LineEventType
{
    None,
    PlaySE,
    PlayBGM,
    LoadScenario,
    LoadScene
}

public class ScenarioManager : MonoBehaviour
{
    public ScenarioData scenario;

    public Image backgroundImage;
    public Image characterImage;
    public Image nameBackGround;
    public Image eventImage;

    public TextMeshProUGUI speakerText;
    public TextMeshProUGUI bodyText;

    public GameObject nextIcon;
    public GameObject choicePanel;

    public Image foodIcon1;
    public Image foodIcon2;
    public Image foodIcon3;

    public Button button1;
    public Button button2;
    public Button button3;

    public TextMeshProUGUI button1Text;
    public TextMeshProUGUI button2Text;
    public TextMeshProUGUI button3Text;

    public GameObject ChoiceStartPanel;

    public GameObject SkipPanel;

    bool isTyping = false;

    public static bool DuringOption;
    public bool IsSkipThinking;
    public bool IsWatchLog;

    public static bool IsChoiceCake;
    public static bool IsChoiceYokan;
    public static bool IsChoiceCandy;

    int currentIndex = 0;

    string currentMessage;
    Coroutine typingCoroutine;

    List<string> scenarioLogs = new List<string>();
    [SerializeField] GameObject logPanel;
    [SerializeField] Transform logContent;
    [SerializeField] GameObject logTextPrefab;

    public AudioClip ClickSE;
    public AudioClip CancelSE;

    public GameObject SkipButton;
    public GameObject LogButton;

    private void Start()
    {
        scenario = ScenarioLoader.nextScenario;
        eventImage.gameObject.SetActive(false);
        nextIcon.SetActive(false);
        choicePanel.SetActive(false);
        ChoiceStartPanel.SetActive(false);
        SkipPanel.SetActive(false);
        logPanel.SetActive(false);
        SkipButton.SetActive(true);
        LogButton.SetActive(true);
        IsWatchLog = false;
        DuringOption = false;
        IsSkipThinking = false;
        ShowLine();
    }
    public void OpenSkipPanel()
    {
        IsSkipThinking = true;
        SkipPanel.SetActive(true);
    }

    private void Update()
    {
        if(choicePanel.activeSelf)
        {
            return;
        }

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if(DuringOption)
            {
                DuringOption = false;
            }
            else
            {
                DuringOption = true;
            }
        }

        if(!DuringOption && !IsSkipThinking && !IsWatchLog)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (isTyping)
                {
                    StopCoroutine(typingCoroutine);

                    bodyText.text = currentMessage;

                    isTyping = false;
                    nextIcon.SetActive(true);
                }
                else
                {
                    NextLine();
                }
            }
        }
    }

    void ShowLine()
    {
        nextIcon.SetActive(false);

        ScenarioLine line = scenario.lines[currentIndex];

        backgroundImage.sprite = line.background;
        if (line.character == null)
        {
            characterImage.gameObject.SetActive(false);
        }
        else
        {
            characterImage.gameObject.SetActive(true);
            characterImage.sprite = line.character;
        }

        if(line.eventImage == null)
        {
            eventImage.gameObject.SetActive(false);
        }
        else
        {
            eventImage.gameObject.SetActive(true);
            eventImage.sprite = line.eventImage;
        }

        nameBackGround.color = line.nameColor;

        speakerText.text = line.speaker;

        currentMessage = line.message;
        
        scenarioLogs.Add("|" + line.speaker + "|" + " " + line.message + "\n" + "  ");

        typingCoroutine = StartCoroutine(TypeText(currentMessage));

        ExecuteEvent(line);
    }

    IEnumerator TypeText(string message)
    {
        isTyping = true;

        bodyText.text = "";

        foreach(char c in message)
        {
            bodyText.text += c;

            yield return new WaitForSeconds(0.03f);
        }

        isTyping = false;
        nextIcon.SetActive(true);
    }

    void ExecuteEvent(ScenarioLine line)
    {
        switch(line.eventType)
        {
            case LineEventType.None:
                break;

            case LineEventType.PlaySE:
                SoundManager.Instance.PlaySE(line.se);
                break;
            case LineEventType.PlayBGM:
                SoundManager.Instance.PlayBGM(line.bgm);
                break;

            case LineEventType.LoadScenario:
                Debug.Log(line.nextScenario.name);
                ScenarioLoader.nextScenario = line.nextScenario;
                Debug.Log(ScenarioLoader.nextScenario.name);
                currentIndex = 0;
                scenario = ScenarioLoader.nextScenario;

                break;

            case LineEventType.LoadScene:
                LoadingLoader.nextLoading = line.loadNextData;
                LoadingLoader.nextScene = line.sceneName;
                SceneManager.LoadScene("LoadingScene");
                break;
        }
    }

    void NextLine()
    {
        SoundManager.Instance.PlaySE(ClickSE);
        currentIndex++;

        if(currentIndex >= scenario.lines.Count)
        {
            if(scenario.hasChoice)
            {
                ShowChoice();
            }
            else
            {
                if(scenario.nextSceneName == null)
                {
                    return;
                }
                else
                {
                    SceneManager.LoadScene(scenario.nextSceneName);
                }
            }
            return;
        }

        ShowLine();
    }

    public void SkipScenario()
    {
        SoundManager.Instance.PlaySE(ClickSE);
        if(scenario.hasChoice)
        {
            currentIndex = scenario.lines.Count;
            SkipPanel.gameObject.SetActive(false);
        }
        else
        {
            currentIndex = scenario.lines.Count - 1;
            SkipPanel.gameObject.SetActive(false);
        }

        if (currentIndex >= scenario.lines.Count)
        {
            if (scenario.hasChoice)
            {
                ShowChoice();
            }
            else
            {
                if (scenario.nextSceneName == null)
                {
                    return;
                }
                else
                {
                    SceneManager.LoadScene(scenario.nextSceneName);
                }
            }
            return;
        }

        ShowLine();
    }


    public void SkipCancel()
    {
        SoundManager.Instance.PlaySE(CancelSE);
        IsSkipThinking = false;
        SkipPanel.SetActive(false);
    }

    void ShowChoice()
    {
        StartCoroutine(ChoiceStart());

        choicePanel.SetActive(true);

        foodIcon1.sprite = scenario.choiceData.options[0].FoodImage;

        foodIcon2.sprite = scenario.choiceData.options[1].FoodImage;

        foodIcon3.sprite = scenario.choiceData.options[2].FoodImage;

        button1Text.text = scenario.choiceData.options[0].buttonText;

        button2Text.text = scenario.choiceData.options[1].buttonText;

        button3Text.text = scenario.choiceData.options[2].buttonText;
    }

    IEnumerator ChoiceStart()
    {
        SkipButton.SetActive(false);
        ChoiceStartPanel.gameObject.SetActive(true);

        yield return new WaitForSeconds(1f);

        ChoiceStartPanel.gameObject.SetActive(false);
    }
    public void SelectChoice(int index)
    {
       SoundManager.Instance.PlaySE(ClickSE);
        if (scenario.choiceData.options[index].IsCake == true)
        {
            IsChoiceCake = true;
            SaveManager.Save();
        }
        else if (scenario.choiceData.options[index].IsYokan == true) 
        {
            IsChoiceYokan = true;
            SaveManager.Save();
        }
        else if (scenario.choiceData.options[index].IsCandy == true)
        {
            IsChoiceCandy = true;
            SaveManager.Save();
        }

       ScenarioLoader.nextScenario = scenario.choiceData.options[index].nextScenario;

       SceneManager.LoadScene("ScenarioScene");
    }

    public void OpenLog()
    {
        IsWatchLog = true;

        logPanel.SetActive(true);

        foreach(Transform child in logContent)
        {
            Destroy(child.gameObject);
        }

        foreach(string log in scenarioLogs)
        {
            GameObject newLog = Instantiate(logTextPrefab, logContent);

            TextMeshProUGUI text = newLog.GetComponent<TextMeshProUGUI>();

            text.text = log;
        }
    }

    public void CloseLog()
    {
        SoundManager.Instance.PlaySE(CancelSE);
        IsWatchLog = false;
        logPanel.SetActive(false);
    }
}
