using System.Collections.Generic;
using UnityEngine;

public class BodyPart : MonoBehaviour, IDamageable, IPenetratable
{
    [SerializeField] BodyPartInfo bodyPartInfo;
    BodyPartTypeEnum bodyPartType;

    [HideInInspector] public Pawn owner;

    public int MaxHealth;
    public int CurrentHealth;

    public int armorClass;
    public float damageMultiplier;

    private IDamageable parentDamageable;
    private List<HurtBox> assignedHurtBoxes = new List<HurtBox>();

    int IDamageable.CurrentHealth { get => CurrentHealth; set => CurrentHealth = value; }
    int IDamageable.MaxHealth { get => MaxHealth; set => MaxHealth = value; }

    int IPenetratable.armorClass { get => armorClass; set => armorClass = value; }
    
    public void Initialize(Pawn pawn)
    {
        owner = pawn;
        bodyPartType = bodyPartInfo.BodyPartType;
        MaxHealth = bodyPartInfo.baseMaxHealth;
        CurrentHealth = bodyPartInfo.baseCurrentHealth;
        
        armorClass = bodyPartInfo.baseArmorClass;
        damageMultiplier = bodyPartInfo.baseDamageMultiplier;

        parentDamageable = transform.parent.GetComponentInParent<IDamageable>();

        InitializeBodyPart();
    }

    public void TakeDamage(int Damage)
    {
        CurrentHealth -= Damage;
        parentDamageable.TakeDamage(Damage);
    }

    public PenetrationResult PenetrateArmor(float incomingDamage, int incomingArmorPen, Pawn shooter, RaycastHit hit)
    {
        int roundedDamage = Mathf.RoundToInt(incomingDamage);

        // Ваша будущая математика условий:
        if (incomingArmorPen >= armorClass)
        {
            // Пуля ПРОБИЛА укрытие
            TakeDamage(roundedDamage); // Получаем полный урон
            
            return new PenetrationResult(roundedDamage - 10, incomingArmorPen - armorClass, false); // Ослабляем пулю для следующих объектов в цепочке
        }
        else
        {
            // Пуля НЕ пробила укрытие
            TakeDamage(roundedDamage / 2);
            
            return new PenetrationResult(0, 0, true); // Пуля застряла
        }
    }

    /*
        Support methods
    */
    public void InitializeBodyPart()
    {
        assignedHurtBoxes.Clear();

        if (transform.parent == null) return;
        CollectHurtBoxes(transform.parent);

        Debug.Log($"[{name}]: Инициализировано хитбоксов: {assignedHurtBoxes.Count}");
    }

    private void CollectHurtBoxes(Transform bone)
    {
        foreach (Transform child in bone)
        {
            if (child.TryGetComponent(out BodyPart _)) continue;
            if (BelongsToAnotherBodyPart(child)) continue;

            if (child.TryGetComponent(out HurtBox hb))
            {
                assignedHurtBoxes.Add(hb);
                hb.Initialize(this, owner);
            }

            CollectHurtBoxes(child);
        }
    }

    private bool BelongsToAnotherBodyPart(Transform bone)
    {
        foreach (Transform child in bone)
            if (child.TryGetComponent(out BodyPart bp) && bp != this)
                return true;
        return false;
    }
}
