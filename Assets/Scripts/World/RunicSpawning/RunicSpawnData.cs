using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "RunicSpawnData", menuName = "Runic/Runic Spawn Data")]
public class RunicSpawnData : ScriptableObject
{
    [Header("Basic Settings")]
    [SerializeField] private RunicSpecies species;
    [SerializeField] private int model;
    [SerializeField] private string defaultNickname;
    [SerializeField] private int level = 1;

    [Header("Custom Stats")]
    [SerializeField] private bool customStats;
    [SerializeField] private Sprite customIcon;
    [SerializeField] private GameObject customModel;
    [SerializeField] private int customMaxHP;
    [SerializeField] private int customCurrentHP;
    [SerializeField] private int customAttack;
    [SerializeField] private int customDefense;
    [SerializeField] private int customMagic;
    [SerializeField] private int customMagicDefense;
    [SerializeField] private float customWeight;
    [SerializeField] private float customKnockbackResistance;
    [SerializeField] private float customSpeed;
    [SerializeField] private float customWalkSpeed;
    [SerializeField] private float customSprintSpeed;
    [SerializeField] private float customRecovery;
    [SerializeField] private float customSpecialRecovery;
    [SerializeField] private float customAggression;
    [SerializeField] private float customSpecialAggression;
    [SerializeField] private List<Skill> customBasicSkills;
    [SerializeField] private List<Skill> customSkills;
    [SerializeField] private List<Element> customElements;
    [SerializeField] private CombatStyle customCombatStyle = CombatStyle.FaceOn;

    // Bonuses or deductions added onto the runic's base stats, rather than replacing them. 
    [Header("Stat Modifiers")]
    [SerializeField] private bool statModifiers;
    [SerializeField] private int maxHPModifier = 0;
    [SerializeField] private int currentHPModifier = 0;
    [SerializeField] private int attackModifier = 0;
    [SerializeField] private int defenseModifier = 0;
    [SerializeField] private int magicModifier = 0;
    [SerializeField] private int magicDefenseModifier = 0;
    [SerializeField] private float weightModifier = 0f;
    [SerializeField] private float knockbackResistanceModifier = 0f;
    [SerializeField] private float speedModifier = 0f;
    [SerializeField] private float walkSpeedModifier = 0f;
    [SerializeField] private float sprintSpeedModifier = 0f;
    [SerializeField] private float recoveryModifier = 0f;
    [SerializeField] private float specialRecoveryModifier = 0f;
    [SerializeField] private float aggressionModifier = 0f;
    [SerializeField] private float specialAggressionModifier = 0f;
    [SerializeField] private List<Element> extraElements;

    [Header("Capture Settings")]
    [SerializeField] private bool capturable;
    [SerializeField] private bool customCaptureSettings;
    [SerializeField] private TargetMapAsset captureMap;
    [SerializeField] private float customTargetPerfectWeight = 1f;
    [SerializeField] private float customTargetGoodWeight = 0.5f;
    [SerializeField] private float customTargetMissWeight = 0f;
    [SerializeField] private bool customCCModifiers;
    [SerializeField] private float customCCModifier = 0f;
    [SerializeField] private float customCCMultiplier = 0f;
    [SerializeField] private float customPerfectBonus = 0f;
    [SerializeField] private float customPerfectMultiplier = 0f;
    [SerializeField] private float customGoodBonus = 0f;
    [SerializeField] private float customGoodMultiplier = 0f;
    [SerializeField] private float customMissBonus = 0f;
    [SerializeField] private float customMissMultiplier = 0f;

    // Bonuses or deductions for the runic's base capture chance stats. 
    // Added on top of the runic's base capture chance stats.
    [Header("Capture Modifiers")]
    [SerializeField] private bool captureModifiers;
    [SerializeField] private float targetPerfectWeightModifier = 0f;
    [SerializeField] private float targetGoodWeightModifier = 0f;
    [SerializeField] private float targetMissWeightModifier = 0f;
    [SerializeField] private float ccModifierModifier = 0f;
    [SerializeField] private float ccMultiplierModifier = 0f;
    [SerializeField] private float perfectBonusModifier = 0f;
    [SerializeField] private float perfectMultiplierModifier = 0f;
    [SerializeField] private float goodBonusModifier = 0f;
    [SerializeField] private float goodMultiplierModifier = 0f;
    [SerializeField] private float missBonusModifier = 0f;
    [SerializeField] private float missMultiplierModifier = 0f;

