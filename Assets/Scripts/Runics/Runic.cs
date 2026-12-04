using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;

public enum RunicState { Wild, Tamed, Dead }

public enum BehaviorState { 
    Idle, 
    Wandering,
    Investigating,
    Eating,
    Scouting, 
    Patrolling, 
    Following, 
    CommandedMove, 
    CommandedAttack, 
    Threatening, 
    Fleeing, 
    Hunting, 
    Fighting 
}

public enum WildNature { 
    Neutral, 
    Fearful, 
    FearfulFriendly, 
    FearfulNeutral, 
    FearfulProtective, 
    FearfulNeutralProtective, 
    FearfulFriendlyProtective, 
    Friendly, 
    Territorial, 
    Hostile 
}

public enum CombatStyle { Skittish, Ranger, FaceOn, Brutish, Regal }
public enum CommandedMoveMode { Stand, Scout, Patrol }
public enum CombatMode { Passive, Escort, Aggressive }

public enum RunicEventType
{
    OnDeath,
    OnCapture,
    OnCaptureDeath,
    OnDamage,
    OnDetection
}

public class Runic : MonoBehaviour
{
    [Header("Tame State")]
    [SerializeField] private RunicState tameState = RunicState.Wild;

    [Header("Species Template")]
    [SerializeField] private RunicSpecies species;

    [Header("Visuals")]
    [SerializeField] private Sprite runicIcon;
    [SerializeField] private GameObject runicModel;
    [SerializeField] private int modelIndex;

    [Header("Runtime Stats")]
    [SerializeField] private string runicInstanceId;
    [SerializeField] private string nickname;
    [SerializeField] private int level = 1;
    [SerializeField] private int experience;
    [SerializeField] private int maxHP = 10;
    [SerializeField] private int currentHP = 10;
    [SerializeField] private int attack = 1;
    [SerializeField] private int defense = 1;
    [SerializeField] private int magic = 1;
    [SerializeField] private int magicDefense = 1;
    [SerializeField] private float weight = 1;
    [SerializeField] private float knockbackResistance;
    [SerializeField, Range(0f, 1f)] private float knockbackUpwardBias = 0.75f;
    [SerializeField] private float speed = 4;
    [SerializeField] private float walkSpeed = 2;
    [SerializeField] private float sprintSpeed = 6;
    [SerializeField] private List<Element> elements;
    [SerializeField] private List<Skill> basicSkills;
    [SerializeField] private List<Skill> skills;

    // for when models are manually placed onto the scene without something external to call stat initialization 
    [SerializeField] private bool applySpeciesStatsStart;

    [Header("Unique Features (Doesn't Rely On Species)")]
    [SerializeField] private string uniqueSpritePath;
    [SerializeField] private string uniqueModelAssetPath;

    [Header("Capture Settings (Wild Only)")]
    [SerializeField] private bool capturable = true;
    [SerializeField] private TargetMapAsset captureMap;
    [SerializeField] private float targetPerfectWeight = 2;
    [SerializeField] private float targetGoodWeight = 1;
    [SerializeField] private float targetMissWeight = 0;
    [Tooltip("External additive capture-chance modifier for difficulty, items, or situational effects. Adds to the base capture chance.")]
    [SerializeField] private float CCModifier = 0;
    [Tooltip("External multiplicative capture-chance modifier for difficulty, items, or situational effects. Adds to a multiplier of 1")]
    [SerializeField] private float CCMultiplier = 0;

    [Header("Capture Bonuses")]
    [SerializeField] private float perfectBonus = 0;
    [SerializeField] private float perfectMultiplier = 0;
    [SerializeField] private float goodBonus = 0;
    [SerializeField] private float goodMultiplier = 0;
    [SerializeField] private float missBonus = 0;
    [SerializeField] private float missMultiplier = 0;

