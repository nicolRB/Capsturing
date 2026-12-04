using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Interaction Detection")]
    [Tooltip("Maximum distance at which an interactable can be detected.")]
    [SerializeField] private float maxDistance = 7.5f;
    [Tooltip("Radius of the detection sphere cast.")]
    [SerializeField] private float sphereRadius = 1f;
    [Tooltip("Layers containing interactable objects. Configured Highlight layers are included automatically.")]
    [SerializeField] private LayerMask interactableLayer;

    [Header("Interaction Input")]
    [SerializeField] private Key interactKey = Key.F;

    private Ray ray;
    private GameObject interactableTarget;
    private Interactable interactableComponent;
    private Highlight highlightTarget;

    public GameObject InteractableTarget => interactableTarget;
    public Interactable CurrentInteractable => interactableComponent;

    void Start()
    {
        if (playerCamera == null) playerCamera = FindFirstObjectByType<Camera>();
    }

    void Update()
    {
        Point();

        if (Keyboard.current[interactKey].wasPressedThisFrame
            && PlayerController.Instance.CastingState == CastState.Idle
            && interactableComponent != null)
        {
            interactableComponent.Interact();
        }
    }

    void Point()
    {
        if (PlayerController.Instance == null || playerCamera == null || GameFlowManager.Instance == null
            || GameFlowManager.Instance.IsGamePaused || GameFlowManager.Instance.CurrentState == GameStateType.GameOver)
        {
            ClearTarget();
            return;
        }

        ray = new Ray(playerCamera.transform.position, Quaternion.Euler(playerCamera.transform.eulerAngles.x,
            playerCamera.transform.eulerAngles.y, 0) * Vector3.forward);

        bool canTargetInteractable = PlayerController.Instance.CastingState == CastState.Idle;
        int targetLayers = interactableLayer.value | Highlight.ActiveHighlightLayerMask;

        if (canTargetInteractable
            && Physics.SphereCast(ray, sphereRadius, out RaycastHit hit, maxDistance, targetLayers))
        {
            Highlight newHighlight = hit.collider.gameObject.GetComponentInParent<Highlight>();
            Interactable newInteractable = hit.collider.gameObject.GetComponentInParent<Interactable>();

            if (newHighlight != null && newInteractable != null)
            {
                if (highlightTarget != null && highlightTarget != newHighlight)
                    highlightTarget.Toggle(false);

                interactableTarget = hit.collider.gameObject;
                highlightTarget = newHighlight;
                interactableComponent = newInteractable;
                highlightTarget.Toggle(true);
                return;
            }
        }

        ClearTarget();
    }

    void ClearTarget()
    {
        if (highlightTarget != null)
        {
            highlightTarget.Toggle(false);
            highlightTarget = null;
        }
        interactableTarget = null;
        interactableComponent = null;
    }

    void OnDrawGizmos()
    {
        if (playerCamera == null || PlayerController.Instance == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(ray.origin + ray.direction * maxDistance, sphereRadius);
        Gizmos.DrawWireSphere(ray.origin, sphereRadius);
    }
}
