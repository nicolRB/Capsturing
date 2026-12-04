using UnityEngine;

public class FloatingObjectMovement : MonoBehaviour
{
    const float toDegrees = Mathf.PI/180;

    [SerializeField] private float minHeight = 1.5f;
    [SerializeField] private float maxHeight = 2f;
    [SerializeField] private float heightOscilationSpeed = 1;
    [SerializeField] private float rotateSpeed = 5;

    private Vector3 originalPosition;
    private float rotationAngle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        rotationAngle = rotateSpeed * Time.time;
        Quaternion rotation = Quaternion.Euler(0f, rotationAngle, 0f);
        transform.localRotation = rotation;

        float t = (Mathf.Sin(Time.time * heightOscilationSpeed) + 1f) * 0.5f;
        float verticalPos = originalPosition.y + Mathf.Lerp(minHeight, maxHeight, t);

        Vector3 position = new Vector3
            (
                transform.localPosition.x,
                verticalPos, 
                transform.localPosition.z
            );

        transform.localPosition = position;
    }
}