    [Header("Behavior")]
    [SerializeField] private bool frozen;
    [SerializeField] private WildNature nature = WildNature.Neutral;
    [SerializeField] private BehaviorState actState = BehaviorState.Idle;
    [SerializeField] private CommandedMoveMode commandedMovementMode = CommandedMoveMode.Stand;
    [SerializeField] private CombatMode combatCommand = CombatMode.Escort; 
    
    [Header("Chains")]
    [SerializeField] private GameObject captureChainsPrefab;
    private List<GameObject> activeChains = new List<GameObject>();
    [SerializeField] private float chainYAngleMinVariance = 60f;
    [SerializeField] private float chainYAngleMaxVariance = 60f;
    [SerializeField] private float chainMinZAngle = 20f;
    [SerializeField] private float chainMaxZAngle = 95f;
    [SerializeField] private int minChainNumber = 6;
    [SerializeField] private int maxChainNumber = 8;
    [SerializeField] private float chainSpawnInterval = 0f;

    [Header("Other VFX")]
    [SerializeField] private GameObject damagePopupPrefab;

    [Header("SFX")]
    [SerializeField] private AudioClip damageSFX;
    [SerializeField] private AudioClip deathSFX;
    [SerializeField] private AudioClip attackSFX;
    [SerializeField] private AudioClip captureSFX;
    [SerializeField] private AudioClip chainSFX;
    [SerializeField] private AudioClip unchainSFX;
    [SerializeField] private float sfxVolume = 0.8f;

    public AudioClip AttackSFX => attackSFX;
    public AudioClip DamageSFX => damageSFX;
    public AudioClip DeathSFX => deathSFX;
    public AudioClip CaptureSFX => captureSFX;
    public AudioClip ChainSFX => chainSFX;
    public AudioClip UnchainSFX => unchainSFX;

    [Header("Sizes")]
    [SerializeField] private float width = 1f;
    [SerializeField] private float height = 1f;

    public float Width => width;
    public float Height => height;

    [Header("References")]
    [SerializeField] private PointTargetScript pointer;
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private RunicDatabase runicDatabase;
    [SerializeField] private HPBar hpBar;
    private RunicCombat combat;
    private RunicMovement movement;
    private RunicWildAI runicWildAI;
    private Rigidbody rb;
    private AudioSource audioSource;
    
    [Header("Combat Behavior")]
    [SerializeField] private CombatStyle combatStyle;
    [SerializeField] private float recovery = 2;
    [SerializeField] private float specialRecovery = 10;
    [SerializeField] private float aggression = 0.5f;
    [SerializeField] private float specialAggression = 0.2f;
    [SerializeField] private float iframes = 0.2f;
    [SerializeField] private float invencibilityTime;

    [Header("Relations")]
    [SerializeField] private List<Runic> allies = new List<Runic>();
    [SerializeField] private List<Runic> engagedEnemies = new List<Runic>();
    [SerializeField] private List<Runic> threats = new List<Runic>();

    [Header("Events")]
    [SerializeField] private List<UnityEvent> onDeathEvents = new List<UnityEvent>();
    [SerializeField] private List<UnityEvent> onCaptureEvents = new List<UnityEvent>();
    [SerializeField] private List<UnityEvent> onCaptureDeathEvents = new List<UnityEvent>();
    [SerializeField] private List<UnityEvent> onDamageEvents = new List<UnityEvent>();
    [SerializeField] private List<UnityEvent> onDetectionEvents = new List<UnityEvent>();

    private bool chained;

    private bool movementPauseApplied;

    public bool PlayerChanneling => PlayerController.Instance != null && PlayerController.Instance.CastingState == CastState.Channeling;
    public bool Chained => chained;
    public bool IsPaused => frozen || PlayerChanneling || chained;

