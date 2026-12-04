using UnityEngine;
using UnityEngine.InputSystem;
using System;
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
    [SerializeField] private SpellBook spellBook;
    [SerializeField] private SpellNamePopup spellNamePopup;
    [SerializeField] private AudioSource audioSource;

    public GameObject CastingUI => castingUI;
    public TargetMapPlayer TargetMapPlayer => targetMapPlayer;
    public ChannelingGameCoordinator ChannelingGame => channelingGame;
    public PointTargetScript PointTarget => pointTarget;
    public ChannelingPercentageCounterScript PercentageCounter => percentageCounter;
    public PercentageResultUI PercentageResult => percentageResult;
    public int SpellIndex => spellIndex;

    [Header("Spells")]
    [SerializeField] private int spellIndex = 0;

    [Header("SFX")]
    [SerializeField] private AudioClip spellSelectSFX;

    private SpellBase.SpellType currentSpellType;

    public SpellBase.SpellType CurrentSpellType => currentSpellType;
    private SpellBase CurrentSpell =>
    Spells.Count > 0 ? Spells[Mathf.Clamp(spellIndex, 0, Spells.Count - 1)] : null;
    public IReadOnlyList<SpellBase> Spells =>
        spellBook != null ? spellBook.PreparedSpells : Array.Empty<SpellBase>();
    private SpellBase activeSpell;

    public List<float> SpellCooldowns
    {
        get
        {
            var cooldowns = new List<float>(Spells.Count);
            foreach (SpellBase spell in Spells)
                cooldowns.Add(spell != null ? spell.CooldownRemaining : 0f);

            return cooldowns;
        }
    }

    public float GetSpellCooldown(int index)
    {
        return index >= 0 && index < Spells.Count && Spells[index] != null
            ? Spells[index].CooldownRemaining
            : 0f;
    }

    void Start()
    {
        if (spellBook == null) spellBook = SpellBook.Instance;
        if (spellBook == null)
            spellBook = FindFirstObjectByType<SpellBook>();

        if (spellBook != null)
        {
            spellBook.OnPreparedSpellsChanged += HandlePreparedChanged;
        }
        else
        {
            Debug.LogWarning("SpellcastingCoordinator is missing the SpellBook reference.", this);
        }

        if (channelingGame == null) channelingGame = FindFirstObjectByType<ChannelingGameCoordinator>();

        if (targetMapPlayer == null) targetMapPlayer = FindFirstObjectByType<TargetMapPlayer>();

        if (pointTarget == null) pointTarget = FindFirstObjectByType<PointTargetScript>();

        if (spellSelectUI == null) spellSelectUI = FindFirstObjectByType<SpellSelectUI>();

        if (castingUI != null) castingUI.SetActive(false);
        else Debug.LogWarning("SpellcastingCoordinator is missing the castingUI reference.", this);

        spellIndex = Spells.Count == 0 ? 0 : Mathf.Clamp(spellIndex, 0, Spells.Count - 1);
        if (CurrentSpell != null)
            currentSpellType = CurrentSpell.Type;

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

    void OnDestroy()
    {
        if (spellBook != null) spellBook.OnPreparedSpellsChanged -= HandlePreparedChanged;
    }

    void HandlePreparedChanged()
    {
        spellIndex = Spells.Count == 0 ? 0 : Mathf.Clamp(spellIndex, 0, Spells.Count - 1);
        if (CurrentSpell != null)
            currentSpellType = CurrentSpell.Type;
        spellSelectUI?.UpdateSpellList();
    }

    void HandleSpellSelection()
    { 
        PlayerController player = PlayerController.Instance;
        if (player == null || player.MenuManager == null || Mouse.current == null
            || player.CastingState != CastState.Idle
            || player.MenuManager.IsPaused
            || player.MenuManager.CurrentMenu != null
            || Spells.Count == 0) return;

        // Select spells with the mouse wheel.
        float scrollValue = -Mouse.current.scroll.ReadValue().y;
        bool selectionChanged = false;
        
        if (scrollValue > 0f)
        {
            spellIndex = (spellIndex + 1) % Spells.Count;
            Debug.Log($"Selected spell: {CurrentSpell?.SpellName}");
            selectionChanged = true;
        }
        else if (scrollValue < 0f)
        {
            spellIndex = (spellIndex - 1 + Spells.Count) % Spells.Count;
            Debug.Log($"Selected spell: {CurrentSpell?.SpellName}");
            selectionChanged = true;
        }

        if (CurrentSpell != null)
            currentSpellType = CurrentSpell.Type;

        if (selectionChanged && spellNamePopup != null && CurrentSpell != null)
        {
            spellNamePopup.ShowSpellName(CurrentSpell.SpellName);
            if (audioSource != null && spellSelectSFX != null)
            {
                audioSource.PlayOneShot(spellSelectSFX, SettingsManager.SfxVolumeMultiplier);
            }
        }
    }

    void HandleCastInput()
    {
        PlayerController player = PlayerController.Instance;
        if (player == null || player.MenuManager == null
            || Keyboard.current == null || Mouse.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame && !player.MenuManager.IsPaused
        && player.MenuManager.CurrentMenu == null && CurrentSpell != null)
        {
            if (player.CastingState == CastState.Idle)
            {
                if (CurrentSpell.IsReady)
                {
                    currentSpellType = CurrentSpell.Type;

                    BeginChannel();
                }            
                else
                {
                    Debug.Log("Spell currently in cooldown. Time left: " + CurrentSpell.CooldownRemaining);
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
        activeSpell = spell;
        
        if (spell.SpellMap == null)
        {
            Debug.Log("Spell has no map. Delegating flow entirely to the spell.");
            
            spell.OnSpellResolved += HandleSpellResolved;
            
            player.SetCastingState(CastState.Casting);

            spell.PlayConjureSFX();
            spell.OnCastStart();
            return; 
        }
        
        PlayerController.Instance.HUD.InstantHideHud(true);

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

        spell.PlayConjureSFX();
        spell.OnCastStart();
    }

    void CastSpell()
    {
        pointTarget?.ConsumeCurrentMousePress();

        SpellBase spell = activeSpell ?? CurrentSpell;
        if (spell == null)
            return;

        if (spell.Type != SpellBase.SpellType.PointTargeted)
            pointTarget?.ClearPoint();

        PlayerController.Instance.SetCastingState(CastState.Casting);
        spell.OnSpellResolved += HandleSpellResolved;
        spell.PlayCastSFX();
        spell.OnSpellCast();
    }

    void HandleChannelResolved(ChannelingGameCoordinator.ChannelingResult result)
    {
        channelingGame.OnChannelingResolved -=
            HandleChannelResolved;

        // Ignore delayed events from a previous cast.
        if (PlayerController.Instance.CastingState !=
            CastState.Channeling)
            return;

        activeSpell?.OnChannelComplete(result);

        // The spell may cancel the cast while handling this result.
        if (PlayerController.Instance.CastingState != CastState.Channeling)
            return;

        if (activeSpell != null && (activeSpell.Type ==
                SpellBase.SpellType.Projectile ||
            activeSpell.Type == SpellBase.SpellType.Targeted))
            PlayerController.Instance.SetCastingState(CastState.Aiming);
        else
        {
            PlayerController.Instance.SetCastingState(CastState.Casting);

            PlayerController.Instance.HUD.InstantHideHud(false);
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
        SpellBase resolvedSpell = activeSpell;
        if (resolvedSpell == null)
            return;

        resolvedSpell.OnSpellResolved -= HandleSpellResolved;
        resolvedSpell.StartCooldown();
        activeSpell = null;

        PlayerController player = PlayerController.Instance;
        if (player != null)
        {
            player.SetCastingState(CastState.Idle);
            if (player.HUD != null)
                player.HUD.InstantHideHud(false);
        }
        if (castingUI != null) castingUI.SetActive(false);
    }

    public void CancelCast()
    {
        if (channelingGame != null)
            channelingGame.OnChannelingResolved -= HandleChannelResolved;

        SpellBase cancelledSpell = activeSpell ?? CurrentSpell;
        if (cancelledSpell != null)
        {
            cancelledSpell.OnSpellResolved -= HandleSpellResolved;
            cancelledSpell.Cancel();
            cancelledSpell.StartCooldown();
        }
        activeSpell = null;

        if (castingUI != null) castingUI.SetActive(false);
        PlayerController player = PlayerController.Instance;
        if (player != null)
        {
            player.SetCastingState(CastState.Idle);
            if (player.HUD != null)
                player.HUD.InstantHideHud(false);
        }
        Debug.Log("Cast cancelled.");
    }

    public void SetSpellCooldowns(List<float> cooldowns)
    {
        for (int i = 0; i < Spells.Count; i++)
            Spells[i]?.SetCooldownRemaining(
                cooldowns != null && i < cooldowns.Count ? cooldowns[i] : 0f);
    }

    public void SetSpellCooldown(int spell, float cooldown)
    {
        if (spell >= 0 && spell < Spells.Count && Spells[spell] != null)
            Spells[spell].SetCooldownRemaining(cooldown);
        else
            Debug.LogError("spell index out of range");
    }

    void UpdateSpellCooldowns()
    {
        foreach (SpellBase spell in Spells)
            spell?.TickCooldown(Time.deltaTime);
    }

    public void ResetCooldowns()
    {
        foreach (SpellBase spell in Spells)
            spell?.SetCooldownRemaining(0f);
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
        foreach (SpellBase spell in Spells)
        {
            if (spell != null && spell.SpellMap != null)
                return true;
        }

        return false;
    }

    private bool HasTargetedSpells()
    {
        foreach (SpellBase spell in Spells)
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