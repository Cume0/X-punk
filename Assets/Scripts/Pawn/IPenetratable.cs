using UnityEngine;

public interface IPenetratable
{
    public int armorClass { get; set; }
    PenetrationResult PenetrateArmor(float damage, int armorPenetration, Pawn shooter, RaycastHit hit);
}