using UnityEngine;

public class HurtBox : MonoBehaviour
{
    private BodyPart parentPart;
    private Pawn owner;
    public void Initialize(BodyPart bodyPart, Pawn pawn)
    {
        parentPart = bodyPart;
        owner = pawn;
    }

    public PenetrationResult delegatePenetrateArmor(float incomingDamage, int incomingArmorPen, Pawn shooter, RaycastHit hit)
    {
        return parentPart.PenetrateArmor(incomingDamage, incomingArmorPen, shooter, hit);
    }

    public Pawn getOwner()
    {
        return owner;
    }
}