    public RunicState TameState => tameState;
    public WildNature Nature => nature;
    public BehaviorState ActState => actState;
    public CommandedMoveMode CommandedMovementMode => commandedMovementMode;
    public CombatMode CombatCommand => combatCommand;
    public RunicSpecies Species => species;
    public string RunicInstanceId => runicInstanceId;
    public Sprite RunicIcon => runicIcon;
    public GameObject RunicModel => runicModel;
    public HPBar HealthBar => hpBar;
    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;
    public int Attack => attack;
    public int Defense => defense;
    public int Magic => magic;
    public int MagicDefense => magicDefense;
    public float Weight => weight;
    public float KnockbackResistance => knockbackResistance;
    public float Speed => speed;
    public float WalkSpeed => walkSpeed;
    public float SprintSpeed => sprintSpeed;
    public float Recovery => recovery;
    public float SpecialRecovery => specialRecovery;
    public float Aggression => aggression;
    public float SpecialAggression => specialAggression;
    public bool Capturable => capturable;
    public TargetMapAsset CaptureMap => captureMap;
    public float TargetPerfectWeight => targetPerfectWeight;
    public float TargetGoodWeight => targetGoodWeight;
    public float TargetMissWeight => targetMissWeight;
    public float CaptureChanceModifier => CCModifier;
    public float CaptureChanceMultiplier => CCMultiplier;
    public float PerfectBonus => perfectBonus;
    public float PerfectMultiplier => perfectMultiplier;
    public float GoodBonus => goodBonus;
    public float GoodMultiplier => goodMultiplier;
    public float MissBonus => missBonus;
    public float MissMultiplier => missMultiplier;
    public bool IsFrozen => frozen;
    public RunicDatabase RunicDatabase => runicDatabase;
    public PointTargetScript Pointer => pointer;
    public PlayerInteraction PlayerInteraction => playerInteraction;
    public List<Skill> BasicSkills => basicSkills;
    public List<Skill> Skills => skills;
    public float InvencibilityTime => invencibilityTime;
    public List<Runic> Allies => allies;
    public List<Runic> EngagedEnemies => engagedEnemies;
    public List<Runic> Threats => threats;
    public RunicCombat Combat => combat;
    public RunicMovement Movement => movement;
    public Rigidbody Rb => rb;
    public List<Element> Elements => elements;
    public AudioSource AudioSource => audioSource;
    public float SFXVolume => sfxVolume;

    public void PruneDestroyedRelations()
    {
        allies?.RemoveAll(ally => ally == null);
        engagedEnemies?.RemoveAll(enemy => enemy == null);
        threats?.RemoveAll(threat => threat == null);
    }

    public void SetRunicDatabase(RunicDatabase database)
    {
        runicDatabase = database;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        combat = GetComponent<RunicCombat>();
        
        movement = GetComponent<RunicMovement>();
        
        runicWildAI = GetComponent<RunicWildAI>();

        audioSource = GetComponent<AudioSource>();

        if (pointer == null) pointer = FindFirstObjectByType<PointTargetScript>();

        if (runicDatabase == null) runicDatabase = FindFirstObjectByType<RunicDatabase>();

        if (hpBar == null) hpBar = GetComponentInChildren<HPBar>();

        if (applySpeciesStatsStart && species != null)
            ApplySpeciesStats();

        combat.SetCombatStyle(combatStyle);
    }

    void Start()
    {
        if (tameState == RunicState.Tamed)
        {
            capturable = false;
            actState = BehaviorState.Following;
        }

        if (rb != null)
            rb.mass = weight;

        RefreshMovementPause();
    }

    void Update()
    {
        RefreshMovementPause();
        if (IsPaused)
            return;

        if (invencibilityTime > 0)
            invencibilityTime -= Time.deltaTime;

        if (tameState == RunicState.Tamed)
        {
            if (PlayerController.Instance.CommandedTarget != null)
                actState = BehaviorState.CommandedAttack;
            else if (pointer.FollowPoint)
                actState = BehaviorState.CommandedMove;
            else actState = BehaviorState.Following;
        }

    }

