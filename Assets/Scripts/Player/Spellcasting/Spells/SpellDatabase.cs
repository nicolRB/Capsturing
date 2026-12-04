using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "SpellDatabase", menuName = "Magic/Spell Database")]
public class SpellDatabase : ScriptableObject
{
    [SerializeField] private List<GameObject> allSpells = new List<GameObject>();
    private Dictionary<string, GameObject> lookupSpellPrefab;

    private void OnValidate()
    {
        lookupSpellPrefab = null;
    }

    private void BuildLookup()
    {
        lookupSpellPrefab = new Dictionary<string, GameObject>();

        foreach (var spell in allSpells)
        {
            if (spell == null) continue;

            if (!spell.TryGetComponent(out SpellBase spellComponent))
            {
                Debug.LogWarning($"SpellDatabase: '{spell.name}' has no root SpellBase.", spell);
                continue;
            }

            string spellId = spellComponent.SpellId;
            
            if (string.IsNullOrEmpty(spellId))
            {
                Debug.LogWarning($"SpellDatabase: '{spell.name}' has an empty SpellId and was ignored.", spell);
                continue;
            }

            if (lookupSpellPrefab.ContainsKey(spellId))
            {
                Debug.LogError($"SpellDatabase: duplicate SpellId '{spellId}' found in '{spell.name}' and '{lookupSpellPrefab[spellId].name}'.");
                continue;
            }

            lookupSpellPrefab[spellId] = spell;
        }
    }

    public GameObject GetSpellById(string spellId)
    {
        if (string.IsNullOrEmpty(spellId))
        {
            Debug.LogWarning("SpellDatabase: spellId in GetSpellById call is null or empty.");
            return null;
        }

        if (lookupSpellPrefab == null) BuildLookup();

        if (lookupSpellPrefab.TryGetValue(spellId, out GameObject result))
            return result;

        Debug.LogWarning($"SpellDatabase: no spell found for SpellId '{spellId}'.");
        return null;
    }

    public string GetSpellNameById(string spellId)
    {
        GameObject spellPrefab = GetSpellById(spellId);
        if (spellPrefab == null) return null;

        if (!spellPrefab.TryGetComponent(out SpellBase spellComponent))
        {
            Debug.LogWarning($"SpellDatabase: '{spellPrefab.name}' has no root SpellBase.");
            return null;
        }

        return spellComponent.SpellName;
    }

    public Sprite GetSpellSpriteById(string spellId)
    {
        GameObject spellPrefab = GetSpellById(spellId);
        if (spellPrefab == null) return null;

        if (!spellPrefab.TryGetComponent(out SpellBase spellComponent))
        {
            Debug.LogWarning($"SpellDatabase: '{spellPrefab.name}' has no root SpellBase.");
            return null;
        }

        return spellComponent.SpellIcon;
    }
}