using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (cam == null)
            cam = Camera.main.transform;

        if (cam == null)
        {
            Debug.LogWarning("Billboard: Could not find camera.");
            return;
        }
        // Copiar a rotação da câmera (em vez de LookAt) evita distorção
        // de perspectiva e mantém a barra sempre paralela à tela.
        transform.rotation = cam.rotation;
    }
}