    private void RefreshMovementPause()
    {
        bool shouldPauseMovement = IsPaused;
        if (movementPauseApplied == shouldPauseMovement)
            return;

        movementPauseApplied = shouldPauseMovement;
        movement?.SetPaused(shouldPauseMovement);
        combat?.SetPaused(shouldPauseMovement);
    }

    // Initializes creature state from a save file entry
    public void InitializeFromData(RunicSaveData data)
    {
        runicInstanceId = data.runicInstanceId;
        species = runicDatabase != null ? runicDatabase.GetSpeciesById(data.speciesId) : null;
        if (species == null)
        {
            Debug.LogError($"Could not load Runic species with ID '{data.speciesId}'.", this);
            return;
        }

        nickname = string.IsNullOrEmpty(data.nickname) ? species.SpeciesName : data.nickname;
        runicIcon = data.runtimeIcon != null 
        ? data.runtimeIcon : species.SpeciesIcon;
        modelIndex = species.SpeciesModels != null && species.SpeciesModels.Count > 0
            ? Mathf.Clamp(data.modelIndex, 0, species.SpeciesModels.Count - 1)
            : 0;
        runicModel = data.runtimeModel != null
            ? data.runtimeModel
            : species.SpeciesModels != null && species.SpeciesModels.Count > 0
            ? species.SpeciesModels[modelIndex]
            : null;
        width = data.width;
        height = data.height;
        level = data.level;
        experience = data.experience;
        currentHP = data.currentHP;
        maxHP = data.maxHP;
        attack = data.attack;
        defense = data.defense;
        weight = data.weight;
        knockbackResistance = data.knockbackResistance;
        speed = data.speed;
        walkSpeed = data.walkSpeed;
        sprintSpeed = data.sprintSpeed;
        magic = data.magic;
        magicDefense = data.magicDefense;
        recovery = data.recovery;
        specialRecovery = data.specialRecovery;
        aggression = data.aggression;
        specialAggression = data.specialAggression;
        basicSkills = runicDatabase.GetSkillsByIds(data.learnedBasicSkillIds);
        skills = runicDatabase.GetSkillsByIds(data.learnedSkillIds);
        elements = runicDatabase.GetElementsByIds(data.elementIds);
        combatStyle = data.combatStyle;
        
        tameState = RunicState.Tamed;
        
        if (rb != null)
            rb.mass = weight;
    }

    public RunicSaveData ExportToSaveData()
    {
        List<string> elemIds = new List<string>();
        if (elements != null)
        {
            foreach (var elem in elements)
            {
                if (elem != null) elemIds.Add(elem.ElementId);
            }
        }

        List<string> bSkillIds = new List<string>();
        if (basicSkills != null)
        {
            foreach (var skill in basicSkills)
            {
                if (skill != null) bSkillIds.Add(skill.SkillId);
            }
        }

        List<string> sIds = new List<string>();
        if (skills != null)
        {
            foreach (var skill in skills)
            {
                if (skill != null) sIds.Add(skill.SkillId);
            }
        }

        return new RunicSaveData
        {
            runicInstanceId = System.Guid.NewGuid().ToString(),
            speciesId = species != null ? species.SpeciesId : "",
            nickname = string.IsNullOrEmpty(nickname) && species != null ? species.SpeciesName : nickname,
            runtimeIcon = runicIcon,
            runtimeModel = runicModel,
            modelIndex = species != null && species.SpeciesModels != null
                ? Mathf.Max(0, species.SpeciesModels.IndexOf(runicModel))
                : 0,
            width = width,
            height = height,
            level = level,
            experience = experience,
            currentHP = currentHP,
            maxHP = maxHP,
            attack = attack,
            defense = defense,
            weight = weight,
            knockbackResistance = knockbackResistance,
            speed = speed,
            walkSpeed = walkSpeed,
            sprintSpeed = sprintSpeed,
            magic = magic,
            magicDefense = magicDefense,
            recovery = recovery,
            specialRecovery = SpecialRecovery,
            aggression = aggression,
            specialAggression = specialAggression,
            elementIds = elemIds,
            learnedBasicSkillIds = bSkillIds,
            learnedSkillIds = sIds,
            combatStyle = combatStyle
        };
    }

