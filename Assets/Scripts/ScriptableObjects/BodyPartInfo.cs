using UnityEngine;

[CreateAssetMenu(fileName = "BodyPartInfo", menuName = "Scriptable Objects/Armor/BodyPartInfo")]
public class BodyPartInfo : ScriptableObject
{
    [Header ("Identification")]
    public string BodyPartName;    
    public BodyPartTypeEnum BodyPartType;

    [Header ("Stats")]
    public int baseMaxHealth;
    public int baseCurrentHealth;
    public int baseArmorClass;
    public int baseDamageMultiplier;
}
