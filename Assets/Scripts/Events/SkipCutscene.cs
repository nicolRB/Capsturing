using UnityEngine;

public class SkipCutscene : MonoBehaviour
{
    public bool Skipped { get; private set; }

    public void Skip()
    {
        Skipped = true;

        if(PlayerController.Instance != null && PlayerController.Instance.HUD != null)
            PlayerController.Instance.HUD.InstantHideHud(false);
    }
}
