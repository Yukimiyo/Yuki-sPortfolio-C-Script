using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ScenarioLine  //ˆêƒRƒ}‚Ìî•ñ
{
    public Sprite background;

    public Sprite eventImage;

    public Sprite character;

    public string speaker;

    public Color nameColor = Color.white;


    public LineEventType eventType;

    public AudioClip se;
    public AudioClip bgm;

    public ScenarioData nextScenario;
    public LoadingData loadNextData;

    public string sceneName;

    [TextArea(3, 6)]
    public string message;
}
