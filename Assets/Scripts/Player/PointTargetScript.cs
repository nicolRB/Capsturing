using UnityEngine;
using UnityEngine.InputSystem;

public class PointTargetScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private SpellcastingCoordinator spellcastingCoordinator;
    [SerializeField] private PlayerInteraction playerInteraction;

    [Header("Point Indicator")]
    [SerializeField] private GameObject groundIndicator;
    private Vector3 indicatedPosition;
    private Renderer[] indicatorRenderers;

    public GameObject GroundIndicator => groundIndicator;
    public Vector3 IndicatedPosition => indicatedPosition;

    [Header("Emission")]
    [ColorUsage(true, true)]
    [SerializeField] private Color rayEmissionColor = new Color(0.075f, 0.47f, 0.75f);
    [SerializeField] private float sphereRadius = 0.5f;

    [Range(0f, 20f)]
    [SerializeField] private float rayEmissionIntensity = 3f;
    [SerializeField] private float sphereEmissionIntensity = 3f;

    [Header("Pointer Settings")]
    private Ray ray;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField] private LayerMask hitLayers;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField] private float fadeStartValue = 1f;
    [SerializeField] private bool followPoint = false;
    private float timer = 0f;
    private bool selected = false;
    private bool selecting = false;
    private bool castClickConsumed;
    private MaterialPropertyBlock emissionPropertyBlock;
    private static readonly int EmissionColorProperty = Shader.PropertyToID("_EmissionColor");

    private CastState stateOnMousePressed;

    public bool FollowPoint => followPoint;

    [Header("Creature Targeting")]
    [SerializeField] private GameObject creatureTarget;
    private LayerMask creatureLayer;
    private Highlight highlightTarget;
    private Runic hoveredRunic;

    public GameObject CreatureTarget => creatureTarget;

    void Start()
    {
        if (playerCamera == null) playerCamera = FindFirstObjectByType<Camera>();
        if (spellcastingCoordinator == null) spellcastingCoordinator 
            = FindFirstObjectByType<SpellcastingCoordinator>();
        if (playerInteraction == null)
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();

        bool missingRequiredReference = false;
        if (PlayerController.Instance == null)
        {
            Debug.LogWarning("PointTargetScript is missing the PlayerController reference.", this);
            missingRequiredReference = true;
        }

        if (playerCamera == null)
        {
            Debug.LogWarning("PointTargetScript is missing the playerCamera reference.", this);
            missingRequiredReference = true;
        }

        if (spellcastingCoordinator == null)
        {
            Debug.LogWarning("PointTargetScript is missing the spellcastingCoordinator reference.", this);
            missingRequiredReference = true;
        }

        if (groundIndicator == null)
        {
            Debug.LogWarning("PointTargetScript is missing the groundIndicator reference.", this);
            missingRequiredReference = true;
        }

        if (GameFlowManager.Instance == null)
        {
            Debug.LogWarning("Point Target Script: Game Flow Manager missing.", this);
            missingRequiredReference = true;
        }

        if (missingRequiredReference)
        {
            enabled = false;
            return;
        }

        groundIndicator.SetActive(true);
        indicatorRenderers = groundIndicator.GetComponentsInChildren<Renderer>();
        groundIndicator.SetActive(false);
        emissionPropertyBlock = new MaterialPropertyBlock();
        int runicLayer = LayerMask.NameToLayer("Runic");
        int aimHighlightLayer = LayerMask.NameToLayer("AimHighlight");

        if (runicLayer == -1 || aimHighlightLayer == -1)
        {
            Debug.LogError(
                "PointTargetScript requires the 'Runic' and 'AimHighlight' layers to exist.",
                this
            );
            enabled = false;
            return;
        }

        creatureLayer = (1 << runicLayer) | (1 << aimHighlightLayer);
    }

    void Update()
    {
        if (GameFlowManager.Instance == null)
            return;

        if (Mouse.current == null || Keyboard.current == null || GameFlowManager.Instance.IsGamePaused)
            return;

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            castClickConsumed = false;
            stateOnMousePressed = PlayerController.Instance.CastingState;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && !castClickConsumed)
            stateOnMousePressed = PlayerController.Instance.CastingState;

        selecting = Mouse.current.leftButton.isPressed
            && PlayerController.Instance.MenuManager.CurrentMenu == null 
            && stateOnMousePressed == CastState.Idle;

        Point();

        if (selected)
        {
            timer += Time.deltaTime;
            float t = fadeDuration > 0f ? timer / fadeDuration : 1f;
            float alpha = Mathf.Pow(1f - t, 2f);
            SetIndicatorIntensity(alpha);

            if (timer >= fadeDuration)
            {
                selected = false;
                timer = 0f;
                groundIndicator.SetActive(false);
                SetIndicatorIntensity(fadeStartValue);
            }
        }
        else if (selecting)
        {
            timer = 0;
            SetIndicatorIntensity(fadeStartValue);
        }

        if (Keyboard.current.fKey.wasPressedThisFrame && PlayerController.Instance.CastingState 
            != CastState.Casting)
        {
            groundIndicator.tag = "Untagged";
            followPoint = false;

            bool interactableActive = playerInteraction != null 
                && playerInteraction.InteractableTarget != null;

            if (!(interactableActive = playerInteraction != null 
                && playerInteraction.InteractableTarget != null))
                PlayerController.Instance.SetCommandedTarget(null);
        }
    }
    void Point()
    {
        if (PlayerController.Instance == null)
            return;

        if (PlayerController.Instance.CastingState == CastState.Casting ||
            PlayerController.Instance.CastingState == CastState.Channeling)
        {
            ClearPoint();
            return;
        }

        ray = new Ray(playerCamera.transform.position, Quaternion.Euler(playerCamera.transform.eulerAngles.x, 
        playerCamera.transform.eulerAngles.y, 0) * Vector3.forward);

        if (Mouse.current.leftButton.wasPressedThisFrame && stateOnMousePressed == CastState.Idle)
        {
            selected = false;
            timer = 0f;
        }

        bool isAimingSpell = PlayerController.Instance.CastingState == CastState.Aiming;
        bool isPointTargetedSpell = isAimingSpell
            && spellcastingCoordinator.CurrentSpellType == SpellBase.SpellType.PointTargeted;
        bool isCreatureTargetedSpell = isAimingSpell
            && spellcastingCoordinator.CurrentSpellType == SpellBase.SpellType.Targeted;

        // Point-targeted spells select terrain, while targeted spells select creatures.
        bool canTargetCreature = !isPointTargetedSpell && (selecting || isCreatureTargetedSpell);
        bool creaturePointed = canTargetCreature ? PointCreature() : ClearCreatureTarget();

        bool terrainHit = Physics.Raycast(ray, out RaycastHit hit, maxDistance,
            hitLayers, QueryTriggerInteraction.Ignore);

        // Keeps visible while the button is pressed, when in fade-out after releasing or when a point-targeted spells is being aimed
        bool canShowGroundIndicator = PlayerController.Instance.CastingState != CastState.Channeling &&
            PlayerController.Instance.CastingState != CastState.Casting &&
            (selecting || selected || isPointTargetedSpell);

        // If the mouse button is released on this frame, activate selected immediately
        if (terrainHit && groundIndicator.activeSelf && Mouse.current.leftButton.wasReleasedThisFrame 
            && PlayerController.Instance.MenuManager.CurrentMenu == null && stateOnMousePressed == CastState.Idle
            && PlayerController.Instance.PointCommand != RunicPointCommand.Ignore)
        {
            followPoint = true;
            indicatedPosition = groundIndicator.transform.position;
            selected = true; // Ativa o fade imediatamente aqui
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && PlayerController.Instance.CastingState == CastState.Idle)
        {
            if (hoveredRunic != null)
            {
                PlayerController.Instance.SetCommandedTarget(hoveredRunic);
            }
        }

        if (canShowGroundIndicator && terrainHit && !creaturePointed)
        {
            groundIndicator.SetActive(true);
            
            // Se não estiver selecionado (ou seja, arrastando o mouse), atualiza a posição livremente
            if (!selected || isPointTargetedSpell)
            {
                groundIndicator.transform.position = hit.point + Vector3.up * 0.01f;
                groundIndicator.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                indicatedPosition = groundIndicator.transform.position;
            }

            if (selecting || isPointTargetedSpell)
            {
                timer = 0f;
                SetIndicatorIntensity(fadeStartValue);
            }
        }
        else if (!canShowGroundIndicator || creaturePointed || !terrainHit)
        {
            if (!selected) // Só desativa imediatamente se não estiver no processo de fade
            {
                groundIndicator.SetActive(false);
            }
        }

        if (highlightTarget != null)
        {
            highlightTarget.Toggle(creaturePointed && (selecting || isCreatureTargetedSpell));
        }
    }

    public void ToggleFollowPoint(bool state)
    {
        followPoint = state;
    }

    void SetIndicatorIntensity(float alpha)
    {
        if (indicatorRenderers == null)
            return;

        if (emissionPropertyBlock == null)
            emissionPropertyBlock = new MaterialPropertyBlock();

        Color emission = rayEmissionColor * (rayEmissionIntensity * alpha);

        foreach (Renderer renderer in indicatorRenderers)
        {
            if (renderer == null)
                continue;

            renderer.GetPropertyBlock(emissionPropertyBlock);
            emissionPropertyBlock.SetColor(EmissionColorProperty, emission);
            renderer.SetPropertyBlock(emissionPropertyBlock);
        }
    }

    public void ClearPoint()
    {
        groundIndicator.SetActive(false);
        indicatedPosition = Vector3.zero;
        selected = false;
        selecting = false;
        followPoint = false;
        timer = 0f;
        SetIndicatorIntensity(fadeStartValue);
    }


    bool PointCreature()
    {
        if (Physics.SphereCast(ray, sphereRadius, out RaycastHit hit, maxDistance, creatureLayer))
        {
            Runic targetRunic = hit.collider.gameObject.GetComponentInParent<Runic>();
            Highlight newHighlight = hit.collider.gameObject.GetComponentInParent<Highlight>();

            if (newHighlight != null && targetRunic != null && targetRunic.TameState == RunicState.Wild)
            {
                if (highlightTarget != null && highlightTarget != newHighlight)
                {
                    highlightTarget.Toggle(false);
                }

                creatureTarget = hit.collider.gameObject;
                highlightTarget = newHighlight;
                hoveredRunic = targetRunic;
                return true;
            }
        }

        creatureTarget = null;
        hoveredRunic = null;
        return false;
    }

    bool ClearCreatureTarget()
    {
        if (highlightTarget != null)
            highlightTarget.Toggle(false);

        highlightTarget = null;
        creatureTarget = null;
        return false;
    }

    void OnDrawGizmos()
    {
        if (playerCamera == null || PlayerController.Instance == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(ray.origin + ray.direction * maxDistance, sphereRadius);
        Gizmos.DrawWireSphere(ray.origin, sphereRadius);
    }

    public void ConsumeCurrentMousePress()
    {
        castClickConsumed = true;
        stateOnMousePressed = CastState.Casting;
    }
}