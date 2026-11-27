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

    public void Initialize()
    {}

    void LateUpdate()
    {
        HandleMouseLook();
        UpdateAimTarget();
    }

    private void HandleMouseLook()
    {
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

        LookAction.action?.Disable();
        Cursor.lockState = CursorLockMode.None;
        if (playerBody != null && playerBody.TryGetComponent(out NavMeshAgent agent))
        {
            agent.updateRotation = true;
        }
    }
}