    public void ApplySpeciesStats()
    {
        if (species != null)
        {
            runicInstanceId = string.IsNullOrEmpty(runicInstanceId) ? System.Guid.NewGuid().ToString() : runicInstanceId;
            nickname = string.IsNullOrEmpty(nickname) ? species.SpeciesName : nickname;
            runicIcon = runicIcon == null && species.SpeciesIcon != null
                ? species.SpeciesIcon : runicIcon;
            width = species.Width;
            height = species.Height;
            level = level == 0 ? 1 : level;
            currentHP = species.BaseHP;
            maxHP = species.BaseHP;
            attack = species.BaseAttack;
            defense = species.BaseDefense;

            weight = species.BaseWeight;

            if (rb != null)
                rb.mass = weight;

            knockbackResistance = species.BaseKnockbackResistance;
            speed = species.BaseSpeed;
            walkSpeed = species.BaseWalkSpeed;
            sprintSpeed = species.BaseSprintSpeed;
            magic = species.BaseMagic;
            magicDefense = species.BaseMagicDefense;
            recovery = species.Recovery;
            specialRecovery = species.SpecialRecovery;
            aggression = species.Aggression;
            specialAggression = species.Specialaggression;
            basicSkills = species.BasicSkills != null
                ? new List<Skill>(species.BasicSkills)
                : null;
            skills = species.Skills != null
                ? new List<Skill>(species.Skills)
                : null;
            elements = species.Elements;

            combatStyle = species.DefaultCombatStyle;
            combat.SetCombatStyle(combatStyle);

            nature = species.DefaultNature;
        }
    }

    public void ApplySpeciesStats(RunicSpecies species)
    {
        this.species = species;
        ApplySpeciesStats();
    }

    public void Capture()
    {
        if (captureSFX != null)
            AudioSource.PlayClipAtPoint(captureSFX, transform.position, SettingsManager.ScaleSfxVolume(sfxVolume));

        if (tameState != RunicState.Wild) return;

        RunicSaveData capturedData = ExportToSaveData();

        if (RunicStorageManager.Instance != null)
            RunicStorageManager.Instance.AddCapturedRunic(capturedData);
        else
            Debug.LogError("Runic.Capture: RunicStorageManager não encontrado na cena.", this);

        OnCapture();
        OnCaptureDeath();

        Destroy(gameObject);
    }

    public void Chain()
    {
        if (chainSFX != null && audioSource != null)
            audioSource.PlayOneShot(chainSFX, SettingsManager.ScaleSfxVolume(sfxVolume));

        chained = true;
        RefreshMovementPause();
        int instances = Random.Range(minChainNumber, maxChainNumber+1);
        float YAxis = Random.Range(transform.rotation.eulerAngles.y + chainYAngleMinVariance,
                                    transform.rotation.eulerAngles.y + chainYAngleMaxVariance);

        for (int i = 0; i < instances; i++)
        {
            float ZAxis = Random.Range(chainMinZAngle, chainMaxZAngle);
            Quaternion chainRotation = Quaternion.Euler(0, YAxis, ZAxis);

            GameObject chain = Instantiate(captureChainsPrefab, transform.position, chainRotation);
            activeChains.Add(chain);

            YAxis = Random.Range(YAxis + chainYAngleMinVariance, YAxis + chainYAngleMaxVariance);
        }
    }

