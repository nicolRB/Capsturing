using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class SpellcastingCoordinator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChannelingGameCoordinator channelingGame;
    [SerializeField] private TargetMapPlayer targetMapPlayer;
    [SerializeField] private PointTargetScript pointTarget;
    [SerializeField] private GameObject castingUI;
    [SerializeField] private GameObject spellList;
    [SerializeField] private SpellSelectUI spellSelectUI;
    [SerializeField] private ChannelingPercentageCounterScript percentageCounter;
    [SerializeField] private PercentageResultUI percentageResult;

    public GameObject CastingUI => castingUI;
    public TargetMapPlayer TargetMapPlayer => targetMapPlayer;
    public ChannelingGameCoordinator ChannelingGame => channelingGame;
    public ChannelingPercentageCounterScript PercentageCounter => percentageCounter;
    public PercentageResultUI PercentageResult => percentageResult;

    [Header("Spells")]
    [SerializeField] private SpellBase[] spells;
    [SerializeField] private int spellIndex = 0;

    public SpellBase[] Spells => spells;
    public int SpellIndex => spellIndex;

    [SerializeField] private List<float> spellCooldowns = new List<float>();

    public List<float> SpellCooldowns => spellCooldowns;

    private SpellBase CurrentSpell =>
        (spells != null && spells.Length > 0)
            ? spells[Mathf.Clamp(spellIndex, 0, spells.Length - 1)]
            : null;

    [SerializeField] private SpellBase.SpellType currentSpellType;

    public SpellBase.SpellType CurrentSpellType => currentSpellType;

    void Awake()
    {
        if (spellList != null)
        {
            spells = spellList.GetComponentsInChildren<SpellBase>();
            spellCooldowns = new List<float>(new float[spells.Length]);
        }
    }

    void Start()
    {
        if (channelingGame == null) channelingGame = FindFirstObjectByType<ChannelingGameCoordinator>();

        if (targetMapPlayer == null) targetMapPlayer = FindFirstObjectByType<TargetMapPlayer>();

        if (pointTarget == null) pointTarget = FindFirstObjectByType<PointTargetScript>();

        if (spellSelectUI == null) spellSelectUI = FindFirstObjectByType<SpellSelectUI>();

        if (castingUI != null) castingUI.SetActive(false);
        else Debug.LogWarning("SpellcastingCoordinator is missing the castingUI reference.", this);

        if (spellList != null) UpdateSpellList(); 
        else Debug.LogWarning("SpellcastingCoordinator is missing the spellList reference.", this);

        if (percentageCounter == null) percentageCounter 
            = FindFirstObjectByType<ChannelingPercentageCounterScript>();

        if (percentageResult == null) percentageResult = FindFirstObjectByType<PercentageResultUI>();

        if (HasMappedSpells())
        {
            WarnIfMissing(channelingGame, nameof(channelingGame));
            WarnIfMissing(targetMapPlayer, nameof(targetMapPlayer));
            WarnIfMissing(percentageCounter, nameof(percentageCounter));
            WarnIfMissing(percentageResult, nameof(percentageResult));
        }

        if (HasTargetedSpells())
            WarnIfMissing(pointTarget, nameof(pointTarget));

        if (spellList != null)
            WarnIfMissing(spellSelectUI, nameof(spellSelectUI));
    }

    void OnEnable()
    {
        // If the game recompiles during channeling, resets the player
        if (PlayerController.Instance != null && 
            (PlayerController.Instance.CastingState == CastState.Channeling 
            || PlayerController.Instance.CastingState == CastState.Casting 
            || PlayerController.Instance.CastingState == CastState.Aiming))
        {
            Debug.LogWarning("SpellcastingCoordinator: Recompilação detectada durante conjuração. Resetando estado para Idle.");
            CancelCast();
        }
    }

    void Update()
    {
        HandleSpellSelection();
        HandleCastInput();
        UpdateSpellCooldowns();
    }

    void HandleSpellSelection()
    { 
        PlayerController player = PlayerController.Instance;
        if (player == null || player.MenuManager == null || Mouse.current == null
            || player.CastingState != CastState.Idle
            || player.MenuManager.IsPaused
            || player.MenuManager.CurrentMenu != null
            || spells == null || spells.Length == 0) return;

        // Select spells with the mouse wheel.
        float scrollValue = -Mouse.current.scroll.ReadValue().y;
        
        if (scrollValue > 0f)
        {
            spellIndex = (spellIndex + 1) % spells.Length;
            Debug.Log($"Selected spell: {CurrentSpell?.SpellName}");
        }
        else if (scrollValue < 0f)
        {
            spellIndex = (spellIndex - 1 + spells.Length) % spells.Length;
            Debug.Log($"Selected spell: {CurrentSpell?.SpellName}");
        }

        currentSpellType = CurrentSpell.Type;
    }

    void HandleCastInput()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null || player.MenuManager == null
            || Keyboard.current == null || Mouse.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame && !player.MenuManager.IsPaused
        && player.MenuManager.CurrentMenu == null && spells != null && spells.Length > 0
        && spellCooldowns != null && spellIndex >= 0 && spellIndex < spellCooldowns.Count)
        {
            if (player.CastingState == CastState.Idle)
            {
                if (spellCooldowns[spellIndex] <= 0)
                {
                        if (CurrentSpell != null)
                            currentSpellType = CurrentSpell.Type;

                    BeginChannel();
                }            
                else
                {
                    Debug.Log("Spell currently in cooldown. Time left: " + spellCooldowns[spellIndex]);
                }
            }
            else if (player.CastingState == CastState.Channeling
                   || player.CastingState == CastState.Aiming) CancelCast();
        }

        if (player.CastingState == CastState.Aiming
        && Mouse.current.leftButton.wasPressedThisFrame)
        {
            CastSpell();
        }
    }

    void BeginChannel()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null || player.CameraController == null)
        {
            Debug.LogError("SpellcastingCoordinator: PlayerController or CameraController is not assigned.", this);
            return;
        }

        if (channelingGame == null)
        {
            Debug.LogError("SpellcastingCoordinator: ChannelingGameCoordinator is not assigned.", this);
            return;
        }

        Vector3 channelingPosition = channelingGame.transform.localPosition;
        channelingPosition.x = player.CameraController.IsRightShoulder ? 500f : -500f;
        channelingGame.transform.localPosition = channelingPosition;
        SpellBase spell = CurrentSpell;
        if (spell == null)
        {
            Debug.LogWarning("SpellcastingCoordinator: no spell selected.");
            return;
        }
        
        if (spell.SpellMap == null)
        {
            Debug.Log("Spell has no map. Delegating flow entirely to the spell.");
            
            spell.OnSpellResolved += HandleSpellResolved;
            
            player.SetCastingState(CastState.Casting);

            spell.OnCastStart();
            return; 
        }
        
        PlayerController.Instance.PlayerHUD.SetActive(false);

        if (castingUI != null)
        {
            foreach (Transform child in castingUI.transform)
            {
                if (child.CompareTag("Target"))
                    Destroy(child.gameObject);
            }
            castingUI.SetActive(true);
        }

        targetMapPlayer.LoadMap(spell.SpellMap);
        channelingGame.ResetCast();
        channelingGame.OnChannelingResolved += HandleChannelResolved;
        percentageCounter?.SetValues(
            spell.perfectWeight, spell.goodWeight, spell.missWeight,
            1f, 1f, 1f,
            0f, 0f, 0f,
            1f);

        PlayerController.Instance.SetCastingState(CastState.Channeling);

        spell.OnCastStart();
    }

    void CastSpell()
    {
        pointTarget?.ConsumeCurrentMousePress();

        if (CurrentSpell.Type != SpellBase.SpellType.PointTargeted)
            pointTarget?.ClearPoint();

        PlayerController.Instance.SetCastingState(CastState.Casting);
        CurrentSpell.OnSpellResolved += HandleSpellResolved;
        CurrentSpell.OnSpellCast();
    }

    void HandleChannelResolved(ChannelingGameCoordinator.ChannelingResult result)
    {
        channelingGame.OnChannelingResolved -=
            HandleChannelResolved;

        // Ignore delayed events from a previous cast.
        if (PlayerController.Instance.CastingState !=
            CastState.Channeling)
            return;

        CurrentSpell?.OnChannelComplete(result);

        // The spell may cancel the cast while handling this result.
        if (PlayerController.Instance.CastingState != CastState.Channeling)
            return;

        if (currentSpellType ==
                SpellBase.SpellType.Projectile ||
            currentSpellType ==
                SpellBase.SpellType.Targeted)
            PlayerController.Instance.SetCastingState(CastState.Aiming);
        else
        {
            PlayerController.Instance.SetCastingState(CastState.Casting);

            PlayerController.Instance.PlayerHUD.SetActive(true);
        }

        percentageCounter?.RecalculatePercentage(result);

        percentageResult?.gameObject.SetActive(true);

        if (percentageCounter != null)
        {
            percentageResult?.ShowResult(
                percentageCounter.Percentage,
                percentageCounter.PercentageText.color
            );
        }

        channelingGame.ResetCast();

        targetMapPlayer.ResetMap();

        castingUI?.SetActive(false);
    }

    void HandleSpellResolved()
    {
        CurrentSpell.OnSpellResolved -= HandleSpellResolved;
        spellCooldowns[spellIndex] = CurrentSpell.CooldownTime;
        PlayerController.Instance.SetCastingState(CastState.Idle);
        if (castingUI != null) castingUI.SetActive(false);
        if (PlayerController.Instance.PlayerHUD != null)
            PlayerController.Instance.PlayerHUD.SetActive(true);
    }

    public void CancelCast()
    {
        channelingGame.OnChannelingResolved -= HandleChannelResolved;
        CurrentSpell?.Cancel();
        spellCooldowns[spellIndex] = CurrentSpell.CooldownTime;
        if (castingUI != null) castingUI.SetActive(false);
        PlayerController.Instance.SetCastingState(CastState.Idle);
        PlayerController.Instance.PlayerHUD.SetActive(true);
        Debug.Log("Cast cancelled.");
    }

    public void SetSpellCooldowns(List<float> cooldowns)
    {
        for (int i = 0; i < spellCooldowns.Count; i++)
            spellCooldowns[i] = (cooldowns != null && i < cooldowns.Count) ? cooldowns[i] : 0f;
    }

    public void SetSpellCooldown(int spell, float cooldown)
    {
        if (spell >= 0 && spell < spellCooldowns.Count)
            spellCooldowns[spell] = cooldown;
        else
            Debug.LogError("spell index out of range");
    }

    void UpdateSpellCooldowns()
    {
        for (int i = 0; i < spellCooldowns.Count; i++)
        {
            if (spellCooldowns[i] > 0f)
            {
                spellCooldowns[i] -= Time.deltaTime;
                if (spellCooldowns[i] < 0f)
                {
                    spellCooldowns[i] = 0f;
                }
            }
        }
    }

    public void ResetCooldowns()
    {
        for (int i = 0; i < spellCooldowns.Count; i++)
        {
            spellCooldowns[i] = 0;
        }
    }

    void UpdateSpellList()
    {
        if (spellList != null)
        {
            if (spellSelectUI != null)
            {
                spellSelectUI.Setup(this);
                spellSelectUI.UpdateSpellList();
            }
        }
        else
        {
            Debug.LogWarning("SpellcastingCoordinator: SpellList GameObject is not assigned.");
        }
    }

    private bool HasMappedSpells()
    {
        if (spells == null)
            return false;

        foreach (SpellBase spell in spells)
        {
            if (spell != null && spell.SpellMap != null)
                return true;
        }

        return false;
    }

    private bool HasTargetedSpells()
    {
        if (spells == null)
            return false;

        foreach (SpellBase spell in spells)
        {
            if (spell != null &&
                (spell.Type == SpellBase.SpellType.PointTargeted
                || spell.Type == SpellBase.SpellType.Targeted))
                return true;
        }

        return false;
    }

    private void WarnIfMissing(UnityEngine.Object reference, string referenceName)
    {
        if (reference == null)
            Debug.LogWarning($"SpellcastingCoordinator is missing the {referenceName} reference.", this);
    }
}