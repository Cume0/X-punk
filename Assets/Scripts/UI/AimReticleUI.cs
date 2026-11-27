using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the accuracy circles around the crosshair and the volley controls.
/// Put it on the "ShootingUI" object. It only reads ShootingController.Snapshot,
/// so styling it (Signalis look) never touches the shooting logic.
/// </summary>
public class AimReticleUI : MonoBehaviour
{
    [Header("Circles (the three rings must sit at the screen center, pivot 0.5/0.5)")]
    [SerializeField] Canvas canvas;
    [SerializeField] ReticleRing coreRing;   // green
    [SerializeField] ReticleRing midRing;    // orange
    [SerializeField] ReticleRing outerRing;  // red

    [Header("Controls")]
    [SerializeField] Slider bulletsSlider;
    [SerializeField] Button unlockButton;
    [SerializeField] Button fireButton;

    [Header("Readouts (all optional)")]
    [SerializeField] TMP_Text bulletsLabel;
    [SerializeField] TMP_Text zonesLabel;
    [SerializeField] TMP_Text rangeLabel;
    [SerializeField] TMP_Text phaseLabel;

    ShootingController shooting;
    Camera cam;

    private void OnEnable()
    {
        if (bulletsSlider != null)
        {
            bulletsSlider.wholeNumbers = true;
            bulletsSlider.onValueChanged.AddListener(OnSliderChanged);
        }

        if (unlockButton != null) unlockButton.onClick.AddListener(OnUnlockClicked);
        if (fireButton != null) fireButton.onClick.AddListener(OnFireClicked);
    }

    private void OnDisable()
    {
        if (bulletsSlider != null) bulletsSlider.onValueChanged.RemoveListener(OnSliderChanged);
        if (unlockButton != null) unlockButton.onClick.RemoveListener(OnUnlockClicked);
        if (fireButton != null) fireButton.onClick.RemoveListener(OnFireClicked);
    }

    private void OnSliderChanged(float value)
    {
        if (shooting != null) shooting.SetBullets(Mathf.RoundToInt(value));
    }

    private void OnUnlockClicked()
    {
        if (shooting != null) shooting.Unlock();
    }

    private void OnFireClicked()
    {
        if (shooting != null) shooting.Fire();
    }

    private void Update()
    {
        if (shooting == null) shooting = GameManager.shootingController;
        if (cam == null) cam = Camera.main;
        if (shooting == null || cam == null) return;

        AimSnapshot s = shooting.Snapshot;

        UpdateRings(s);
        UpdateControls(s);
        UpdateLabels(s);
    }

    private void UpdateRings(AimSnapshot s)
    {
        // Mid / outer rings only exist if the volley actually reaches them
        SetRing(coreRing, s.hasTarget, s.radii.core);
        SetRing(midRing, s.hasTarget && s.ringCounts.y > 0, s.radii.mid);
        SetRing(outerRing, s.hasTarget && s.ringCounts.z > 0, s.radii.outer);
    }

    private void SetRing(ReticleRing ring, bool visible, float angleDeg)
    {
        if (ring == null) return;

        ring.enabled = visible;
        if (!visible) return;

        float canvasScale = canvas != null ? canvas.scaleFactor : 1f;
        ring.SetRadius(AimMath.AngleToPixels(angleDeg, cam) / canvasScale);
    }

    private void UpdateControls(AimSnapshot s)
    {
        if (bulletsSlider != null)
        {
            bulletsSlider.minValue = s.minBullets;
            bulletsSlider.maxValue = s.maxBullets;
            bulletsSlider.SetValueWithoutNotify(s.bullets);
            bulletsSlider.interactable = s.phase != AimPhase.Firing;
        }

        if (unlockButton != null) unlockButton.interactable = s.phase == AimPhase.Locked;
        if (fireButton != null) fireButton.interactable = s.canFire;
    }

    private void UpdateLabels(AimSnapshot s)
    {
        if (bulletsLabel != null) bulletsLabel.text = s.bullets.ToString();

        if (zonesLabel != null)
        {
            zonesLabel.text = $"CORE {s.ringCounts.x}   MID {s.ringCounts.y}   OUTER {s.ringCounts.z}";
        }

        if (rangeLabel != null)
        {
            rangeLabel.text = s.hasTarget ? $"{s.distance:0} M   x{s.rangeMultiplier:0.00}" : "NO TARGET";
        }

        if (phaseLabel != null)
        {
            phaseLabel.text = $"{s.phase.ToString().ToUpper()}   AP {s.actionCost}";
        }
    }
}
