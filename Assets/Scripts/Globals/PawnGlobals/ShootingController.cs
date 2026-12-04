using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AimPhase
{
    Browsing, // free look, circles follow the crosshair
    Locked,   // camera frozen, Fire is available
    Firing    // volley in progress
}

/// <summary>Everything the aim UI needs, rebuilt every frame by ShootingController.</summary>
public struct AimSnapshot
{
    public AimPhase phase;
    public bool hasTarget;        // false = nothing under the crosshair within range: hide the circles
    public float distance;        // meters to the aim point
    public float rangeMultiplier; // value of the weapon's range graph at that distance
    public float skill;

    public int bullets;
    public int minBullets;
    public int maxBullets;

    public AimRadii radii;        // degrees
    public Vector3Int ringCounts; // bullets landing in (core, mid, outer)

    public int actionCost;
    public bool canLock;
    public bool canFire;
}

public class ShootingController : MonoBehaviour
{
    [Header("Input (any of these can stay empty until you add the actions)")]
    [SerializeField] InputActionReference aimAction;     // zoom
    [SerializeField] InputActionReference cancelAction;  // unlock, then leave shooting mode
    [SerializeField] InputActionReference lockAction;    // "lockImputAction"
    [SerializeField] InputActionReference unlockAction;  // "unlockImputAction"
    [SerializeField] InputActionReference fireAction;    // optional hotkey; the Fire button calls Fire()

    [Header("Aim ray")]
    [SerializeField] LayerMask aimMask = ~0;
    [SerializeField] float maxAimDistance = 100f;

    [Header("Zoom")]
    [SerializeField] float normalFov = 80f;
    [SerializeField] float aimedFov = 40f;
    [SerializeField] float zoomSpeed = 5f;

    [Header("Volley")]
    [SerializeField] float postVolleyDelay = 0.6f;

    GameEvents gameEvents;
    Camera mainCamera;
    FirstPersonCameraController cameraController;

    GameObject selectedUnit;
    Pawn selectedUnitData;

    int projectileMask;
    readonly RaycastHit[] hitBuffer = new RaycastHit[32];

    AimPhase phase = AimPhase.Browsing;
    bool hasAimPoint;
    Vector3 aimPoint;
    float aimDistance;
    Vector3 lockedPoint;
    float lockedDistance;
    int bullets = 1;

    public AimSnapshot Snapshot { get; private set; }
    public AimPhase Phase => phase;
    public event Action<AimPhase> onPhaseChanged;

    public void Initialize()
    {
        gameEvents = GameManager.gameEvents;
        mainCamera = Camera.main;
        cameraController = mainCamera.GetComponent<FirstPersonCameraController>();
        projectileMask = LayerMask.GetMask("Projectile");

        gameEvents.onUnitSelection += UnitSelected;
        gameEvents.onUnitDeselection += UnitDeselected;

        gameEvents.onShootingModeActivated += ActivateShootingMode;
        gameEvents.onShootingModeDeactivated += DeactivateShootingMode;

        enabled = false;
    }

    private void UnitSelected(GameObject selectedUnit)
    {
        if (selectedUnit == null)
        {
            print("Selected unit is null");
            return;
        }

        this.selectedUnit = selectedUnit;
        selectedUnitData = selectedUnit.GetComponent<Pawn>();
    }

    private void UnitDeselected(GameObject deselectedUnit)
    {
        if (deselectedUnit == null || deselectedUnit != selectedUnit)
        {
            print("Deselected unit is null or not the currently selected unit");
            return;
        }

        selectedUnit = null;
        selectedUnitData = null;
    }

    public void Update()
    {
        if (selectedUnitData == null) return;

        HandleInput();
        HandleZoom();

        if (phase == AimPhase.Browsing)
        {
            UpdateAimRay();
        }

        Snapshot = BuildSnapshot(selectedUnitData, selectedUnitData.weaponInfo);
    }

    // ---------- Input ----------

    private static bool Pressed(InputActionReference reference)
    {
        return reference != null && reference.action != null && reference.action.WasPerformedThisFrame();
    }

    private void HandleInput()
    {
        if (phase == AimPhase.Firing) return;

        if (Pressed(lockAction)) Lock();
        if (Pressed(unlockAction)) Unlock();
        if (Pressed(fireAction)) Fire();

        if (Pressed(cancelAction))
        {
            if (phase == AimPhase.Locked) Unlock();
            else GameManager.UIManager.ExitShootingUI();
        }
    }

