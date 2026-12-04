using System.Collections;
using UnityEngine;

public class PlayerHud : MonoBehaviour
{
    [SerializeField] private RectTransform HudTop;
    [SerializeField] private RectTransform HudBottom;
    [SerializeField] private RectTransform HudLeft;
    [SerializeField] private RectTransform HudRight;
    [SerializeField] private float HudHideAnimationDuration;
    [SerializeField] private float HudHideAnimationDistance;
    [SerializeField] private GameObject runicCommandsUI;

    private Vector2 HudTopOriginalPos;
    private Vector2 HudBottomOriginalPos;
    private Vector2 HudLeftOriginalPos;
    private Vector2 HudRightOriginalPos;

    public GameObject RunicCommandsUI => runicCommandsUI;

    private Vector2 HudTopHidePos => new Vector2
    (
        HudTopOriginalPos.x, 
        HudTopOriginalPos.y + HudHideAnimationDistance
    );
    private Vector2 HudBottomHidePos => new Vector2
    (
        HudBottomOriginalPos.x, 
        HudBottomOriginalPos.y - HudHideAnimationDistance
    );
    private Vector2 HudLeftHidePos => new Vector2
    (
        HudLeftOriginalPos.x - HudHideAnimationDistance, 
        HudLeftOriginalPos.y
    );
    private Vector2 HudRightHidePos => new Vector2
    (
        HudRightOriginalPos.x + HudHideAnimationDistance, 
        HudRightOriginalPos.y
    );

    private bool hidden;

    void Start()
    {
        if (HudTop != null)
            HudTopOriginalPos = HudTop.anchoredPosition;

        if (HudBottom != null)
            HudBottomOriginalPos = HudBottom.anchoredPosition;

        if (HudLeft != null)
            HudLeftOriginalPos = HudLeft.anchoredPosition;

        if (HudRight != null)
            HudRightOriginalPos = HudRight.anchoredPosition;
    }

    public IEnumerator SmoothHideHud(bool hide)
    {
        if (hidden == hide)
        {
            yield break;
        }

        if (HudHideAnimationDuration <= 0f)
        {
            InstantHideHud(hide);
            yield break;
        }

        Vector2 topStart = HudTop != null ? HudTop.anchoredPosition : default;
        Vector2 bottomStart = HudBottom != null ? HudBottom.anchoredPosition : default;
        Vector2 leftStart = HudLeft != null ? HudLeft.anchoredPosition : default;
        Vector2 rightStart = HudRight != null ? HudRight.anchoredPosition : default;

        Vector2 topTarget = hide ? HudTopHidePos : HudTopOriginalPos;
        Vector2 bottomTarget = hide ? HudBottomHidePos : HudBottomOriginalPos;
        Vector2 leftTarget = hide ? HudLeftHidePos : HudLeftOriginalPos;
        Vector2 rightTarget = hide ? HudRightHidePos : HudRightOriginalPos;

        float elapsed = 0f;

        while (elapsed < HudHideAnimationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / HudHideAnimationDuration);

            if (HudTop != null)
                HudTop.anchoredPosition = Vector2.Lerp(topStart, topTarget, t);
            if (HudBottom != null)
                HudBottom.anchoredPosition = Vector2.Lerp(bottomStart, bottomTarget, t);
            if (HudLeft != null)
                HudLeft.anchoredPosition = Vector2.Lerp(leftStart, leftTarget, t);
            if (HudRight != null)
                HudRight.anchoredPosition = Vector2.Lerp(rightStart, rightTarget, t);

            yield return null;
        }

        hidden = hide;
    }

    public void InstantHideHud(bool hide)
    {
        if (hidden == hide)
        {
            return;
        }

        if (HudTop != null)
            HudTop.anchoredPosition = hide ? HudTopHidePos : HudTopOriginalPos;
        if (HudBottom != null)
            HudBottom.anchoredPosition = hide ? HudBottomHidePos : HudBottomOriginalPos;
        if (HudLeft != null)
            HudLeft.anchoredPosition = hide ? HudLeftHidePos : HudLeftOriginalPos;
        if (HudRight != null)
            HudRight.anchoredPosition = hide ? HudRightHidePos : HudRightOriginalPos;

        hidden = hide;
    }
}
