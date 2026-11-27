using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponInfo", menuName = "Scriptable Objects/WeaponInfo")]
public class WeaponInfo : ScriptableObject
{
    [Header("View")]
    public string weaponName;
    public GameObject weaponPrefab;
    public GameObject bulletPrefab;
    public AudioClip shootSoundl;

    [Header("Stats")]
    public int attackDamage;
    public int armorPenetration;

    [Header("Accuracy circles (angles in degrees, for an average-skill shooter)")]
    [Tooltip("Circle for the first bullet(s). Green.")]
    public float coreAngle = 0.5f;
    [Tooltip("Ring for the middle bullets. Orange.")]
    public float midAngle = 1.5f;
    [Tooltip("Ring for the remaining bullets. Red.")]
    public float outerAngle = 3f;

    [Tooltip("X = distance to target in meters, Y = multiplier on every circle (1 = tightest, higher = wider). " +
             "Low near the weapon's best range, rising away from it.")]
    public AnimationCurve rangeCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(100f, 1f));

    [Header("Volley")]
    public int minBullets = 1;
    public int maxBullets = 10;

    [Tooltip("Bullets 1..this land in the core circle.")]
    public int coreBullets = 1;
    [Tooltip("Bullets after the core, up to and including this one, land in the mid ring. The rest land in the outer ring.")]
    public int midBulletsEnd = 5;

    public bool driftEnabled = true;
    [Tooltip("Mid and outer circles grow by this fraction per bullet past 'midBulletsEnd'.")]
    public float driftPerBullet = 0.02f;

    [Tooltip("Seconds between shots in a volley. 0 = all at once.")]
    public float shotInterval = 0.1f;

    [Tooltip("Projectiles fired by ONE shot. 1 for normal weapons, more for shotguns.")]
    public int pelletsPerShot = 1;
    [Tooltip("Extra random spread of the pellets of a single shot, in degrees.")]
    public float pelletSpreadAngle = 0f;

    [Tooltip("Action points spent by the whole volley.")]
    public int actionPointCost = 1;

    [Header("Legacy (no longer used by the aiming system)")]
    public int shotsPerAction;
    public int maxDispersionAngle;
    public int minDispersionAngle;
    public int attackRange;

    public float RangeMultiplier(float distance)
    {
        return rangeCurve.Evaluate(distance);
    }

    private void OnValidate()
    {
        minBullets = Mathf.Max(1, minBullets);
        maxBullets = Mathf.Max(minBullets, maxBullets);
        coreBullets = Mathf.Max(1, coreBullets);
        midBulletsEnd = Mathf.Max(coreBullets, midBulletsEnd);
        pelletsPerShot = Mathf.Max(1, pelletsPerShot);
        actionPointCost = Mathf.Max(0, actionPointCost);
        midAngle = Mathf.Max(coreAngle, midAngle);
        outerAngle = Mathf.Max(midAngle, outerAngle);
    }
}