    private void HandleZoom()
    {
        float targetFov = (aimAction != null && aimAction.action != null && aimAction.action.IsPressed()) ? aimedFov : normalFov;
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFov, Time.deltaTime * zoomSpeed);
    }

    // ---------- Aiming ----------

    private void UpdateAimRay()
    {
        hasAimPoint = TryGetAimHit(out aimPoint, out aimDistance);
    }

    /// <summary>Camera ray from the crosshair. Ignores the shooter's own colliders and triggers.</summary>
    private bool TryGetAimHit(out Vector3 point, out float distance)
    {
        point = default;
        distance = 0f;

        Transform cam = mainCamera.transform;
        Ray ray = new Ray(cam.position, cam.forward);

        int count = Physics.RaycastNonAlloc(ray, hitBuffer, maxAimDistance, aimMask.value & ~projectileMask, QueryTriggerInteraction.Ignore);

        float best = float.MaxValue;
        bool found = false;

        for (int i = 0; i < count; i++)
        {
            RaycastHit hit = hitBuffer[i];

            if (hit.distance >= best) continue;
            if (hit.collider.GetComponentInParent<Pawn>() == selectedUnitData) continue;

            best = hit.distance;
            point = hit.point;
            distance = hit.distance;
            found = true;
        }

        return found;
    }

    private AimSnapshot BuildSnapshot(Pawn shooter, WeaponInfo weapon)
    {
        bullets = Mathf.Clamp(bullets, weapon.minBullets, weapon.maxBullets);

        bool frozen = phase != AimPhase.Browsing;
        float distance = frozen ? lockedDistance : aimDistance;

        return new AimSnapshot
        {
            phase = phase,
            hasTarget = frozen || hasAimPoint,
            distance = distance,
            rangeMultiplier = weapon.RangeMultiplier(distance),
            skill = shooter.aimSkill,

            bullets = bullets,
            minBullets = weapon.minBullets,
            maxBullets = weapon.maxBullets,

            radii = AimMath.GetRadii(weapon, shooter.aimSkill, distance, bullets),
            ringCounts = AimMath.RingCounts(weapon, bullets),

            actionCost = weapon.actionPointCost,
            canLock = phase == AimPhase.Browsing && hasAimPoint,
            canFire = phase == AimPhase.Locked && shooter.CanSpendActionPoints(weapon.actionPointCost)
        };
    }

    // ---------- Public controls (called by input actions or UI buttons) ----------

    public void SetBullets(int value)
    {
        if (phase == AimPhase.Firing || selectedUnitData == null) return;

        WeaponInfo weapon = selectedUnitData.weaponInfo;
        bullets = Mathf.Clamp(value, weapon.minBullets, weapon.maxBullets);
    }

    public void AdjustBullets(int delta)
    {
        SetBullets(bullets + delta);
    }

    /// <summary>Freezes the view and the aim point. Does nothing if nothing is under the crosshair.</summary>
    public void Lock()
    {
        if (phase != AimPhase.Browsing || !hasAimPoint) return;

        lockedPoint = aimPoint;
        lockedDistance = aimDistance;

        SetPhase(AimPhase.Locked);
        cameraController.SetLookLocked(true);
    }

    public void Unlock()
    {
        if (phase != AimPhase.Locked) return;

        cameraController.SetLookLocked(false);
        SetPhase(AimPhase.Browsing);
    }

    /// <summary>Spends the weapon's action cost once and fires the whole volley at the locked point.</summary>
    public void Fire()
    {
        if (phase != AimPhase.Locked || selectedUnitData == null) return;

        Pawn shooter = selectedUnitData;
        WeaponInfo weapon = shooter.weaponInfo;

        if (!shooter.TrySpendActionPoints(weapon.actionPointCost)) return;

        StartCoroutine(FireVolley(shooter, weapon, lockedPoint, lockedDistance, bullets));
    }

    // ---------- Volley ----------

    private IEnumerator FireVolley(Pawn shooter, WeaponInfo weapon, Vector3 target, float distance, int count)
    {
        SetPhase(AimPhase.Firing);

        StatesEnum previousState = shooter.state;
        shooter.state = StatesEnum.Busy;

        // Circle sizes are fixed at the moment of the shot, from the locked distance
        AimRadii radii = AimMath.GetRadii(weapon, shooter.aimSkill, distance, count);
        RangedWeapon gun = shooter.Weapon;
        WaitForSeconds wait = weapon.shotInterval > 0f ? new WaitForSeconds(weapon.shotInterval) : null;

        for (int i = 0; i < count; i++)
        {
            if (gun == null) break;

            int ring = AimMath.RingOf(weapon, i);
            float inner = ring == 0 ? 0f : radii[ring - 1];
            float outer = radii[ring];

            // Re-aimed from the barrel every shot, so animation sway of the gun doesn't shift the circles
            Vector3 baseDirection = (target - gun.barrelTransform.position).normalized;
            gun.FireShot(AimMath.SampleDirection(baseDirection, inner, outer));

            if (wait != null && i < count - 1) yield return wait;
        }

        yield return new WaitForSeconds(postVolleyDelay);

        if (shooter != null) shooter.state = previousState;

        cameraController.SetLookLocked(false);
        SetPhase(AimPhase.Browsing);
    }

    private void SetPhase(AimPhase newPhase)
    {
        if (phase == newPhase) return;

        phase = newPhase;
        onPhaseChanged?.Invoke(phase);
    }

    // ---------- Shooting mode on/off ----------

    private void ActivateShootingMode()
    {
        enabled = true;
        hasAimPoint = false;

        if (phase != AimPhase.Firing) SetPhase(AimPhase.Browsing);

        if (selectedUnitData != null)
        {
            bullets = selectedUnitData.weaponInfo.minBullets;
        }
    }

    private void DeactivateShootingMode()
    {
        if (phase == AimPhase.Locked)
        {
            cameraController.SetLookLocked(false);
            SetPhase(AimPhase.Browsing);
        }

        enabled = false;
    }
}