    public void Unchain()
    {
        if (unchainSFX != null && audioSource != null)
            audioSource.PlayOneShot(unchainSFX, SettingsManager.ScaleSfxVolume(sfxVolume));

        chained = false;
        RefreshMovementPause();

        foreach (GameObject chain in activeChains)
        {
            if (chain != null)
                Destroy(chain);
        }

        activeChains.Clear();

        if ((!IsFriendly() && !IsFearful()) || IsProtective())
        {
            actState = BehaviorState.Fighting;
            runicWildAI.SetFightPlayer(true);
            hpBar.UpdateBarColor();
        }
        else if (IsFearful())
        {
            actState = BehaviorState.Fleeing;
            runicWildAI.SetFleePlayer(true);
            hpBar.UpdateBarColor();
        }
    }

    public void SetCapturable(bool capture)
    {
        capturable = capture;
    }

    public void SetCaptureSettings(
        TargetMapAsset map,
        float perfectWeight,
        float goodWeight,
        float missWeight)
    {
        captureMap = map;
        targetPerfectWeight = perfectWeight;
        targetGoodWeight = goodWeight;
        targetMissWeight = missWeight;
    }

    public void SetCaptureChanceAndResultModifiers(
        float captureChanceModifier,
        float captureChanceMultiplier,
        float perfectBonus,
        float perfectMultiplier,
        float goodBonus,
        float goodMultiplier,
        float missBonus,
        float missMultiplier)
    {
        CCModifier = captureChanceModifier;
        CCMultiplier = captureChanceMultiplier;
        this.perfectBonus = perfectBonus;
        this.perfectMultiplier = perfectMultiplier;
        this.goodBonus = goodBonus;
        this.goodMultiplier = goodMultiplier;
        this.missBonus = missBonus;
        this.missMultiplier = missMultiplier;
    }

    public void AddCaptureModifiers(
        float perfectWeight,
        float goodWeight,
        float missWeight,
        float captureChanceModifier,
        float captureChanceMultiplier,
        float perfectBonus,
        float perfectMultiplier,
        float goodBonus,
        float goodMultiplier,
        float missBonus,
        float missMultiplier)
    {
        targetPerfectWeight += perfectWeight;
        targetGoodWeight += goodWeight;
        targetMissWeight += missWeight;
        CCModifier += captureChanceModifier;
        CCMultiplier += captureChanceMultiplier;
        this.perfectBonus += perfectBonus;
        this.perfectMultiplier += perfectMultiplier;
        this.goodBonus += goodBonus;
        this.goodMultiplier += goodMultiplier;
        this.missBonus += missBonus;
        this.missMultiplier += missMultiplier;
    }

    public void Dodge()
    {
        invencibilityTime = iframes;
    }

    public void TakeDamage(int damage, Runic attacker = null, bool playerAttacker = false, 
        Transform ambientSource = null, Color damageColor = default(Color), float damageScale = 1)
    {
        if (frozen) return;

        currentHP -= damage;
        Debug.Log(gameObject + " has taken " + damage + " damage.");

        if (damageSFX != null)
            AudioSource.PlayClipAtPoint(damageSFX, transform.position, SettingsManager.ScaleSfxVolume(sfxVolume));

        OnDamage();

        // damage popup
        GameObject popup = Instantiate(damagePopupPrefab, 
            transform.position + Vector3.up * 2f, Quaternion.identity);
        Color popupColor = damageColor.a > 0f ? damageColor : Color.white;
        popup.GetComponent<DamagePopup>().Setup(damage.ToString(), popupColor, damageScale);

        if (tameState == RunicState.Tamed && RunicStorageManager.Instance != null)
            RunicStorageManager.Instance.UpdateRunicInBox(this);

        if (currentHP <= 0)
        {
            if (currentHP < 0)
                currentHP = 0;
            
            Die();
            return;
        }

        // Ambient damage
        if (attacker == null && !playerAttacker)
        {
            actState = BehaviorState.Fleeing;
            if (runicWildAI != null)
                runicWildAI.SetEnvironmentalThreat(ambientSource);

            hpBar.UpdateBarColor();
            return;
        }

        // If the attacker is the player
        if (playerAttacker)
        {
            actState = BehaviorState.Fighting;
            runicWildAI.SetFightPlayer(true);
            hpBar.UpdateBarColor();
            return;
        }

        bool isSameSpecies = attacker != null && attacker.Species == species;
        bool isPredator = CheckAttackerRelation(attacker) && !isSameSpecies;

        if (!IsFearful() && !isPredator)
        {
            actState = BehaviorState.Fighting;
            if (!engagedEnemies.Contains(attacker))
                engagedEnemies.Add(attacker);
                
            if (attacker.TameState == RunicState.Tamed)
                runicWildAI.SetFightPlayer(true);
            hpBar.UpdateBarColor();
        }
        else 
        {
            actState = BehaviorState.Fleeing;
            threats.Add(attacker);
        }
    }

