using UnityEngine;
using UnityEngine.AI;

public class AnimatorController : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent navMeshAgent;

    public void Initialize(NavMeshAgent agent)
    {
        animator = GetComponent<Animator>();
        navMeshAgent = agent;
    }

    private void FixedUpdate()
    {
        SetXZ();
    }
    public void SetXZ()
    {
        Vector3 globalVelocity = navMeshAgent.velocity;
        Vector3 localVelocity = transform.InverseTransformDirection(globalVelocity);
        float currentSpeed = navMeshAgent.speed;
        
        if (currentSpeed > 0)
        {
            float localX = localVelocity.x / currentSpeed;
            float localZ = localVelocity.z / currentSpeed;

            animator.SetFloat("x", localX);
            animator.SetFloat("z", localZ);
        }
        else
        {
            animator.SetFloat("x", 0);
            animator.SetFloat("z", 0);
        }

        float speedRatio = (currentSpeed > 0) ? (globalVelocity.magnitude / currentSpeed) : 0f;
        animator.SetFloat("Speed", speedRatio);
    }

    public void AnimationTriggerDelegate(string Trigger)
    {
        animator.SetTrigger(Trigger);
    }
}
