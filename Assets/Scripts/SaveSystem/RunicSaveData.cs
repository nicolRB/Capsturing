using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RunicSaveData
{
    public string runicInstanceId;
    public string speciesId;
    public string nickname;
    public int modelIndex;
    public string uniqueModelPath;
    public Sprite runtimeIcon;
    public string uniqueSpritePath;
    public GameObject runtimeModel;
    public float width;
    public float height;
    public int level;
    public int experience;
    public int currentHP;
    public int maxHP;
    public int attack;
    public int defense;
    public int magic;
    public int magicDefense;
    public float weight;
    public float knockbackResistance;
    public float speed;
    public float walkSpeed;
    public float sprintSpeed;
    public float recovery;
    public float specialRecovery;
    public float aggression;
    public float specialAggression;
    public List<string> elementIds;
    public List<string> learnedBasicSkillIds = new List<string>();
    public List<string> learnedSkillIds = new List<string>();
    public CombatStyle combatStyle;

    public bool IsDowned()
    {
        return currentHP <= 0;
    }
}