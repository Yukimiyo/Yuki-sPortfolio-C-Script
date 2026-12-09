using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Scenario/ScenarioData")]
public class ScenarioData : ScriptableObject //これがアセットになる
{
    public List<ScenarioLine> lines;

    public string nextSceneName;

    public bool hasChoice;

    public ChoiceData choiceData;
}