    public RunicSpecies Species => species;
    public int Model => model;
    public string DefaultNickname => defaultNickname;
    public int Level => level;
    public bool CustomStats => customStats;
    public Sprite CustomIcon => customIcon;
    public GameObject CustomModel => customModel;
    public int CustomMaxHP => customMaxHP;
    public int CustomCurrentHP => customCurrentHP;
    public int CustomAttack => customAttack;
    public int CustomDefense => customDefense;
    public int CustomMagic => customMagic;
    public int CustomMagicDefense => customMagicDefense;
    public float CustomWeight => customWeight;
    public float CustomKnockbackResistance => customKnockbackResistance;
    public float CustomSpeed => customSpeed;
    public float CustomWalkSpeed => customWalkSpeed;
    public float CustomSprintSpeed => customSprintSpeed;
    public float CustomRecovery => customRecovery;
    public float CustomSpecialRecovery => customSpecialRecovery;
    public float CustomAggression => customAggression;
    public float CustomSpecialAggression => customSpecialAggression;
    public List<Skill> CustomBasicSkills => customBasicSkills;
    public List<Skill> CustomSkills => customSkills;
    public List<Element> CustomElements => customElements;
    public CombatStyle CustomCombatStyle => customCombatStyle;
    public bool StatModifiers => statModifiers;
    public int MaxHPModifier => maxHPModifier;
    public int CurrentHPModifier => currentHPModifier;
    public int AttackModifier => attackModifier;
    public int DefenseModifier => defenseModifier;
    public int MagicModifier => magicModifier;
    public int MagicDefenseModifier => magicDefenseModifier;
    public float WeightModifier => weightModifier;
    public float KnockbackResistanceModifier => knockbackResistanceModifier;
    public float SpeedModifier => speedModifier;
    public float WalkSpeedModifier => walkSpeedModifier;
    public float SprintSpeedModifier => sprintSpeedModifier;
    public float RecoveryModifier => recoveryModifier;
    public float SpecialRecoveryModifier => specialRecoveryModifier;
    public float AggressionModifier => aggressionModifier;
    public float SpecialAggressionModifier => specialAggressionModifier;
    public List<Element> ExtraElements => extraElements;
    public bool Capturable => capturable;
    public bool CustomCaptureSettings => customCaptureSettings;
    public TargetMapAsset CaptureMap => captureMap;
    public float CustomTargetPerfectWeight => customTargetPerfectWeight;
    public float CustomTargetGoodWeight => customTargetGoodWeight;
    public float CustomTargetMissWeight => customTargetMissWeight;
    public bool CustomCCModifiers => customCCModifiers;
    public float CustomCCModifier => customCCModifier;
    public float CustomCCMultiplier => customCCMultiplier;
    public float CustomPerfectBonus => customPerfectBonus;
    public float CustomPerfectMultiplier => customPerfectMultiplier;
    public float CustomGoodBonus => customGoodBonus;
    public float CustomGoodMultiplier => customGoodMultiplier;
    public float CustomMissBonus => customMissBonus;
    public float CustomMissMultiplier => customMissMultiplier;
    public bool CaptureModifiers => captureModifiers;
    public float TargetPerfectWeightModifier => targetPerfectWeightModifier;
    public float TargetGoodWeightModifier => targetGoodWeightModifier;
    public float TargetMissWeightModifier => targetMissWeightModifier;
    public float CCModifierModifier => ccModifierModifier;
    public float CCMultiplierModifier => ccMultiplierModifier;
    public float PerfectBonusModifier => perfectBonusModifier;
    public float PerfectMultiplierModifier => perfectMultiplierModifier;
    public float GoodBonusModifier => goodBonusModifier;
    public float GoodMultiplierModifier => goodMultiplierModifier;
    public float MissBonusModifier => missBonusModifier;
    public float MissMultiplierModifier => missMultiplierModifier;
}
