using System.Collections.Generic;
using System.Linq;
using Cumeo.Utils;
using UnityEngine;

public class BallisticProjectile : MonoBehaviour
{
    public BallisticProjectileData ballisticProjectileData;

    [ReadOnly] public int currentDamage;
    [ReadOnly] public int currentArmorPen;
    private Pawn shooter;

    public AnimationCurve damageDecayCurve = AnimationCurve.Linear(0, 1, 3, 0.5f);
    public AnimationCurve armorPenDecayCurve = AnimationCurve.Linear(0, 1, 3, 0.5f);
    private LayerMask collisionMask;
    
    public Vector3 currentVelocity;
    [ReadOnly] public float flightTime;
    [ReadOnly]public float gravity = 0f;

    public void Initialize(int damage, int armorPen, Pawn owner, Vector3 direction, float initialSpeed)
    {
        currentDamage = damage;
        currentArmorPen = armorPen;
        shooter = owner;
        
        currentVelocity = direction.normalized * initialSpeed;
        flightTime = 0f;
        collisionMask = ~LayerMask.GetMask("Projectile");
    }

    private void Update()
    {
        flightTime += Time.deltaTime;

        // 1. Применяем гравитацию
        currentVelocity += Vector3.down * gravity * Time.deltaTime;

        Vector3 displacement = currentVelocity * Time.deltaTime;
        float distance = displacement.magnitude;

        // 2. Проверяем ВСЕ столкновения cо слоем Projectile на этом участке пути
        RaycastHit[] hits = Physics.RaycastAll(transform.position, displacement.normalized, distance, collisionMask);

        if (hits.Length > 0)
        {
            print($"Targets hit: {hits.Length}");
            // Сортируем попадания по возрастанию дистанции (от ближайшего к дальнему)
            var sortedHits = hits.OrderBy(h => h.distance).ToArray();

            if (ProcessChainCollisions(sortedHits))
            {
                // Если пуля полностью застряла/разрушилась в процессе обработки цепочки
                return; 
            }
        }

        // Если пуля не застряла, продолжаем полет
        transform.position += displacement;
        
        if (currentVelocity != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(currentVelocity);
        }

        if (flightTime > 5f || currentDamage <= 0) 
        {
            print($"Bullet destroyed due to time or damage: {gameObject.name}");
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Обрабатывает цепочку препятствий. Возвращает true, если пуля должна уничтожиться.
    /// </summary>
    private bool ProcessChainCollisions(RaycastHit[] sortedHits)
    {
        // Рассчитываем базовое затухание от времени полета на момент этого кадра
        float timeDecayDamage = damageDecayCurve.Evaluate(flightTime);
        float timeDecayPen = armorPenDecayCurve.Evaluate(flightTime);

        HashSet<Collider> processedColliders = new HashSet<Collider>();

        foreach (RaycastHit hit in sortedHits)
        {
            if (hit.collider.GetComponent<Pawn>())
            {
                continue; // Игнорируем попадания по самим Pawn, обрабатываем через их HurtBox
            }

            if (processedColliders.Contains(hit.collider))
            {
                continue; // Уже обработали этот коллайдер в текущей цепочке
            }

            processedColliders.Add(hit.collider);
            
            // Корректируем текущий урон с учетом времени полета перед каждым столкновением
            int finalDamage = Mathf.RoundToInt(currentDamage * timeDecayDamage);
            int finalArmorPen = Mathf.RoundToInt(currentArmorPen * timeDecayPen);

            if (finalDamage <= 0)
            {
                print("Bullet has no damage left after decay."); 
                return true; // Пуля исчерпала урон по дороге
            }

            // Проверяем, куда попали (объект должен иметь скрипт с интерфейсом IPenetratable)
            HurtBox target = hit.collider.GetComponent<HurtBox>();
            
            if (target != null)
            {
                print("Hit penetratable object: " + hit.collider.name);
                // Вызываем получение урона. Метод ДОЛЖЕН возвращать остаток пробивной силы пули 
                // после прохождения через объект (например, забор заберет 15 укрытия, броня врага — 30).
                PenetrationResult result = target.delegatePenetrateArmor(finalDamage, finalArmorPen, shooter, hit);

                // Запоминаем новые ослабленные параметры пули для следующих объектов в цепочке
                currentDamage = result.remainingDamage;
                currentArmorPen = result.remainingArmorPen;

                // Спавн визуальных эффектов (искры, кровь) в hit.point
                // ...

                // Если объект непреодолим или у пули кончилась энергия пробития
                if (result.isBulletStopped || currentDamage <= 0)
                {
                    transform.position = hit.point; // Визуально останавливаем пулю в точке застревания
                    Destroy(gameObject);
                    print("Bullet stopped by object: " + hit.collider.name);
                    return true;
                }
            }
            else
            {
                // Если попали в абсолютно непробиваемый объект без IDamageable (например, ландшафт карты)
                print("Hit NON penetratable object: " + hit.collider.name);
                transform.position = hit.point;
                Destroy(gameObject);
                return true;
            }
        }

        return false; // Пуля пробила всё на этом кадре и может лететь дальше
    }
}
