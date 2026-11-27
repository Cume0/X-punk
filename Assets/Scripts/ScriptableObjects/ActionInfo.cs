using UnityEngine;

[CreateAssetMenu(fileName = "NewAction", menuName = "Scriptable Objects/Actions")]
public class ActionData : ScriptableObject
{
    [Header("UI")]
    public string actionName;
    public Sprite icon;
    public string description;

    [Header("Action Points Economy")]
    public int apCost = 1;
    public bool endsTurn;

    [Header("Logic")]
    public BaseAction logicPrefab;
}
