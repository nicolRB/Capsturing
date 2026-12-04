using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class RunicStorageManager : MonoBehaviour
{
    public static RunicStorageManager Instance { get; private set; }
    public static event Action OnStorageChanged;

    [Header("Runtime Box")]
    [SerializeField] private List<RunicSaveData> boxStorage = new List<RunicSaveData>();

    public List<RunicSaveData> BoxStorage => boxStorage;

    [Header("Party")]
    [SerializeField] private List<string> partyIds = new List<string>();

    public List<string> PartyIds => partyIds;

    [Header("References")]
    [SerializeField] private RunicDatabase runicDatabase;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void NotifyStorageChanged()
    {
        OnStorageChanged?.Invoke();
        if (PlayerController.Instance != null)
            PlayerController.Instance.ApplyRunicResonance(GetPartyRunics());
    }

    private void Start()
    {
        EnsurePartySize();
    }

    public Sprite GetRunicIcon(RunicSaveData runicData)
    {
        if (runicData == null)
            return null;

        if (runicData.runtimeIcon != null)
            return runicData.runtimeIcon;

        if (!string.IsNullOrEmpty(runicData.uniqueModelPath))
        {
            Sprite loadedSprite = Resources.Load<Sprite>(runicData.uniqueSpritePath);
            if (loadedSprite != null)
            {
                runicData.runtimeIcon = loadedSprite;
                return loadedSprite;
            }
        }

        RunicSpecies species = GetSpeciesForSaveData(runicData);
        return species != null ? species.SpeciesIcon : null;
    }

    public bool TryGetSpeciesColor(RunicSaveData runicData, out Color speciesColor)
    {
        RunicSpecies species = GetSpeciesForSaveData(runicData);
        speciesColor = species != null ? species.SpeciesColor : Color.white;
        return species != null;
    }

    public GameObject GetRunicModel(RunicSaveData runicData)
    {
        if (runicData == null)
            return null;

        if (runicData.runtimeModel != null)
            return runicData.runtimeModel;
            
        if (!string.IsNullOrEmpty(runicData.uniqueModelPath))
        {
            GameObject loadedPrefab = Resources.Load<GameObject>(runicData.uniqueModelPath);
            if (loadedPrefab != null)
            {
                runicData.runtimeModel = loadedPrefab;
                return loadedPrefab;
            }
        }

        RunicSpecies species = GetSpeciesForSaveData(runicData);
        if (species == null || species.SpeciesModels == null || species.SpeciesModels.Count == 0)
            return null;

        int modelIndex = Mathf.Clamp(runicData.modelIndex, 0, species.SpeciesModels.Count - 1);
        return species.SpeciesModels[modelIndex];
    }

    private RunicSpecies GetSpeciesForSaveData(RunicSaveData runicData)
    {
        if (runicDatabase == null)
            runicDatabase = FindFirstObjectByType<RunicDatabase>();

        if (runicData == null || runicDatabase == null || string.IsNullOrEmpty(runicData.speciesId))
            return null;

        return runicDatabase.GetSpeciesById(runicData.speciesId);
    }

    private int MaxPartySize => PlayerController.Instance != null 
        ? PlayerController.Instance.MaxPartySize : 3;

    // Keep the party list aligned with the player's maximum party size.
    private void EnsurePartySize()
    {
        while (partyIds.Count < MaxPartySize) partyIds.Add(null);
        while (partyIds.Count > MaxPartySize) partyIds.RemoveAt(partyIds.Count - 1);
    }

    // ============================================================
    // LOOKUPS
    // ============================================================

    public RunicSaveData GetBoxRunicBySlot(int boxIndex)
    {
        if (boxIndex < 0 || boxIndex >= boxStorage.Count) return null;
        return boxStorage[boxIndex];
    }

    public bool IsRunicInParty(string runicId)
    {
        return partyIds.Contains(runicId);
    }

    public bool IsRunicSummoned(string runicId)
    {
        return PlayerController.Instance != null 
            && PlayerController.Instance.SummonedRunic != null
            && PlayerController.Instance.SummonedRunic.RunicInstanceId == runicId;
    }

    public int GetPartySlotIndex(string runicId)
    {
        return partyIds.IndexOf(runicId);
    }

    public int GetBoxSlotIndex(string runicId)
    {
        return boxStorage.FindIndex(data => data != null && data.runicInstanceId == runicId);
    }

    public RunicSaveData GetRunicById(string runicId)
    {
        if (string.IsNullOrEmpty(runicId))
            return null;

        return boxStorage.Find(data =>
            data != null && data.runicInstanceId == runicId);
    }

    public int GetBoxCount()
    {
        return boxStorage.Count;
    }

    public int GetPartyCount()
    {
        return partyIds.Count;
    }

    public int GetNextAvailablePartySlot()
    {
        return partyIds.FindIndex(id => string.IsNullOrEmpty(id));
    }

    public RunicSaveData GetPartyRunicBySlot(int partyIndex)
    {
        if (partyIndex < 0 || partyIndex >= partyIds.Count)
            return null;

        string runicId = partyIds[partyIndex];
        if (string.IsNullOrEmpty(runicId))
            return null;

        return boxStorage.Find(data =>
                        data != null && data.runicInstanceId == runicId);
    }

    public RunicSaveData GetPartyRunicBySequence(int sequentialPosition)
    {
        if (sequentialPosition <= 0)
            return null;

        int currentPosition = 1;

        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (!string.IsNullOrEmpty(runicId))
            {
                if (currentPosition == sequentialPosition)
                {
                    return boxStorage.Find(data =>
                        data != null && data.runicInstanceId == runicId);
                }

                currentPosition++;
            }
        }

        return null;
    }

    public List<RunicSaveData> GetPartyRunics()
    {
        var result = new List<RunicSaveData>();
        foreach (string id in partyIds)
        {
            if (string.IsNullOrEmpty(id)) continue;
            RunicSaveData data = GetRunicById(id);
            if (data != null) result.Add(data);
        }
        return result;
    }

    public bool IsRunicDowned(string runicId)
    {
        RunicSaveData runicData = GetRunicById(runicId);
        return runicData != null && runicData.currentHP <= 0;
    }

    // ============================================================
    // SAVE / LOAD
    // ============================================================

    public void LoadPartyData(SaveDataContainer data)
    {
        boxStorage = data.boxStorage != null
            ? new List<RunicSaveData>(data.boxStorage)
            : new List<RunicSaveData>();

        partyIds = data.partyIds != null
            ? new List<string>(data.partyIds)
            : new List<string>();
        EnsurePartySize();
        NotifyStorageChanged();
    }

    public void PopulateSaveData(SaveDataContainer data)
    {
        data.boxStorage = new List<RunicSaveData>(boxStorage);
        data.partyIds = new List<string>(partyIds);
    }

    // ============================================================
    // CAPTURE
    // ============================================================

    public void AddCapturedRunic(RunicSaveData capturedData)
    {
        if (capturedData == null)
        {
            Debug.LogError("RunicStorageManager: cannot add null runic data.", this);
            return;
        }

        boxStorage.Add(capturedData);

        int freeSlot = partyIds.FindIndex(id => string.IsNullOrEmpty(id));
        if (freeSlot != -1) partyIds[freeSlot] = capturedData.runicInstanceId;

        NotifyStorageChanged();
    }

    public bool UpdateRunicInBox(Runic runic)
    {
        if (runic == null || string.IsNullOrEmpty(runic.RunicInstanceId))
            return false;

        int index = boxStorage.FindIndex(data =>
            data != null && data.runicInstanceId == runic.RunicInstanceId);
        if (index < 0)
            return false;

        RunicSaveData updatedData = runic.ExportToSaveData();
        updatedData.runicInstanceId = runic.RunicInstanceId;
        boxStorage[index] = updatedData;
        NotifyStorageChanged();
        return true;
    }

    public bool UpdateRunicInBox(RunicSaveData updatedData)
    {
        if (updatedData == null || string.IsNullOrEmpty(updatedData.runicInstanceId))
            return false;

        int index = boxStorage.FindIndex(data =>
            data != null && data.runicInstanceId == updatedData.runicInstanceId);
        if (index < 0)
            return false;

        boxStorage[index] = updatedData;
        NotifyStorageChanged();
        return true;
    }

    // ============================================================
    // REMOVAL
    // ============================================================

    // Clear a party slot without removing the runic from the box.
    public void RemoveFromPartyBySlot(int partySlot)
    {
        if (partySlot < 0 || partySlot >= partyIds.Count) return;
        partyIds[partySlot] = null;
        NotifyStorageChanged();
    }

    // Remove the runic from the box and from every party slot that references it.
    public void RemoveFromBoxByID(string runicId)
    {
        var runicData = boxStorage.Find(data => data.runicInstanceId == runicId);
        if (runicData == null) return;

        boxStorage.Remove(runicData);

        for (int i = 0; i < partyIds.Count; i++)
        {
            if (partyIds[i] == runicId) 
            {
                partyIds[i] = null;
                NotifyStorageChanged();
            }
        }
    }

    public void RemoveFromBoxBySlot(int boxIndex)
    {
        if (boxIndex < 0 || boxIndex >= boxStorage.Count) return;
        RemoveFromBoxByID(boxStorage[boxIndex].runicInstanceId);
        NotifyStorageChanged();
    }

    // ============================================================
    // MOVEMENT
    // ============================================================

    // Assign the runic at boxIndex to partyIndex.
    // The runic remains physically stored in the box.
    public void MoveToPartyBySlot(int boxIndex, int partyIndex)
    {
        if (boxIndex < 0 || boxIndex >= boxStorage.Count) return;
        if (partyIndex < 0 || partyIndex >= partyIds.Count) return;

        partyIds[partyIndex] = boxStorage[boxIndex].runicInstanceId;
        NotifyStorageChanged();
    }

    // Reorder the box display without changing party references, which use IDs.
    public void MovePositionInBoxBySlot(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 || oldIndex >= boxStorage.Count) return;

        // Extend the list when the target index is beyond its current size.
        while (boxStorage.Count <= newIndex)
        {
            boxStorage.Add(null);
        }

        // Swap the entries.
        RunicSaveData temp = boxStorage[oldIndex];
        boxStorage[oldIndex] = boxStorage[newIndex];
        boxStorage[newIndex] = temp;

        // Remove trailing null entries created by the move.
        CleanupBoxStorageTail();

        NotifyStorageChanged();
    }

    private void CleanupBoxStorageTail()
    {
        for (int i = boxStorage.Count - 1; i >= 0; i--)
        {
            if (boxStorage[i] == null)
                boxStorage.RemoveAt(i);
            else
                break;
        }
    }

    // Swap fixed party slots by exchanging their IDs.
    public void MovePositionInParty(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 || oldIndex >= partyIds.Count) return;
        if (newIndex < 0 || newIndex >= partyIds.Count) return;
        if (oldIndex == newIndex) return;

        (partyIds[newIndex], partyIds[oldIndex]) = (partyIds[oldIndex], partyIds[newIndex]);
        NotifyStorageChanged();
    }

    // ============================================================
    // CLEARING
    // ============================================================

    public void ClearAllRunics()
    {
        boxStorage.Clear();
        for (int i = 0; i < partyIds.Count; i++) partyIds[i] = null;
        NotifyStorageChanged();
    }

    public void ClearParty()
    {
        for (int i = 0; i < partyIds.Count; i++) partyIds[i] = null;
        NotifyStorageChanged();
    }

    // ============================================================
    // DEBUG / INJECTION
    // ============================================================

    public RunicSaveData CreateRunicSaveData(RunicSpecies species, int level = 1, int experience = 0, string nickname = null)
    {
        RunicSaveData newRunicData = new RunicSaveData
        {
            runicInstanceId = System.Guid.NewGuid().ToString(),
            speciesId = species.SpeciesId,
            level = level,
            experience = experience,
            nickname = string.IsNullOrEmpty(nickname) ? species.SpeciesName : nickname,
            runtimeIcon = species.SpeciesIcon,
            runtimeModel = species.SpeciesModels != null && species.SpeciesModels.Count > 0
                ? species.SpeciesModels[0]
                : null,
            modelIndex = 0
        };

        return newRunicData;
    }

    public void DebugInjectRunic(RunicSpecies species, int level = 1)
    {
        if (species == null) return;
        AddCapturedRunic(CreateRunicSaveData(species, level));
    }

    // ============================================================
    // HEALING
    // ============================================================

    public void HealReviveRunic(int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null)
        {
            runicData.currentHP = runicData.maxHP;
            boxStorage[boxIndex] = runicData;
            string runicId = runicData.runicInstanceId;
            if (IsRunicSummoned(runicId) && PlayerController.Instance.SummonedRunic != null)
            {
                PlayerController.Instance.SummonedRunic.RestoreHP();
            }
        }
    }

    public void HealRunic(int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP > 0)
        {
            runicData.currentHP = runicData.maxHP;
            boxStorage[boxIndex] = runicData;
            string runicId = runicData.runicInstanceId;
            if (IsRunicSummoned(runicId) && PlayerController.Instance.SummonedRunic != null)
            {
                PlayerController.Instance.SummonedRunic.RestoreHP();
            }
        }
    }

    public void HealRunic(int healAmount, int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP > 0)
        {
            runicData.currentHP = Mathf.Min(runicData.currentHP + healAmount, runicData.maxHP);
            boxStorage[boxIndex] = runicData;
            string runicId = runicData.runicInstanceId;
            if (IsRunicSummoned(runicId) && PlayerController.Instance.SummonedRunic != null)
            {
                PlayerController.Instance.SummonedRunic.Heal(healAmount);
            }
        }
    }

    public void HealRunic(float healPercent, int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP > 0)
        {
            int healAmount = (int)(runicData.maxHP * healPercent);
            runicData.currentHP = Mathf.Min(runicData.currentHP + healAmount, runicData.maxHP);
            boxStorage[boxIndex] = runicData;
            string runicId = runicData.runicInstanceId;
            if (IsRunicSummoned(runicId) && PlayerController.Instance.SummonedRunic != null)
            {
                PlayerController.Instance.SummonedRunic.Heal(healAmount);
            }
        }
    }

    public void ReviveRunic(int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP <= 0)
        {
            runicData.currentHP = 1;
            boxStorage[boxIndex] = runicData;
        }
    }

    public void ReviveRunic(int healthAmount, int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP <= 0)
        {
            runicData.currentHP = Mathf.Min(runicData.maxHP, healthAmount);
            boxStorage[boxIndex] = runicData;
        }
    }

    public void ReviveRunic(float healthPercent, int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP <= 0)
        {
            runicData.currentHP = (int)(runicData.maxHP * healthPercent);
            boxStorage[boxIndex] = runicData;
        }
    }

    public void FullReviveRunic(int boxIndex)
    {
        RunicSaveData runicData = boxStorage[boxIndex];
        if (runicData != null && runicData.currentHP <= 0)
        {
            runicData.currentHP = runicData.maxHP;
            boxStorage[boxIndex] = runicData;
        }
    }

    // ============================================================
    // HEALING - SUMMONED RUNIC
    // ============================================================

    public void HealSummonedRunic()
    {
        if (PlayerController.Instance != null && PlayerController.Instance.SummonedRunic != null)
        {
            Runic summonedRunic = PlayerController.Instance.SummonedRunic;
            int boxIndex = GetBoxSlotIndex(summonedRunic.RunicInstanceId);
            summonedRunic.RestoreHP();
            if (boxIndex >= 0)
            {
                HealRunic(boxIndex);
                UpdateRunicInBox(summonedRunic);
            }
        }
    }

    public void HealSummonedRunic(int healAmount)
    {
        if (PlayerController.Instance != null && PlayerController.Instance.SummonedRunic != null)
        {
            Runic summonedRunic = PlayerController.Instance.SummonedRunic;
            int boxIndex = GetBoxSlotIndex(summonedRunic.RunicInstanceId);
            summonedRunic.RestoreHP();
            if (boxIndex >= 0)
            {
                HealRunic(healAmount, boxIndex);
                UpdateRunicInBox(summonedRunic);
            }
        }
    }

    public void HealSummonedRunic(float healPercent)
    {
        if (PlayerController.Instance != null && PlayerController.Instance.SummonedRunic != null)
        {
            Runic summonedRunic = PlayerController.Instance.SummonedRunic;
            int boxIndex = GetBoxSlotIndex(summonedRunic.RunicInstanceId);
            int healAmount = (int)(summonedRunic.MaxHP * healPercent);
            summonedRunic.Heal(healAmount);
            if (boxIndex >= 0)
            {
                HealRunic(healAmount, boxIndex);
                UpdateRunicInBox(summonedRunic);
            }
        }
    }

    // ============================================================
    // HEALING - BOX
    // ============================================================

    public void HealReviveAllRunics()
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null)
            {
                HealReviveRunic(i);
            }
        }
    }

    public void HealAllRunics()
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP > 0)
            {
                HealRunic(i);
            }
        }
    }

    public void HealAllRunics(int healAmount)
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP > 0)
            {
                HealRunic(healAmount, i);
            }
        }
    }

    public void HealAllRunics(float healPercent)
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP > 0)
            {
                HealRunic(healPercent, i);
            }
        }
    }

    public void ReviveAllRunics()
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP <= 0)
            {
                ReviveRunic(i);
            }
        }
    }

    public void ReviveAllRunics(float healthPercent)
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP <= 0)
            {
                ReviveRunic(healthPercent, i);
            }
        }
    }

    public void ReviveAllRunics(int healthAmount)
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP <= 0)
            {
                ReviveRunic(healthAmount, i);
            }
        }
    }

    public void FullReviveAllRunics()
    {
        for (int i = 0; i < boxStorage.Count; i++)
        {
            RunicSaveData runicData = boxStorage[i];
            if (runicData != null && runicData.currentHP <= 0)
            {
                FullReviveRunic(i);
            }
        }
    }

    // ============================================================
    // HEALING - Party
    // ============================================================

    public void HealReviveParty()
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null)
            {
                HealReviveRunic(i);
            }
        }
    }

    public void HealParty()
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null && runicData.currentHP > 0)
            {
                HealRunic(runicData.maxHP, i);
            }
        }
    }

    public void HealParty(int healAmount)
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null && runicData.currentHP > 0)
            {
                HealRunic(healAmount, i);
            }
        }
    }

    public void HealParty(float healPercent)
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null && runicData.currentHP > 0)
            {
                HealRunic(healPercent, i);
            }
        }
    }

    public void ReviveParty()
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null && runicData.currentHP <= 0)
            {
                ReviveRunic(i);
            }
        }
    }

    public void ReviveParty(float healthPercent)
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null && runicData.currentHP <= 0)
            {
                ReviveRunic(healthPercent, i);
            }
        }
    }

    public void ReviveParty(int healthAmount)
    {
        for (int i = 0; i < partyIds.Count; i++)
        {
            string runicId = partyIds[i];
            if (string.IsNullOrEmpty(runicId)) continue;

            RunicSaveData runicData = GetRunicById(runicId);
            if (runicData != null && runicData.currentHP <= 0)
            {
                ReviveRunic(healthAmount, i);
            }
        }
    }
}