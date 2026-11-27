using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class FirstPersonCameraController : MonoBehaviour
{
    [SerializeField] InputActionReference LookAction;
    [SerializeField] InputActionReference ShootAction;
    [SerializeField] InputActionReference AimAction;
    
    [SerializeField] private float mouseSensitivity;
    [SerializeField] private float maxPitch = 90f;

    private Transform aimTarget;

    public Transform playerBody;
    float xRotation = 0f;

    public bool IsLookLocked { get; private set; }

    public void Initialize()
    {}

    /// <summary>
    /// Freezes / unfreezes the view. While frozen the cursor is released so UI (the Fire button) can be clicked.
    /// </summary>
    public void SetLookLocked(bool locked)
    {
        IsLookLocked = locked;

        if (!isActiveAndEnabled) return; // not in first person: leave the cursor alone

        Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        HandleMouseLook();
        UpdateAimTarget();
    }

    private void HandleMouseLook()
    {
        if (IsLookLocked) return;

        Vector2 lookVector = LookAction.action.ReadValue<Vector2>();

        float mouseX = lookVector.x * mouseSensitivity;
        float mouseY = lookVector.y * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxPitch, maxPitch);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    private void UpdateAimTarget()
    {
        if (aimTarget == null) return;
        
        aimTarget.position = transform.position + transform.forward;
    }

    private void OnEnable()
    {
        aimTarget = transform.parent.GetComponentInChildren<AimTarget>().transform;

        IsLookLocked = false;

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity; 

        LookAction.action?.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        if (playerBody != null && playerBody.TryGetComponent(out NavMeshAgent agent))
        {
            agent.updateRotation = false;
        }
    }

    private void OnDisable()
    {
        aimTarget = null;
        IsLookLocked = false;

        LookAction.action?.Disable();
        Cursor.lockState = CursorLockMode.None;
        if (playerBody != null && playerBody.TryGetComponent(out NavMeshAgent agent))
        {
            agent.updateRotation = true;
        }
    }
}
