using UnityEngine;

[CreateAssetMenu(fileName = "PawnInfo", menuName = "Scriptable Objects/Pawns/PawnInfo")]
public class PawnInfo : ScriptableObject
{
    [Header ("Identification")]
    public string basePawnName;    
    public TeamsEnum team;

    [Header ("Movement")]
    public int baseMoveSpeed;
    public int baseMovePoints;

    [Header ("Combat")]
    public int baseActionPoints;
    public int baseMaxHealth;
    public int baseCurrentHealth;
    public int baseAccuracy;  
    public int baseDefence; 
    public int baseEvasion;

    [Header ("Aim")]
    [Tooltip("0 = untrained (accuracy circles x1.5), 100 = expert (x0.5). Progression comes later.")]
    [Range(0f, 100f)] public float baseAimSkill = 50f;
}
