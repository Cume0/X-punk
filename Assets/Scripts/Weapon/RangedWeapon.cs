using UnityEngine;

public class RangedWeapon : Weapon
{
    [Header("BaseData")]
    public Pawn owner;
    public BallisticProjectileData ballisticProjectileData;

    [Header("View")]
    public string weaponName;
    public GameObject weaponPrefab;
    public GameObject bulletPrefab;
    public AudioClip shootSoundl;

    [Header("Stats")]
    public int shotsPerAction;

    public int maxDispersionAngle;
    public int minDispersionAngle;

    public int attackRange;
    public int armorPenetration;

    [Header("Components")]
    public Transform leftGripTransform;
    public Transform rightGripTransform;
    public Transform barrelTransform;

    public void Initialize(WeaponInfo weaponInfo, Pawn owner)
    {
        this.owner = owner;
        ballisticProjectileData = weaponInfo.bulletPrefab.GetComponent<BallisticProjectile>().ballisticProjectileData;

        barrelTransform = GetComponentInChildren<Barrel>().transform;

        weaponName = weaponInfo.weaponName;
        weaponPrefab = weaponInfo.weaponPrefab;
        bulletPrefab = weaponInfo.bulletPrefab;
        shootSoundl = weaponInfo.shootSoundl;

        shotsPerAction = weaponInfo.shotsPerAction;

        maxDispersionAngle = weaponInfo.maxDispersionAngle;
        minDispersionAngle = weaponInfo.minDispersionAngle;

        attackRange = weaponInfo.attackRange;
        armorPenetration = weaponInfo.armorPenetration;
    }

    public void Shoot(int amount )
    {
        print($"Shoted bullet prefab: {bulletPrefab.name}");

        GameObject shotedBulletPrefab = Instantiate(bulletPrefab, barrelTransform.position, barrelTransform.rotation);

        shotedBulletPrefab.GetComponent<BallisticProjectile>().Initialize(ballisticProjectileData.baseDamage, ballisticProjectileData.baseArmorPenetration, owner, barrelTransform.forward, ballisticProjectileData.baseInitialSpeed);
    }
}
