using UnityEngine;
using TMPro;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private TextMeshPro textMesh;
    private float disappearTimer;
    private Color textColor;

    public void Setup(string text, Color color, float scale)
    {
        textMesh.SetText(text);
        textMesh.color = color;
        textMesh.transform.localScale = new Vector3(scale, scale, scale);
        textColor = textMesh.color;
        disappearTimer = 1f;
    }

    void Update()
    {
        // Moves the damage up and right softly
        transform.position += new Vector3(0, 1f * Time.deltaTime, 0);

        disappearTimer -= Time.deltaTime;
        if (disappearTimer < 0)
        {
            // Fade out
            float alphaSpeed = 3f;
            textColor.a -= alphaSpeed * Time.deltaTime;
            textMesh.color = textColor;

            if (textColor.a < 0)
            {
                Destroy(gameObject);
            }
        }
    }
}