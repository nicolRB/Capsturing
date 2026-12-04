using System;
using UnityEngine;

public abstract class SpellBase : MonoBehaviour
{
    [Header("Spell Identity")]
    [SerializeField] private string spellName;
    [SerializeField] private string spellId;
    [SerializeField] private string description;
    [SerializeField] private float cooldownTime = 1f;
    public enum SpellType { Projectile, Targeted, PointTargeted, Self, Ally }
    [SerializeField] private SpellType spellType;
    [SerializeField] private TargetMapAsset spellMap;
    [SerializeField] private Sprite spellIcon;
    [SerializeField] private AudioClip conjureSound;
    [SerializeField] private AudioClip castSound;

    public float CooldownRemaining { get; private set; }
    public bool IsReady => CooldownRemaining <= 0f;
    public string SpellName => spellName;
    public string SpellId => spellId;
    public string Description => description;
    public float CooldownTime => cooldownTime;
    public SpellType Type => spellType;
    public TargetMapAsset SpellMap => spellMap;
    public Sprite SpellIcon => spellIcon;

    public void PlayConjureSFX() => PlaySFX(conjureSound);
    public void PlayCastSFX() => PlaySFX(castSound);

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;

        if (SFXPlayer.Instance != null)
            SFXPlayer.Instance.Play2DSFX(clip);
        else
            Debug.LogWarning($"SpellBase '{spellName}': SFXPlayer instance not found.", this);
    }

    public void StartCooldown() => CooldownRemaining = cooldownTime;
    public void SetCooldownRemaining(float value) => CooldownRemaining = Mathf.Max(0f, value);
    public void TickCooldown(float dt)
    {
        if (CooldownRemaining > 0f)
            CooldownRemaining = Mathf.Max(0f, CooldownRemaining - dt);
    }

    protected void SetSpellType(SpellType type)
    {
        spellType = type;
    }

    [Header("Channeling Scoring")]
    [Tooltip("Weights used to score this spell's channeling sequence.")]
    public float perfectWeight = 1f;
    public float goodWeight = 0.75f;
    public float missWeight = 0f;

    [Header("References")]
    public SpellcastingCoordinator spellcastingCoordinator;
    public PointTargetScript pointTarget;
    public ChannelingPercentageCounterScript percentageCounter;

    public event Action OnSpellResolved;
    public ChannelingGameCoordinator.ChannelingResult channelResult;

    protected void RaiseSpellResolved() => OnSpellResolved?.Invoke();

    public virtual void Start()
    {
        if (spellcastingCoordinator == null) spellcastingCoordinator = FindFirstObjectByType<SpellcastingCoordinator>();
        if (pointTarget == null && spellcastingCoordinator != null)
            pointTarget = spellcastingCoordinator.PointTarget;
        if (pointTarget == null) pointTarget = FindFirstObjectByType<PointTargetScript>();

        if (percentageCounter == null && spellcastingCoordinator != null)
            percentageCounter = spellcastingCoordinator.PercentageCounter;
        if (percentageCounter == null)
            percentageCounter = FindFirstObjectByType<ChannelingPercentageCounterScript>();
    }

    protected float ComputeChannelScore(ChannelingGameCoordinator.ChannelingResult result)
    {
        return ChannelingGameCoordinator.ComputeScore(
            result.perfects, result.goods, result.misses, result.total,
            perfectWeight, goodWeight, missWeight);
    }

    // Called when the player starts casting the spell by pressing E.
    public abstract void OnCastStart();

    // Called when the channeling minigame ends and the spell enters its casting state.
    public abstract void OnChannelComplete(ChannelingGameCoordinator.ChannelingResult result);

    // Called when the player confirms the spell target with the left mouse button.
    public abstract void OnSpellCast();

    // Called when the spell is cancelled by failure or by pressing E or Escape.
    public abstract void Cancel();
}