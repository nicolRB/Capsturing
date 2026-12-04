using UnityEditor;

[CustomEditor(typeof(RunicSpawnData))]
public class RunicSpawnDataEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        DrawPropertiesExcluding(serializedObject, "customStats", "customIcon", "customModel",
        "customMaxHP", "customCurrentHP", "customAttack", "customDefense", "customMagic", "customMagicDefense", "customWeight",
        "customKnockbackResistance", "customSpeed", "customWalkSpeed", "customSprintSpeed", "customRecovery",
        "customSpecialRecovery", "customAggression", "customSpecialAggression", "customBasicSkills",
        "customSkills", "customElements", "customCombatStyle", "capturable", "customCaptureSettings", 
        "captureMap", "customTargetPerfectWeight", "customTargetGoodWeight", "customTargetMissWeight", 
        "customCCModifiers", "customCCModifier", "customCCMultiplier", "customPerfectBonus", 
        "customPerfectMultiplier", "customGoodBonus", "customGoodMultiplier", "customMissBonus", 
        "customMissMultiplier", "statModifiers", "maxHPModifier", "currentHPModifier", "attackModifier", 
        "defenseModifier", "magicModifier", "magicDefenseModifier", "weightModifier", 
        "knockbackResistanceModifier", "speedModifier", "walkSpeedModifier", "sprintSpeedModifier", 
        "recoveryModifier", "specialRecoveryModifier", "aggressionModifier", "specialAggressionModifier",
        "extraElements", "captureModifiers", "targetPerfectWeightModifier", "targetGoodWeightModifier", 
        "targetMissWeightModifier", "ccModifierModifier", "ccMultiplierModifier", "perfectBonusModifier", 
        "perfectMultiplierModifier", "goodBonusModifier", "goodMultiplierModifier", "missBonusModifier", 
        "missMultiplierModifier");

        SerializedProperty customStats = serializedObject.FindProperty("customStats");
        SerializedProperty statModifiers = serializedObject.FindProperty("statModifiers");
        SerializedProperty capturable = serializedObject.FindProperty("capturable");
        SerializedProperty customCaptureSettings = serializedObject.FindProperty("customCaptureSettings");
        SerializedProperty captureModifiers = serializedObject.FindProperty("captureModifiers");

        EditorGUILayout.PropertyField(customStats);
        EditorGUILayout.PropertyField(statModifiers);
        EditorGUILayout.PropertyField(capturable);

        if (customStats.boolValue)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customIcon"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customModel"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customMaxHP"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customCurrentHP"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customAttack"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customDefense"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customMagic"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customMagicDefense"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customWeight"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customKnockbackResistance"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customSpeed"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customWalkSpeed"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customSprintSpeed"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customRecovery"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customSpecialRecovery"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customAggression"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customSpecialAggression"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customBasicSkills"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customSkills"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customElements"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customCombatStyle"));
        }

        if (statModifiers.boolValue)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("maxHPModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("currentHPModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("attackModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("defenseModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("magicModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("magicDefenseModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("weightModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("knockbackResistanceModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("speedModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("walkSpeedModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("sprintSpeedModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("recoveryModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("specialRecoveryModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("aggressionModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("specialAggressionModifier"));
        }

        if (capturable.boolValue)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customCaptureSettings"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("captureModifiers"));
        }

        if (capturable.boolValue && customCaptureSettings.boolValue)
        {
            
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customTargetPerfectWeight"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customTargetGoodWeight"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customTargetMissWeight"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customCCModifiers"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customCCModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customCCMultiplier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customPerfectBonus"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customPerfectMultiplier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customGoodBonus"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customGoodMultiplier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customMissBonus"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("customMissMultiplier"));
        }

        if (capturable.boolValue && captureModifiers.boolValue)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("targetPerfectWeightModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("targetGoodWeightModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("targetMissWeightModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ccModifierModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ccMultiplierModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("perfectBonusModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("perfectMultiplierModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("goodBonusModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("goodMultiplierModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("missBonusModifier"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("missMultiplierModifier"));
        }

        serializedObject.ApplyModifiedProperties();
    }
}