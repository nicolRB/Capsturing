using UnityEngine;

public class FootstepAnimationEventRelay : MonoBehaviour
{
    private FootstepController footstepController;

    public void Initialize(FootstepController controller)
    {
        footstepController = controller;
    }

    public void PlayFootstep()
    {
        if (footstepController != null)
            footstepController.PlayFootstepFromAnimation();
    }
}
