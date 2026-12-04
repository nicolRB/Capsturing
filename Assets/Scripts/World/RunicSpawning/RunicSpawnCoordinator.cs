using UnityEngine;
using System.Collections.Generic;

public class RunicSpawnCoordinator : MonoBehaviour
{
    [SerializeField] private RunicDatabase runicDatabase;
    public static RunicSpawnCoordinator Instance { get; private set; }
    private Dictionary<string, int> spawnCounts = new Dictionary<string, int>();

    void Awake()
    {
        // Singleton pattern implementation
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public Runic SpawnRunic(RunicSaveData data, Vector3 pos, Quaternion rotation, 
        bool capturable = true, BehaviorState startingState = BehaviorState.Idle)
    {
        GameObject body = data.runtimeModel != null 
            ? data.runtimeModel : runicDatabase
            .GetSpeciesById(data.speciesId).SpeciesModels[data.modelIndex];

        Runic spawnedRunic = Instantiate(body, pos, rotation).GetComponent<Runic>();
        spawnedRunic.InitializeFromData(data);
        spawnedRunic.SetCapturable(capturable);
        spawnedRunic.SetBehaviorState(startingState);

        return spawnedRunic;
    }

    public Runic SpawnRunic(
        RunicSpawnData data,
        Vector3 pos,
        Quaternion rotation,
        BehaviorState startingState = BehaviorState.Idle)
    {
        if (data == null || data.Species == null)
        {
            Debug.LogError("RunicSpawnCoordinator: RunicSpawnData and its species must be assigned.", this);
            return null;
        }

        Runic spawnedRunic;
        if (data.CustomStats)
        {
            spawnedRunic = SpawnRunic(
                data.Species,
                data.Level,
                data.DefaultNickname,
                data.Model,
                data.CustomModel,
                data.CustomIcon,
                data.CustomMaxHP,
                data.CustomCurrentHP,
                data.CustomAttack,
                data.CustomDefense,
                data.CustomMagic,
                data.CustomMagicDefense,
                data.CustomWeight,
                data.CustomKnockbackResistance,
                data.CustomSpeed,
                data.CustomWalkSpeed,
                data.CustomSprintSpeed,
                data.CustomRecovery,
                data.CustomSpecialRecovery,
                data.CustomAggression,
                data.CustomSpecialAggression,
                data.CustomBasicSkills,
                data.CustomSkills,
                data.CustomCombatStyle,
                pos,
                rotation,
                data.Capturable,
                startingState);
        }
        else
        {
            spawnedRunic = SpawnRunic(
                data.Species,
                data.Level,
                pos,
                rotation,
                data.Model,
                data.Capturable,
                startingState);
        }

        if (spawnedRunic == null)
            return null;

        if (data.CustomCaptureSettings)
        {
            spawnedRunic.SetCaptureSettings(
                data.CaptureMap,
                data.CustomTargetPerfectWeight,
                data.CustomTargetGoodWeight,
                data.CustomTargetMissWeight);
        }

        if (data.CustomCCModifiers)
        {
            spawnedRunic.SetCaptureChanceAndResultModifiers(
                data.CustomCCModifier,
                data.CustomCCMultiplier,
                data.CustomPerfectBonus,
                data.CustomPerfectMultiplier,
                data.CustomGoodBonus,
                data.CustomGoodMultiplier,
                data.CustomMissBonus,
                data.CustomMissMultiplier);
        }

        if (data.CaptureModifiers)
        {
            spawnedRunic.AddCaptureModifiers(
                data.TargetPerfectWeightModifier,
                data.TargetGoodWeightModifier,
                data.TargetMissWeightModifier,
                data.CCModifierModifier,
                data.CCMultiplierModifier,
                data.PerfectBonusModifier,
                data.PerfectMultiplierModifier,
                data.GoodBonusModifier,
                data.GoodMultiplierModifier,
                data.MissBonusModifier,
                data.MissMultiplierModifier);
        }

        return spawnedRunic;
    }
    
    public Runic SpawnRunic(
        RunicSpecies species, 
        int level, 
        string nickname, 
        int model,
        GameObject customModel,
        Sprite customIcon,
        int maxHP,
        int currentHP,
        int attack,
        int defense,
        int magic,
        int magicDefense,
        float weight,
        float knockBackResistance,
        float speed,
        float walkSpeed,
        float sprintSpeed,
        float recovery,
        float specialRecovery,
        float aggression,
        float specialAggression,
        List<Skill> basicSkills,
        List<Skill> skills,
        CombatStyle combatStyle,
        Vector3 pos,
        Quaternion rotation, 
        bool capturable = true,
        BehaviorState startingState = BehaviorState.Idle
    )
    {
        RunicSaveData data = BuildSaveData
        (
            species,
            level,
            nickname,
            model,
            customModel,
            customIcon,
            maxHP,
            currentHP,
            attack,
            defense,
            magic,
            magicDefense,
            weight,
            knockBackResistance,
            speed,              
            walkSpeed,          
            sprintSpeed,        
            recovery,           
            specialRecovery,    
            aggression,         
            specialAggression,
            basicSkills,
            skills,
            combatStyle
        );
        
        Runic spawnedRunic = Instantiate(data.runtimeModel, pos, rotation).GetComponent<Runic>();
        spawnedRunic.InitializeFromData(data);
        spawnedRunic.SetCapturable(capturable);
        spawnedRunic.SetBehaviorState(startingState);

        return spawnedRunic;
    }
    
    public Runic SpawnRunic(RunicSpecies species, int level, Vector3 pos, Quaternion rotation, 
        int model = -1, bool capturable = true, BehaviorState startingState = BehaviorState.Idle)
    {
        // -1 indicates random model selection
        GameObject body = model >= 0 
            ? species.SpeciesModels[model] 
            : species.SpeciesModels[Random.Range(0, species.SpeciesModels.Count)];

        Runic spawnedRunic = Instantiate(body, pos, rotation).GetComponent<Runic>();
        spawnedRunic.ApplySpeciesStats(species);
        spawnedRunic.SetCapturable(capturable);
        spawnedRunic.SetBehaviorState(startingState);

        return spawnedRunic;
    }

    public static RunicSaveData BuildSaveData
    (
        RunicSpecies species, 
        int level, 
        string nickname, 
        int model,
        GameObject customModel,
        Sprite customIcon,
        int maxHP,
        int currentHP,
        int attack,
        int defense,
        int magic,
        int magicDefense,
        float weight,
        float knockBackResistance,
        float speed,
        float walkSpeed,
        float sprintSpeed,
        float recovery,
        float specialRecovery,
        float aggression,
        float specialAggression,
        List<Skill> basicSkills,
        List<Skill> skills,
        CombatStyle combatStyle
    )
    {
        RunicSaveData data = new RunicSaveData
        {
            speciesId = species.SpeciesId,
            level = level,
            nickname = nickname,
            runtimeModel = customModel != null 
                ? customModel : species.SpeciesModels[model],
            runtimeIcon = customIcon != null
                ? customIcon : species.SpeciesIcon,
            maxHP = maxHP,
            currentHP = currentHP,
            attack = attack,
            defense = defense,
            magic = magic,
            magicDefense = magicDefense,
            weight = weight,
            knockbackResistance = knockBackResistance,
            speed = speed,
            walkSpeed = walkSpeed,
            sprintSpeed = sprintSpeed,
            recovery = recovery,
            specialRecovery = specialRecovery,
            aggression = aggression,
            specialAggression = specialAggression,

            // get the skill Ids from the list of skills
            learnedBasicSkillIds = basicSkills.ConvertAll(skill => skill.SkillId),
            learnedSkillIds = skills.ConvertAll(skill => skill.SkillId),

            combatStyle = combatStyle,

            // assumes the files are in the standard place in assets
            uniqueModelPath = customModel != null 
                ? $"Assets/Models/Runic/Unique/{customModel.name}.prefab" : null,
            uniqueSpritePath = customIcon != null
                ? $"Assets/Visuals/Sprites/UniqueRunicIcons/{customIcon.name}.png" : null
        };

        return data;
    }

    public void RegisterSpawn(string spawnId)
    {
        if (!spawnCounts.ContainsKey(spawnId))
        {
            spawnCounts[spawnId] = 0;
        }
        spawnCounts[spawnId]++;
    }

    public int GetSpawnCount(string spawnId)
    {
        return spawnCounts.ContainsKey(spawnId) ? spawnCounts[spawnId] : 0;
    }

    public void ResetSpawnCounts()
    {
        spawnCounts.Clear();
    }

    public void LoadSpawnCounts(List<RunicRespawnData> data)
    {
        spawnCounts.Clear();

        if (data != null)
        {
            foreach (var runicData in data)
            {
                if (!spawnCounts.ContainsKey(runicData.spawnId))
                {
                    spawnCounts[runicData.spawnId] = runicData.spawnAmount;
                }
            }
        }
    }

    public void PopulateSaveData(SaveDataContainer saveData)
    {
        saveData.runicSpawnDatas.Clear();

        foreach (var kvp in spawnCounts)
        {
            RunicRespawnData runicData = new RunicRespawnData
            {
                spawnId = kvp.Key,
                spawnAmount = kvp.Value,
                timeToRespawn = WorldTimer.Instance.GetTimeUntilRespawn(kvp.Key)
            };

            saveData.runicSpawnDatas.Add(runicData);
        }
    }
}