    public void Heal(int amount)
    {
        if (currentHP <= 0)
            return;

        currentHP += amount;
        if (currentHP > maxHP)
            currentHP = maxHP;

        GameObject popup = Instantiate(damagePopupPrefab, 
            transform.position + Vector3.up * 2f, Quaternion.identity);
        string popupText = currentHP == maxHP ? "MAX" : amount.ToString();
        popup.GetComponent<DamagePopup>().Setup(popupText, Color.green, 1f);

        Debug.Log(gameObject + " has been healed by " + amount + " points.");
    }

    public void RestoreHP()
    {
        currentHP = maxHP;
        Debug.Log(gameObject + " has been fully healed.");

        GameObject popup = Instantiate(damagePopupPrefab, 
            transform.position + Vector3.up * 2f, Quaternion.identity);
        popup.GetComponent<DamagePopup>().Setup("MAX", Color.green, 1f);
    }

    public int CalculateDamage(Skill skill, Runic attacker, float totalPower)
    {
        return CalculateDamage(totalPower, DamageProfile.FromSkill(skill, attacker));
    }

    public int CalculateDamage(float totalPower, DamageProfile profile)
    {
        return DamageCalculator.Calculate(totalPower, profile, defense, magicDefense, elements);
    }

    public float GetKeyStatValue(SkillKeyStat keyStat) => keyStat switch
    {
        SkillKeyStat.Attack => attack,
        SkillKeyStat.Magic => magic,
        SkillKeyStat.Defense => defense,
        SkillKeyStat.MagicDefense => magicDefense,
        SkillKeyStat.Hp => currentHP,
        SkillKeyStat.Speed => speed,
        _ => 100f
    };

    public bool IsFearful()
    {
        return nature == WildNature.Fearful || nature == WildNature.FearfulFriendly
            || nature == WildNature.FearfulNeutral || nature == WildNature.FearfulProtective
            || nature == WildNature.FearfulNeutralProtective 
            || nature == WildNature.FearfulFriendlyProtective;
    }

    public bool IsProtective()
    {
        return nature == WildNature.FearfulProtective 
            || nature == WildNature.FearfulNeutralProtective 
            || nature == WildNature.FearfulFriendlyProtective;
    }

    public bool IsFriendly()
    {
        return nature == WildNature.Friendly 
            || nature == WildNature.FearfulFriendly 
            || nature == WildNature.FearfulFriendlyProtective;
    }

    public bool IsTamed()
    {
        return tameState == RunicState.Tamed;
    }

    bool CheckAttackerRelation(Runic attacker)
    {
        if (runicDatabase == null || attacker.species == null || species == null)
            return false;

        return runicDatabase.TryGetRelation(
            attacker.species,
            species,
            out SpeciesRelation relation)
            && relation == SpeciesRelation.Predator;
    }

