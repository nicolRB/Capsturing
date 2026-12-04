using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public enum RunicFightingCommand { Pacific, Escort, Aggressive }
public enum RunicPointCommand { Stand, Scout, Patrol, Ignore }
public enum MovementMode { Idle, Walking, Jogging, Sprinting }


// Idle - no active action; Channeling - playing the spell minigame;
// Aiming - the spell is charged and ready to launch;
// Casting - lançando feitiço
public enum CastState { Idle, Channeling, Aiming, Casting } 

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }

    [Header("Stats")]
    [SerializeField] private int maxHP = 100;
    [SerializeField] private int currentHP = 100;
    [SerializeField] private int defense = 5;
    [SerializeField] private int magicDefense = 5;
    [SerializeField] private int knockbackResistance = 0;
    [SerializeField] private int magic = 10;

    [Header("Resonance")]
    [SerializeField] private int resonantDefense;
    [SerializeField] private int resonantMagicDefense;
    [SerializeField] private int resonantMagic;

    public int MaxHP => maxHP;
    public int CurrentHP => currentHP;
    public int Defense => defense + resonantDefense;
    public int MagicDefense => magicDefense + resonantMagicDefense;
    public int Magic => magic + resonantMagic;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 1.25f;
    [SerializeField] private float jogSpeed = 5f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float currentSpeed;
    [SerializeField] private Key runKey = Key.LeftShift;
    [SerializeField] private Key walkKey = Key.LeftCtrl;
    private bool isTryingToWalk;
    private bool isTryingToSprint;

    [SerializeField, Range(0f, 1f)] private float knockbackUpwardBias = 0.75f;

    public float WalkSpeed => walkSpeed;
    public float JogSpeed => jogSpeed;
    public float SprintSpeed => sprintSpeed;
    public bool IsTryingToWalk => isTryingToWalk;
    public bool IsTryingToSprint => isTryingToSprint;

    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float jumpBufferTime = 0.2f;

    private float coyoteTimer = 0f;
    private float jumpBufferTimer = 0f;

    [Header("Dash")]
    [SerializeField] private float dashForce = 6f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    [SerializeField] private float iframes = 0.2f;
    [SerializeField] private float invencibilityTime;

    private float dashTimer = 0f;
    private float cooldownTimer = 0f;
    private bool isDashing = false;
    private Vector3 dashDirection;

    public float InvencibilityTime => invencibilityTime;

    [Header("Dash Input")]
    [SerializeField] private float tapThreshold = 0.2f;
    private float shiftPressedTime = 0f;
    private bool isHoldingShift = false;

    [Header("Mouse Look")]
    [SerializeField] private float cameraSensitivity;

    public float CameraSensitivity => cameraSensitivity;

    private Rigidbody rb;
    private CapsuleCollider capsule;
    private Vector3 movementDirection;
    private int groundCheckMask;

    [Header("State Flags")]
    [SerializeField] private bool moving = false;

    public bool Moving => moving;

    [SerializeField] private CastState castingState = CastState.Idle;

    public CastState CastingState => castingState;

    [Header("Runics")]
    [SerializeField] private int maxPartySize = 3;
    [SerializeField] private Runic summonedRunic;
    [SerializeField] private RunicFightingCommand fightingCommand = RunicFightingCommand.Escort;
    [SerializeField] private RunicPointCommand pointCommand = RunicPointCommand.Stand;
    [SerializeField] private Runic commandedTarget;

    public int MaxPartySize => maxPartySize;
    public Runic SummonedRunic => summonedRunic;

    [Header("References")]
    [SerializeField] private GameObject playerCharacter;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MenuManager menuManager;
    [SerializeField] private PlayerHud playerHUD;
    [SerializeField] private CanvasGroup hudCanvasGroup;
    [SerializeField] private GameObject aimIndicator;
    [SerializeField] private Transform firePoint;
    [SerializeField] private SpellcastingCoordinator spellcastingCoordinator;
    [SerializeField] private RunicCommands runicCommand;
    [SerializeField] private SummonedRunicUI summonedRunicUI;
    [SerializeField] private PlayerAnimationCoordinator animationCoordinator;
    [SerializeField] private PlayerSFXController sfxController;

    private bool useAimIndicator = true;
    private float groundedGraceTimer;
    private bool frozen;
    private bool wantsToFaceCamera;
    private bool isDead;
    private bool wasGrounded;
    private bool InputBlocked =>
    frozen || (GameFlowManager.Instance != null && GameFlowManager.Instance.IsGamePaused) || isDead;

    public event Action OnJumped;
    public event Action OnLanded;

    public GameObject PlayerCharacter => playerCharacter;
    public CameraController CameraController => cameraController;
    public MenuManager MenuManager
    {
        get
        {
            if (menuManager == null)
                menuManager = FindFirstObjectByType<MenuManager>();
            return menuManager;
        }
    }
    public PlayerHud HUD => playerHUD;
    public GameObject AimIndicator => aimIndicator;
    public Transform FirePoint => firePoint;
    public bool UseAimIndicator => useAimIndicator;
    public RunicFightingCommand FightingCommand => fightingCommand;
    public RunicPointCommand PointCommand => pointCommand;
    public Runic CommandedTarget => commandedTarget;
    public RunicCommands RunicCommand => runicCommand;
    public SummonedRunicUI RunicUI => summonedRunicUI;
    public Rigidbody Rb => rb;
    public PlayerAnimationCoordinator AnimationCoordinator => animationCoordinator;
    public MovementMode MovementMode { get; private set; }
    public SpellcastingCoordinator SpellcastingCoordinator => spellcastingCoordinator;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"PlayerController duplicated in '{name}'.", this);
            gameObject.SetActive(false);
            Destroy(transform.root.gameObject);
            return;
        }
        Instance = this;

        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();
        runicCommand = GetComponent<RunicCommands>();

        groundCheckMask = Physics.DefaultRaycastLayers;
        int hitboxLayer = LayerMask.NameToLayer("Hitbox");
        if (hitboxLayer >= 0)
            groundCheckMask &= ~(1 << hitboxLayer);

        if (rb == null)
        {
            Debug.LogWarning("PlayerController is missing the required Rigidbody component.", this);
            enabled = false;
            return;
        }

        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (capsule == null)
            Debug.LogWarning("PlayerController is missing the required CapsuleCollider component.", this);
        else
            wasGrounded = IsGrounded();

        SettingsManager.OnSettingsChanged += Apply;

        currentSpeed = jogSpeed;
        if (cameraController == null) 
            cameraController = FindFirstObjectByType<CameraController>();

        if (menuManager == null) 
            menuManager = FindFirstObjectByType<MenuManager>();

        if (playerHUD == null) 
            playerHUD = FindFirstObjectByType<PlayerHud>();

        if (playerCharacter == null) 
            playerCharacter = gameObject;

        if (spellcastingCoordinator == null) 
            spellcastingCoordinator = FindFirstObjectByType<SpellcastingCoordinator>();

        if (summonedRunicUI == null)
        {
            summonedRunicUI = FindFirstObjectByType<SummonedRunicUI>();
            if (summonedRunicUI != null)
                summonedRunicUI.gameObject.SetActive(false);
        }

        if (animationCoordinator == null)
            animationCoordinator = GetComponent<PlayerAnimationCoordinator>();

        if (sfxController == null)
            sfxController = GetComponent<PlayerSFXController>();

        WarnIfMissing(cameraController, nameof(cameraController));
        WarnIfMissing(menuManager, nameof(menuManager));
        WarnIfMissing(aimIndicator, nameof(aimIndicator));
        WarnIfMissing(spellcastingCoordinator, nameof(spellcastingCoordinator));
        WarnIfMissing(animationCoordinator, nameof(animationCoordinator));

        Apply(SettingsManager.Current);
    }

    void OnDisable() => SettingsManager.OnSettingsChanged -= Apply;

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SetCastingState(CastState newState)
    {
        if (castingState == newState)
            return;

        castingState = newState;

        Debug.Log("Casting State changed to " + castingState);
    }

    public void ToggleAimIndicator(bool state)
    {
        useAimIndicator = state;
    }

    private void Update()
    {
        if (InputBlocked)
        {
            moving = false; // evita ficar com a animação de andar "presa"
            movementDirection = Vector3.zero;
            MovementMode = MovementMode.Idle;
            return;
        }

        if (groundedGraceTimer > 0f)
            groundedGraceTimer -= Time.deltaTime;

        HandleMovementInput();
        HandleDashInput();
        HandleJumpInput();
        UpdateGroundedState();
        HandleRotation();
        UpdateCooldowns();
        if (currentHP <= 0) Die();
        if (castingState == CastState.Aiming && useAimIndicator && aimIndicator != null)
        {
            aimIndicator.SetActive(true);
            AimIndicatorAnimation();
        }
        else if (aimIndicator != null && aimIndicator.activeSelf) aimIndicator.SetActive(false);

        if (invencibilityTime > 0)
            invencibilityTime -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        if (InputBlocked) return;

        if (wantsToFaceCamera && !isDashing && cameraController != null)
        {
            Quaternion target = Quaternion.Euler(0f, cameraController.yRotation, 0f);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, target, Time.fixedDeltaTime * 15f));
        }

        if (isDashing)
            AdvanceDashPhysics();
        else if (movementDirection.sqrMagnitude > 0f)
            rb.MovePosition(rb.position + movementDirection * currentSpeed * Time.fixedDeltaTime);

        HandleJumpPhysics();
    }

    // ---------------- MOVEMENT ----------------
    private void HandleMovementInput()
    {
        Vector2 moveInput = Vector2.zero;

        if (castingState != CastState.Channeling && (Keyboard.current.wKey.isPressed 
        || Keyboard.current.upArrowKey.isPressed)) 
            moveInput.y += 1f;
        if (castingState != CastState.Channeling && (Keyboard.current.sKey.isPressed 
        || Keyboard.current.downArrowKey.isPressed)) 
            moveInput.y -= 1f;
        if (castingState != CastState.Channeling && (Keyboard.current.aKey.isPressed 
        || Keyboard.current.leftArrowKey.isPressed)) 
            moveInput.x -= 1f;
        if (castingState != CastState.Channeling && (Keyboard.current.dKey.isPressed 
        || Keyboard.current.rightArrowKey.isPressed)) 
            moveInput.x += 1f;

        moveInput = moveInput.normalized;
        movementDirection = transform.forward * moveInput.y + transform.right * moveInput.x;

        if (moveInput.magnitude > 0.1f)
            moving = true;
        else
            moving = false;

        if (!isDashing)
        {
            isTryingToWalk = Keyboard.current[walkKey].isPressed;
            isTryingToSprint = Keyboard.current[runKey].isPressed;
            bool isMovingForward = moveInput.y > 0f;

            float targetSpeed = jogSpeed;
            if (isTryingToWalk)
                targetSpeed = walkSpeed;
            else if (isTryingToSprint && isMovingForward)
                targetSpeed = sprintSpeed;

            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * 5f);

            if (!moving)
                MovementMode = MovementMode.Idle;
            else if (isTryingToWalk)
                MovementMode = MovementMode.Walking;
            else if (isTryingToSprint && isMovingForward)
                MovementMode = MovementMode.Sprinting;
            else
                MovementMode = MovementMode.Jogging;
        }
        else
        {
            MovementMode = MovementMode.Idle;
        }
    }

    // ---------------- DASH ----------------
    private void HandleDashInput()
    {
        if (!IsGrounded()) 
        {
            isDashing = false;
            return;
        }
        Vector2 moveInput = Vector2.zero;
        if (castingState != CastState.Channeling && (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)) moveInput.y += 1f;
        if (castingState != CastState.Channeling && (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)) moveInput.y -= 1f;
        if (castingState != CastState.Channeling && (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)) moveInput.x -= 1f;
        if (castingState != CastState.Channeling && (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)) moveInput.x += 1f;

        Vector3 movement = transform.forward * moveInput.y + transform.right * moveInput.x;

        if (castingState != CastState.Channeling && Keyboard.current[runKey].wasPressedThisFrame)
        {
            shiftPressedTime = 0f;
            isHoldingShift = true;
        }

        if (castingState != CastState.Channeling && isHoldingShift && Keyboard.current[runKey].isPressed)
        {
            shiftPressedTime += Time.deltaTime;
        }

        if (castingState != CastState.Channeling && isHoldingShift && Keyboard.current[runKey].wasReleasedThisFrame)
        {
            if (shiftPressedTime <= tapThreshold && cooldownTimer <= 0f && !isDashing &&
                (Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed || 
                Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed || 
                Keyboard.current.upArrowKey.isPressed || Keyboard.current.downArrowKey.isPressed || 
                Keyboard.current.leftArrowKey.isPressed || Keyboard.current.rightArrowKey.isPressed) 
            )
            {
                dashDirection = movement.sqrMagnitude > 0 ? movement.normalized : transform.forward;
                isDashing = true;
                dashTimer = dashDuration;
                cooldownTimer = dashCooldown;

                invencibilityTime = iframes;

                Vector3 velocity = rb.linearVelocity;
                velocity.x = 0f;
                velocity.z = 0f;
                rb.linearVelocity = velocity;
            }
            isHoldingShift = false;
        }

    }

    private void AdvanceDashPhysics()
    {
        if (dashDuration <= 0f)
        {
            isDashing = false;
            return;
        }

        float dashProgress = dashTimer / dashDuration;
        rb.MovePosition(rb.position + dashDirection * dashForce * dashProgress * Time.fixedDeltaTime);
        dashTimer -= Time.fixedDeltaTime;

        if (dashTimer <= 0f)
        {
            isDashing = false;
            Vector3 velocity = rb.linearVelocity;
            velocity.x = 0f;
            velocity.z = 0f;
            rb.linearVelocity = velocity;
        }
    }

    // ---------------- JUMP ----------------
    private void HandleJumpInput()
    {
        if (castingState != CastState.Channeling && Keyboard.current.spaceKey.wasPressedThisFrame)
            jumpBufferTimer = jumpBufferTime;
        else
            jumpBufferTimer -= Time.deltaTime;

        if (IsGrounded())
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;
    }

    private void HandleJumpPhysics()
    {
        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Vector3 lv = rb.linearVelocity;
            lv.y = 0f;
            rb.linearVelocity = lv;
            
            if (animationCoordinator != null)
                animationCoordinator.JumpAnimation();

            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            OnJumped?.Invoke();
        }
    }

    // ---------------- ROTATION ----------------
    private void HandleRotation()
    {
        if (menuManager == null) return;

        if (castingState == CastState.Channeling || isDashing || menuManager.CurrentMenu != null)
        {
            wantsToFaceCamera = false;
            return;
        }

        wantsToFaceCamera = moving
            || Mouse.current.rightButton.isPressed
            || Mouse.current.leftButton.isPressed
            || Keyboard.current[runKey].isPressed
            || castingState == CastState.Aiming;
    }

    // ---------------- COOLDOWNS ----------------
    private void UpdateCooldowns()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;
    }

    private void UpdateGroundedState()
    {
        bool grounded = IsGrounded();

        if (grounded && !wasGrounded)
            OnLanded?.Invoke();

        wasGrounded = grounded;
    }

    // ---------------- GROUND CHECK ----------------
    public bool IsGrounded()
    {
        if (frozen) return true;
        if (capsule == null) return false;

        Vector3 origin = rb.position + Vector3.up * 0.1f;
        float radius = capsule.radius * 0.85f;
        float maxDistance = capsule.bounds.extents.y + 0.2f;

        bool hit = Physics.SphereCast(
            origin,
            radius,
            Vector3.down,
            out _,
            maxDistance,
            groundCheckMask,
            QueryTriggerInteraction.Ignore);

        if (groundedGraceTimer > 0f)
        {
            if (hit) groundedGraceTimer = 0f;   // chão confirmado, não precisa mais do grace
            return true;
        }

        return hit;
    }

    private void AimIndicatorAnimation()
    {
        if (aimIndicator == null) return;

        float pulse = Mathf.Sin(Time.time * 5f) * 0.5f + 0.5f; // oscillates between 0 and 1
        float scale = Mathf.Lerp(0.9f, 1.1f, pulse);
        aimIndicator.transform.localScale = new Vector3(scale, scale, scale);
    }

    public IEnumerator LoadPlayerData(SaveDataContainer data)
    {
        isDead = false;
        playerHUD.InstantHideHud(false);

        maxHP = data.playerMaxHP;
        currentHP = data.playerHP;
        Vector3 loadedPosition = new Vector3(data.playerPosition[0], data.playerPosition[1], data.playerPosition[2]);
        Quaternion loadedRotation = Quaternion.Euler(0f, data.playerRotation, 0f);

        movementDirection = Vector3.zero;
        moving = false;
        wantsToFaceCamera = false;
        isDashing = false;
        dashTimer = 0f;
        jumpBufferTimer = 0f;

        TeleportTo(loadedPosition, loadedRotation);

        SpellBook spellBook = SpellBook.Instance;
        if (spellBook != null)
        {
            foreach (Transform spell in spellBook.spellListParent)
            {
                if (spell.TryGetComponent<SpellBase>(out _))
                    Destroy(spell.gameObject);
            }

            yield return null;

            spellBook.RefreshOwned();

            foreach (string spellId in data.spellsLearnt)
                spellBook.LearnSpell(spellId);
        }

        if (spellcastingCoordinator != null)
            spellcastingCoordinator.SetSpellCooldowns(data.spellCooldownList);
        else
            Debug.LogWarning("PlayerController cannot load spell cooldowns because spellcastingCoordinator is missing.", this);
    }

    public void PopulateSaveData(SaveDataContainer data)
    {
        data.playerMaxHP = maxHP;
        data.playerHP = currentHP;
        data.playerPosition[0] = transform.position.x;
        data.playerPosition[1] = transform.position.y;
        data.playerPosition[2] = transform.position.z;
        data.playerRotation = transform.rotation.eulerAngles.y;

        if (SpellBook.Instance != null)
        {
            data.spellsLearnt = SpellBook.Instance.OwnedSpells
                .Select(spell => spell.SpellId)
                .ToList();
        }

        if (spellcastingCoordinator != null)
            data.spellCooldownList = spellcastingCoordinator.SpellCooldowns;
    }

    // ---------------- Combat ---------------- 

    public void TakeDamage(int damage)
    {
        if (castingState == CastState.Channeling) return;

        Debug.Log("Player took " + damage + " damage.");

        if (damage > 0)
            currentHP -= damage;

        sfxController?.PlayDamageSFX();

        if (currentHP <= 0)
            Die();
    }

    public int CalculateDamage(Skill skill, Runic attacker, float totalPower)
    {
        return CalculateDamage(totalPower, DamageProfile.FromSkill(skill, attacker));
    }

    public int CalculateDamage(float totalPower, DamageProfile profile)
    {
        return DamageCalculator.Calculate(totalPower, profile, Defense, MagicDefense);
    }

    public void ApplyKnockback(Transform knockbackOrigin, float knockback)
    {
        if (knockback == 0 || knockbackOrigin == null)
            return;
        
        Vector3 away = transform.position - knockbackOrigin.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
        {
            away = knockbackOrigin.transform.forward;
            away.y = 0f;
        }

        if (away.sqrMagnitude < 0.001f)
            away = Vector3.forward;

        away.Normalize();

        Vector3 direction = (away + Vector3.up * Mathf.Max(0f, knockbackUpwardBias)).normalized;
        float resistance = Mathf.Clamp01(knockbackResistance / 100f);
        Runic runicAttacker = knockbackOrigin.GetComponent<Runic>();
        float weightFactor;
        if (runicAttacker == null)
            runicAttacker = knockbackOrigin.GetComponentInParent<Runic>();

        if (runicAttacker != null)
            weightFactor = runicAttacker.Weight / Mathf.Max(runicAttacker.Weight + rb.mass, 0.01f);
        else 
            weightFactor = 1;
        
        float impulse = knockback * weightFactor * (1f - resistance);
        
        Debug.Log(impulse + " impulse applied to player.");

        if (impulse >= 0)
            rb.AddForce(impulse*direction, ForceMode.Impulse);
    }

    public void Heal(int healing)
    {
        if (healing > 0)
        {
            currentHP += healing;
            currentHP = Mathf.Min(currentHP, maxHP);
        }
    }

    public void FullHeal()
    {
        currentHP = maxHP;
    }

    public void SetHP(int amount)
    {
        currentHP = amount;
        currentHP = Mathf.Min(currentHP, maxHP);

        if (amount < 0)
            Die();
    }

    public void SetMaxHP(int amount)
    {
        maxHP = amount > 0 ? amount : 1;
    }

    public void Die()
    {
        if (isDead)
            return;

        if (playerHUD != null)
            StartCoroutine(playerHUD.SmoothHideHud(true));
        else
            Debug.LogWarning("PlayerController: Player HUD not found; cannot hide it on death.", this);

        Debug.Log("Player has died");

        sfxController?.PlayDeathSFX();

        if (currentHP > 0)
            currentHP = 0;

        if (currentHP < 0)
            Debug.Log("Overkill Damage Amout = " + (-currentHP));

        isDead = true;

        if (GameOver.Instance != null)
        {
            GameOver.Instance.StartCoroutine(GameOver.Instance.FadeInGameOverScreen());
            GameOver.Instance.StartCoroutine(GameOver.Instance.PlayGameOverMusicAfterDelay());
        }
        else
        {
            Debug.Log("PlayerController: GameOver instance not found.");
        }

        if (GameFlowManager.Instance != null)
        {
            GameFlowManager.Instance.SetState(GameStateType.GameOver);
        }
    }

    // ---------------- Runic Commands ----------------

    public void SetCommandedTarget(Runic target)
    {
        commandedTarget = target;

        if (target == null)
            Debug.Log("Alvo do Rúnico limpo.");
    }

    // ---------------- Miscellaneous ----------------

    public void ApplyRunicResonance(List<RunicSaveData> party)
    {
        if (party == null || party.Count == 0)
        {
            resonantDefense = 0;
            resonantMagic = 0;
            resonantMagicDefense = 0;
            return;
        }

        resonantDefense = Mathf.RoundToInt(
            party.Sum(r => r.defense / 6) + party.Max(r => r.defense / 3));

        resonantMagic = Mathf.RoundToInt(
            party.Sum(r => r.magic / 6) + party.Max(r => r.magic / 3));

        resonantMagicDefense = Mathf.RoundToInt(
            party.Sum(r => r.magicDefense / 6) + party.Max(r => r.magicDefense / 3));
    }

    // ---------------- Utility ----------------

    public void TeleportTo(Vector3 position, Quaternion rotation)
    {
        groundedGraceTimer = 0.3f;

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.position = position;
        rb.rotation = rotation;
        transform.SetPositionAndRotation(position, rotation);

        if (cameraController != null)
            cameraController.yRotation = rotation.eulerAngles.y;

        isDashing = false;
        dashTimer = 0f;
        Physics.SyncTransforms();

        if (animationCoordinator != null)
            animationCoordinator.ResetToIdle();
    }

    public void SetFrozen(bool value)
    {
        frozen = value;

        if (value)
        {
            if (!rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            isDashing = false;
            rb.isKinematic = true;
        }
        else
        {
            rb.isKinematic = false;
            groundedGraceTimer = 0.3f;
        }
    }

    public void SetSummonedRunic(Runic runic)
    {
        if (runic == null)
        {
            ClearSummonedRunic();
            return;
        }

        summonedRunic = runic;

        if (summonedRunicUI != null)
        {
            summonedRunicUI.gameObject.SetActive(true);
            summonedRunicUI.SetRunic(summonedRunic);
        }

        if (playerHUD != null && playerHUD.RunicCommandsUI != null)
            playerHUD.RunicCommandsUI.SetActive(summonedRunic != null);
    }

    public void ClearSummonedRunic()
    {
        summonedRunic = null;

        if (summonedRunicUI != null)
        {
            summonedRunicUI.SetRunic(null);
            summonedRunicUI.gameObject.SetActive(false);
        }

        if (playerHUD != null && playerHUD.RunicCommandsUI != null)
            playerHUD.RunicCommandsUI.SetActive(false);
    }

    // destroys PlayerController's root parent for cleanup
    public void DestroyUser()
    {
        GameObject root = gameObject.transform.root.gameObject;
        Destroy(root);
    }
    
    public void Respawn(string respawnPointId)
    {
        isDead = false;
        FullHeal();
        playerHUD.InstantHideHud(false);

        if (RunicStorageManager.Instance != null)
            RunicStorageManager.Instance.HealAllRunics();

        SetCastingState(CastState.Idle);
        movementDirection = Vector3.zero;
        moving = false;
        jumpBufferTimer = 0f;
        invencibilityTime = 2f;
        ClearSummonedRunic();

        foreach (var point in FindObjectsByType<RespawnPoint>(FindObjectsSortMode.None))
        {
            if (point.RespawnPointId != respawnPointId) continue;
            TeleportTo(point.transform.position, point.transform.rotation);
            if (GameFlowManager.Instance != null)
                GameFlowManager.Instance.SetState(GameStateType.Playing);
            return;
        }

        Debug.LogWarning($"Respawn point with ID '{respawnPointId}' not found.");
    }

    private void WarnIfMissing(UnityEngine.Object reference, string referenceName)
    {
        if (reference == null)
            Debug.LogWarning($"PlayerController is missing the {referenceName} reference.", this);
    }

    // ---------------- Settings ---------------- 

    void Apply(GameSettings s)
    {
        cameraSensitivity = s.cameraSensitivity;

        if (playerHUD == null)
        {
            Debug.LogWarning("PlayerController: PlayerHUD is not assigned or found.", this);
            return;
        }

        playerHUD.transform.localScale = new Vector3(s.hudScale, s.hudScale, s.hudScale);

        if (hudCanvasGroup == null)
            hudCanvasGroup = playerHUD.GetComponent<CanvasGroup>();

        if (hudCanvasGroup != null)
            hudCanvasGroup.alpha = s.hudOpacity / 100f;
    }
}