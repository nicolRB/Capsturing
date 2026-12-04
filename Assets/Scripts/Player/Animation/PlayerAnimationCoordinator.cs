using UnityEngine;

public class PlayerAnimationCoordinator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    private Vector3 lastPosition;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            FootstepController footsteps = GetComponent<FootstepController>();
            if (footsteps == null)
                footsteps = GetComponentInParent<FootstepController>();
            if (footsteps == null)
                footsteps = GetComponentInChildren<FootstepController>();

            if (footsteps != null)
            {
                FootstepAnimationEventRelay relay = animator.GetComponent<FootstepAnimationEventRelay>();
                if (relay == null)
                    relay = animator.gameObject.AddComponent<FootstepAnimationEventRelay>();

                relay.Initialize(footsteps);
            }
        }

        lastPosition = transform.position;
    }

    private void Update()
    {
        if (animator == null || PlayerController.Instance == null) return;

        animator.SetBool("IsGrounded", PlayerController.Instance.IsGrounded());

        // Doesn't alter the value on game paused
        if (Time.deltaTime <= 0f) return;

        Vector3 movement = transform.position - lastPosition;
        Vector3 localVelocity = transform.InverseTransformDirection(movement / Time.deltaTime);
        lastPosition = transform.position;

        animator.SetFloat("VelocityX", localVelocity.x, 0.15f, Time.deltaTime);
        animator.SetFloat("VelocityY", localVelocity.z, 0.25f, Time.deltaTime);
    }

    public void JumpAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Jump");
    }

    public void ResetToIdle()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogWarning("PlayerAnimationCoordinator is missing an Animator reference.", this);
            return;
        }

        animator.Rebind();

        // Rebind resets the parameters; reapplies the correct values ​​BEFORE Update(0)
        animator.SetBool("IsGrounded", true);
        animator.SetFloat("VelocityX", 0f);
        animator.SetFloat("VelocityY", 0f);

        animator.Update(0f);

        // Prevent the position jump from turning into speed in the next frame.
        lastPosition = transform.position;
    }
}
