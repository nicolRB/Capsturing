using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationPanel : MonoBehaviour
{
    [Header("Time Settings")]
    [SerializeField] private float fadeTime = 1;
    [SerializeField] private float duration = 4;

    [Header("References")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private Image bodyImage;
    [SerializeField] private CanvasGroup canvasGroup;

    [SerializeField] private float timer;

    public void SetUp(string title, string body, Sprite sprite)
    {
        if (title != null)
            titleText.text = title;

        if (body != null)
            bodyText.text = body;

        if (sprite != null)
            bodyImage.sprite = sprite;

        canvasGroup.alpha = 0;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (canvasGroup.alpha < 1 && timer < duration)
        {
            canvasGroup.alpha += Time.deltaTime / fadeTime;
            if (canvasGroup.alpha > 1)
                canvasGroup.alpha = 1;
        }
        else if (canvasGroup.alpha > 0 && timer > duration && timer < duration + fadeTime)
        {
            canvasGroup.alpha -= Time.deltaTime / fadeTime;
            if (canvasGroup.alpha < 0)
                canvasGroup.alpha = 0;
        }

        if (timer >= duration + fadeTime)
            Destroy(gameObject);
    }
}
