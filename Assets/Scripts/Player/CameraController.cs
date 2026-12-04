using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(100)]
public class CameraController : MonoBehaviour
{
    public bool lockCursor;
    public float yRotation;
    public float FOV = 60f;
    public float FOVSetting = 60f;

    [SerializeField] private CinemachineCamera playerCM;
    [SerializeField] private Transform trackingTarget;
    [SerializeField] private CinemachineThirdPersonFollow thirdPersonFollow;
    [SerializeField] private float shoulderSwapSpeed = 4f;

    private float xRotation;
    private float targetCameraSide = 1f;
    private bool initialized;
    private AudioListener listener;

    public bool IsRightShoulder => thirdPersonFollow != null && thirdPersonFollow.CameraSide >= 0.5f;

    void Awake()
    {
        listener = GetComponentInChildren<AudioListener>(true);
    }

    private void Start()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null)
        {
            Debug.LogWarning("CameraController is missing the PlayerController reference.", this);
            enabled = false;
            return;
        }

        if (trackingTarget == null)
            trackingTarget = transform.parent;

        if (playerCM == null)
        {
            Debug.LogWarning("CameraController is missing the CinemachineCamera reference (Player CM).", this);
            enabled = false;
            return;
        }

        if (trackingTarget == null)
        {
            Debug.LogWarning("CameraController is missing the tracking target reference.", this);
            enabled = false;
            return;
        }

        if (thirdPersonFollow == null)
            thirdPersonFollow = playerCM.GetComponent<CinemachineThirdPersonFollow>();

        if (thirdPersonFollow == null)
        {
            Debug.LogWarning(
                "CameraController is missing the Cinemachine Third Person Follow component on Player CM.",
                playerCM);
            enabled = false;
            return;
        }

        playerCM.Follow = trackingTarget;
        trackingTarget.SetParent(null, true);
        yRotation = player.transform.eulerAngles.y;
        targetCameraSide = thirdPersonFollow.CameraSide >= 0.5f ? 1f : 0f;
        initialized = true;
    }

    private void OnEnable()
    {
        SettingsManager.OnSettingsChanged += Apply;
        Apply(SettingsManager.Current);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SettingsManager.OnSettingsChanged -= Apply;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (listener == null) return;
        // Desliga o listener do player no menu, liga nas outras cenas
        listener.enabled = scene.buildIndex != 0;
    }

    private void Update()
    {
        if (!initialized)
            return;

        PlayerController player = PlayerController.Instance;
        if (player == null)
            return;

        MenuManager menuManager = player.MenuManager;
        bool menuOpen = menuManager != null && menuManager.CurrentMenu != null;
        bool menuPaused = menuManager != null && menuManager.IsPaused;
        bool gamePaused = GameFlowManager.Instance != null && GameFlowManager.Instance.IsGamePaused;
        bool channeling = player.CastingState == CastState.Channeling;

        if (menuOpen || channeling || gamePaused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (keyboard != null && keyboard.qKey.wasPressedThisFrame)
            targetCameraSide = targetCameraSide >= 0.5f ? 0f : 1f;

        if (mouse != null && !menuOpen && !menuPaused && !gamePaused && !channeling)
        {
            float sensitivity = player.CameraSensitivity * Time.deltaTime;
            xRotation = Mathf.Clamp(xRotation - mouse.delta.y.ReadValue() * sensitivity, -85f, 85f);
            yRotation += mouse.delta.x.ReadValue() * sensitivity;
        }

        thirdPersonFollow.CameraSide = Mathf.MoveTowards(
            thirdPersonFollow.CameraSide,
            targetCameraSide,
            shoulderSwapSpeed * Time.deltaTime);

        bool zooming = (mouse != null && mouse.rightButton.isPressed)
            || player.CastingState == CastState.Aiming;
        float targetFov = zooming && !menuOpen ? FOVSetting / 2.5f : FOVSetting;
        FOV = Mathf.Lerp(FOV, targetFov, Time.deltaTime * 5f);
        playerCM.Lens.FieldOfView = FOV;

        trackingTarget.SetPositionAndRotation(
            player.transform.position,
            Quaternion.Euler(xRotation, yRotation, 0f));
    }

    private void Apply(GameSettings settings)
    {
        FOVSetting = settings.fov;
    }
}
