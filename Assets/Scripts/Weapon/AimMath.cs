using UnityEngine;

/// <summary>
/// Accuracy circle sizes in DEGREES (a cone around the aim direction).
/// ring 0 = core (green), 1 = mid (orange), 2 = outer (red).
/// </summary>
public readonly struct AimRadii
{
    public readonly float core;
    public readonly float mid;
    public readonly float outer;

    public AimRadii(float core, float mid, float outer)
    {
        this.core = core;
        this.mid = mid;
        this.outer = outer;
    }

    public float this[int ring] => ring == 0 ? core : (ring == 1 ? mid : outer);
}

/// <summary>
/// Pure accuracy math shared by the live preview and the real shots,
/// so what the player sees is exactly what gets simulated.
/// </summary>
public static class AimMath
{
    public const float NoviceScale = 1.5f;   // skill 0   -> circles x1.5
    public const float ExpertScale = 0.5f;   // skill 100 -> circles x0.5

    public static float SkillScale(float skill)
    {
        return Mathf.Lerp(NoviceScale, ExpertScale, Mathf.Clamp01(skill / 100f));
    }

    /// <summary>Mid and outer circles grow with every bullet past the mid limit (if drift is on).</summary>
    public static float DriftScale(WeaponInfo weapon, int bullets)
    {
        if (!weapon.driftEnabled || bullets <= weapon.midBulletsEnd) return 1f;
        return 1f + weapon.driftPerBullet * (bullets - weapon.midBulletsEnd);
    }

    public static AimRadii GetRadii(WeaponInfo weapon, float skill, float distance, int bullets)
    {
        float k = weapon.RangeMultiplier(distance) * SkillScale(skill);
        float drift = DriftScale(weapon, bullets);

        return new AimRadii(
            weapon.coreAngle * k,
            weapon.midAngle * k * drift,
            weapon.outerAngle * k * drift);
    }

    /// <summary>Which ring the bullet lands in. bulletIndex is 0-based.</summary>
    public static int RingOf(WeaponInfo weapon, int bulletIndex)
    {
        int number = bulletIndex + 1;
        if (number <= weapon.coreBullets) return 0;
        if (number <= weapon.midBulletsEnd) return 1;
        return 2;
    }

    /// <summary>How many of the volley's bullets land in (core, mid, outer).</summary>
    public static Vector3Int RingCounts(WeaponInfo weapon, int bullets)
    {
        int core = Mathf.Min(bullets, weapon.coreBullets);
        int mid = Mathf.Clamp(bullets - weapon.coreBullets, 0, weapon.midBulletsEnd - weapon.coreBullets);
        int outer = Mathf.Max(0, bullets - weapon.midBulletsEnd);
        return new Vector3Int(core, mid, outer);
    }

    /// <summary>Random direction inside the ring between innerDeg and outerDeg around dir.</summary>
    public static Vector3 SampleDirection(Vector3 dir, float innerDeg, float outerDeg)
    {
        // sqrt keeps the points evenly spread over the ring's area
        float angle = Mathf.Sqrt(Mathf.Lerp(innerDeg * innerDeg, outerDeg * outerDeg, Random.value));
        return Deflect(dir, angle, Random.value * 360f);
    }

    /// <summary>Tilts dir away from itself by angleDeg, then spins that tilt around dir by spinDeg.</summary>
    public static Vector3 Deflect(Vector3 dir, float angleDeg, float spinDeg)
    {
        dir.Normalize();

        Vector3 side = Vector3.Cross(dir, Vector3.up);
        if (side.sqrMagnitude < 1e-4f) side = Vector3.Cross(dir, Vector3.right); // looking straight up/down
        side.Normalize();

        Vector3 tilted = Quaternion.AngleAxis(angleDeg, side) * dir;
        return Quaternion.AngleAxis(spinDeg, dir) * tilted;
    }

    /// <summary>Screen radius in pixels of a cone with the given half-angle, for the camera's current FOV.</summary>
    public static float AngleToPixels(float angleDeg, Camera cam)
    {
        float halfFov = cam.fieldOfView * 0.5f * Mathf.Deg2Rad;
        return Mathf.Tan(angleDeg * Mathf.Deg2Rad) / Mathf.Tan(halfFov) * (cam.pixelHeight * 0.5f);
    }
}
