using UnityEngine;

public class RangedWeapon : Weapon
{
    [Header("BaseData")]
    public Pawn owner;
    public WeaponInfo info;
    public BallisticProjectileData ballisticProjectileData;

    [Header("View")]
    public string weaponName;
    public GameObject weaponPrefab;
    public GameObject bulletPrefab;
    public AudioClip shootSoundl;

    [Header("Components")]
    public Transform leftGripTransform;
    public Transform rightGripTransform;
    public Transform barrelTransform;

    public void Initialize(WeaponInfo weaponInfo, Pawn owner)
    {
        this.owner = owner;
        info = weaponInfo;
        ballisticProjectileData = weaponInfo.bulletPrefab.GetComponent<BallisticProjectile>().ballisticProjectileData;

        barrelTransform = GetComponentInChildren<Barrel>().transform;

        weaponName = weaponInfo.weaponName;
        weaponPrefab = weaponInfo.weaponPrefab;
        bulletPrefab = weaponInfo.bulletPrefab;
        shootSoundl = weaponInfo.shootSoundl;
    }

    /// <summary>
    /// Fires ONE shot toward aimDirection. A shot is one projectile for most weapons,
    /// or pelletsPerShot projectiles (each with its own small spread) for shotguns.
    /// </summary>
    public void FireShot(Vector3 aimDirection)
    {
        int pellets = Mathf.Max(1, info.pelletsPerShot);

        for (int p = 0; p < pellets; p++)
        {
            Vector3 direction = aimDirection;

            if (pellets > 1 && info.pelletSpreadAngle > 0f)
            {
                direction = AimMath.SampleDirection(aimDirection, 0f, info.pelletSpreadAngle);
            }

            GameObject projectile = Instantiate(bulletPrefab, barrelTransform.position, Quaternion.LookRotation(direction));

            projectile.GetComponent<BallisticProjectile>().Initialize(
                ballisticProjectileData.baseDamage,
                ballisticProjectileData.baseArmorPenetration,
                owner,
                direction,
                ballisticProjectileData.baseInitialSpeed);
        }
    }
}
