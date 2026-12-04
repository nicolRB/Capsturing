using System;
using UnityEngine;
using System.Collections.Generic;

public class SpellBook : MonoBehaviour
{
    public static SpellBook Instance { get; private set; }

    [SerializeField] private SpellDatabase database;
    [SerializeField] public Transform spellListParent;

    private readonly List<SpellBase> owned = new();
    private readonly List<SpellBase> prepared = new();

    public SpellDatabase SpellDatabase => database;
    public IReadOnlyList<SpellBase> OwnedSpells => owned;
    public IReadOnlyList<SpellBase> PreparedSpells => prepared;

    public SpellcastingCoordinator spellcasting;
    public List<string> learnedSpellIds = new List<string>();

    public event Action OnPreparedSpellsChanged;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning($"SpellBook duplicated in '{name}'.", this);
            Destroy(this);
            return;
        }
        Instance = this;

        if (spellListParent == null) spellListParent = transform;
        RefreshOwned(notify: false);
    }

    public void RefreshOwned(bool notify = true)
    {
        owned.Clear();
        foreach (Transform child in spellListParent)
            if (child.TryGetComponent(out SpellBase spell))
                owned.Add(spell);

        RebuildPrepared(notify);
    }

    private void RebuildPrepared(bool notify)
    {
        prepared.Clear();
        prepared.AddRange(owned);
        if (notify) OnPreparedSpellsChanged?.Invoke();
    }

    public bool HasSpell(string spellId) =>
        owned.Exists(s => s.SpellId == spellId);

    public void LearnSpell(string spellId)
    {
        if (HasSpell(spellId)) return;

        GameObject prefab = database != null ? database.GetSpellById(spellId) : null;
        if (prefab == null) return;

        Instantiate(prefab, spellListParent);
        RefreshOwned();
    }
}
