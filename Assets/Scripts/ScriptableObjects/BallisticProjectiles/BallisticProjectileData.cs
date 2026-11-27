using UnityEngine;

[CreateAssetMenu(fileName = "NewBallisticProjectile", menuName = "Scriptable Objects/Ballistic Projectiles")]
public class BallisticProjectileData : ScriptableObject
{
    [Header("UI")]
    public string projectileName;
    public Sprite icon;
    public string description;

    [Header("Physics")]
    public float baseInitialSpeed;

    [Header("Combat")]
    public int baseDamage;
    public int baseArmorPenetration;
}