    public void ApplyKnockback(Runic attacker, float knockbackValue)
    {
        if (frozen)
        {
            Debug.Log("Knockback negated by frozen runic.");
            return;
        }
        
        if (attacker == null || movement == null || knockbackValue <= 0f)
            return;

        Vector3 away = transform.position - attacker.transform.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.001f)
        {
            away = attacker.transform.forward;
            away.y = 0f;
        }

        if (away.sqrMagnitude < 0.001f)
            away = Vector3.forward;

        away.Normalize();

        Vector3 direction = (away + Vector3.up * Mathf.Max(0f, knockbackUpwardBias)).normalized;
        float resistance = Mathf.Clamp01(knockbackResistance / 100f);
        float weightFactor = attacker.Weight / Mathf.Max(attacker.Weight + Weight, 0.01f);
        float impulse = knockbackValue * weightFactor * (1f - resistance);

        Debug.Log("Knockback applied: " + impulse);

        if (impulse > 0f)
            movement.ApplyKnockback(direction * impulse);
    }

    public void SetBehaviorState(BehaviorState state)
    {
        actState = state;
        hpBar.UpdateBarColor();
    }

    public void AddThreat(Runic threat){
        if (!threats.Contains(threat))
        threats.Add(threat);
    }
    
    public void AddEnemy(Runic enemy){
        if (!engagedEnemies.Contains(enemy))
        engagedEnemies.Add(enemy);
    }

    public void AddAlly(Runic ally)
    {
        if (!allies.Contains(ally))
        {
            allies.Add(ally);
        }
    }

    public void Die()
    {
        Debug.Log(gameObject + " has died");

        if (PlayerController.Instance.CommandedTarget == this)
            PlayerController.Instance.SetCommandedTarget(null);

        if (PlayerController.Instance != null && PlayerController.Instance.RunicUI != null && tameState == RunicState.Tamed)
        {
            PlayerController.Instance.RunicUI.SetRunic(null);
            PlayerController.Instance.RunicUI.gameObject.SetActive(false);
        }

        OnDeath();
        OnCaptureDeath();

        if (deathSFX != null)
            AudioSource.PlayClipAtPoint(deathSFX, transform.position, SettingsManager.ScaleSfxVolume(sfxVolume));

        // handle death logic (e.g., play animation, drop loot, etc.)
        Destroy(gameObject);
    }

    public void SetFreeze(bool state)
    {
        frozen = state;
        RefreshMovementPause();
    }

    public void ResetSkillCooldowns()
    {
        combat.ResetSkillCooldowns();
    }

    void OnDeath()
    {
        foreach (UnityEvent callback in onDeathEvents)
        {
            callback.Invoke();
        }
    }

    void OnCapture()
    {
        foreach (UnityEvent callback in onCaptureEvents)
        {
            callback.Invoke();
        }
    }

    void OnCaptureDeath()
    {
        foreach (UnityEvent callback in onCaptureDeathEvents)
        {
            callback.Invoke();
        }
    }

    void OnDamage()
    {
        foreach (UnityEvent callback in onDamageEvents)
        {
            callback.Invoke();
        }
    }

    public void OnDetection()
    {
        foreach (UnityEvent callback in onDetectionEvents)
        {
            callback.Invoke();
        }
    }

    public void AddEvent(RunicEventType eventType, UnityEvent callback)
    {
        if (callback != null)
        {
            switch (eventType)
            {
                case RunicEventType.OnDeath:
                    onDeathEvents.Add(callback);
                    break;

                case RunicEventType.OnCapture:
                    onCaptureEvents.Add(callback);
                    break;
                
                case RunicEventType.OnCaptureDeath:
                    onCaptureDeathEvents.Add(callback);
                    break;

                case RunicEventType.OnDamage:
                    onDamageEvents.Add(callback);
                    break;

                case RunicEventType.OnDetection:
                    onDetectionEvents.Add(callback);
                    break;
            }
        }
    }

    public void SetVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }

    public void SetNickname(string newNickname)
    {
        nickname = newNickname;
    }
}