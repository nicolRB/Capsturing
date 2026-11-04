using UnityEngine;

public class SummonRunicSpell : SpellBase
{
    [Header("Summon Settings")]
    [SerializeField] private float summonHeight = 1f;

    [Header("State Tracking")]
    private RunicSaveData selectedRunicFromWheel;
    [SerializeField] private Runic activeSummonedRunic = null;

    [Header("Other References")]
    [SerializeField] private GameObject summonLightPrefab;
    [SerializeField] private RunicDatabase runicDatabase;
    [SerializeField] private GameObject runicWheel;
    
    // Tracks whether the selection wheel is currently open.
    private bool isWheelOpen = false;

    public override void Start()
    {
        base.Start();
        SetSpellType(SpellType.PointTargeted);

        if (runicDatabase == null)
        {
            RunicDatabase[] databases = Resources.FindObjectsOfTypeAll<RunicDatabase>();
            if (databases.Length > 0)
                runicDatabase = databases[0];
        }

        if (runicWheel == null)
            runicWheel = GameObject.Find("RunicWheel");

        if (runicWheel != null)
            runicWheel.SetActive(false);
    }

    public override void OnCastStart()
    {
        if (RunicStorageManager.Instance == null)
        {
            Debug.LogWarning("SummonRunicSpell: RunicStorageManager not found!");
            spellcastingCoordinator.CancelCast();
            return;
        }

        // Check whether at least one valid runic is in the party.
        bool hasAnyRunicInParty = false;
        foreach (string id in RunicStorageManager.Instance.PartyIds)
        {
            if (!string.IsNullOrEmpty(id))
            {
                hasAnyRunicInParty = true;
                break;
            }
        }

        // Cancel before opening the UI when the party is empty.
        if (!hasAnyRunicInParty)
        {
            Debug.Log("Summon spell cancelled: No runics in party.");
            spellcastingCoordinator.CancelCast();
            return;
        }

        Debug.Log("Summon spell: Opening Party Wheel.");
        isWheelOpen = true;
        PlayerController.Instance.SetCastingState(CastState.Channeling);
        runicWheel.SetActive(true);
    }

    // Called when the PlayerController.Instance presses E again while the wheel is open.
    public override void Cancel()
    {
        Debug.Log("Summon spell cancelled by PlayerController.Instance.");
        isWheelOpen = false;
        if (runicWheel != null)
            runicWheel.SetActive(false);
        pointTarget?.ClearPoint();
        selectedRunicFromWheel = null;
        PlayerController.Instance.ToggleAimIndicator(true);
        PlayerController.Instance.SetCastingState(CastState.Idle);
        
        RaiseSpellResolved();
    }

    // Called by the wheel UI when the PlayerController.Instance chooses a runic.
    public void OnRunicSelectedFromWheel(RunicSaveData chosenRunic)
    {
        if (!isWheelOpen) return;

        isWheelOpen = false;
        runicWheel.SetActive(false);

        if (chosenRunic == null)
        {
            spellcastingCoordinator.CancelCast();
            return;
        }

        if (IsRunicSummoned(chosenRunic.runicInstanceId))
        {
            Debug.Log($"Recalling runic {chosenRunic.runicInstanceId}.");
            UnsummonRunic();
            pointTarget?.ClearPoint();
            PlayerController.Instance.ToggleAimIndicator(true);
            RaiseSpellResolved();
            return;
        }

        // An unsummoned runic enters the aiming state for placement.
        selectedRunicFromWheel = chosenRunic;
        PlayerController.Instance.ToggleAimIndicator(false);
        if (pointTarget == null)
        {
            Debug.LogError("SummonRunicSpell: PointTargetScript is not assigned.", this);
            selectedRunicFromWheel = null;
            PlayerController.Instance.ToggleAimIndicator(true);
            spellcastingCoordinator.CancelCast();
            return;
        }

        pointTarget.GroundIndicator.SetActive(true);
        PlayerController.Instance.SetCastingState(CastState.Aiming);

        RunicSpecies species = runicDatabase != null
            ? runicDatabase.GetSpeciesById(chosenRunic.speciesId)
            : null;
        string runicName = !string.IsNullOrEmpty(chosenRunic.nickname)
            ? chosenRunic.nickname
            : species != null ? species.SpeciesName : chosenRunic.speciesId;
        Debug.Log($"Runic {runicName} selected. Enter aiming state for placement.");
    }

    public bool IsRunicSummoned(string runicId)
    {
        return activeSummonedRunic != null &&
            !string.IsNullOrEmpty(runicId) &&
            activeSummonedRunic.RunicInstanceId == runicId;
    }

    public override void OnChannelComplete(ChannelingGameCoordinator.ChannelingResult result)
    {
        // This spell does not use a channeling result.
    }

    public override void OnSpellCast()
    {
        if (selectedRunicFromWheel == null)
        {
            Debug.LogWarning("No runic selected from wheel to summon.");
            RaiseSpellResolved();
            return;
        }

        if (pointTarget == null || !pointTarget.GroundIndicator.activeSelf)
        {
            Debug.LogWarning("SummonRunicSpell: no valid PointTarget position.");
            PlayerController.Instance.ToggleAimIndicator(true);
            selectedRunicFromWheel = null;
            RaiseSpellResolved();
            return;
        }
        
        pointTarget.GroundIndicator.SetActive(false);

        Debug.Log("Summon spell: Executing placement and spawn.");

        // Remove any other runic currently summoned in the scene.
        if (activeSummonedRunic != null)
        {
            UnsummonRunic();
        }

        Vector3 spawnPosition = pointTarget.IndicatedPosition + Vector3.up * (summonHeight / 2);

        GameObject runicModel = RunicStorageManager.Instance.GetRunicModel(selectedRunicFromWheel);
        if (runicModel == null)
        {
            Debug.LogError($"Runic '{selectedRunicFromWheel.runicInstanceId}' has no model assigned.");
            pointTarget.ClearPoint();
            selectedRunicFromWheel = null;
            PlayerController.Instance.ToggleAimIndicator(true);
            RaiseSpellResolved();
            return;
        }

        pointTarget.ClearPoint();

        StartCoroutine(SummonSequence(runicModel, spawnPosition));
    }

    private System.Collections.IEnumerator SummonSequence(GameObject runicModel, Vector3 spawnPosition)
    {
        Runic runicPrefabData = runicModel.GetComponent<Runic>();
        float width = runicPrefabData != null ? runicPrefabData.Width : 1f;
        float height = runicPrefabData != null ? runicPrefabData.Height : 1f;

        float waitTime = 0f;

        if (summonLightPrefab != null)
        {
            GameObject lightObj = Instantiate(summonLightPrefab, spawnPosition, Quaternion.identity);
            SummonLight summonLight = lightObj.GetComponent<SummonLight>();
            if (summonLight != null)
            {
                summonLight.SetSize(width, height);
                waitTime = summonLight.FlashInDuration;
            }
        }

        if (waitTime > 0f)
            yield return new WaitForSeconds(waitTime);

        GameObject spawnedObj = Instantiate(runicModel, spawnPosition, PlayerController.Instance.transform.rotation);
        activeSummonedRunic = spawnedObj.GetComponent<Runic>();

        if (activeSummonedRunic != null)
        {
            activeSummonedRunic.tag = "Tamed";
            
            Rigidbody summonedRigidbody = spawnedObj.GetComponent<Rigidbody>();
            if (summonedRigidbody != null)
                summonedRigidbody.excludeLayers |= LayerMask.GetMask("Player");

            activeSummonedRunic.SetRunicDatabase(runicDatabase);
            activeSummonedRunic.InitializeFromData(selectedRunicFromWheel);
            Debug.Log($"Successfully summoned {activeSummonedRunic.name}");
            if (PlayerController.Instance != null && PlayerController.Instance.RunicUI != null)
            {
                PlayerController.Instance.RunicUI.gameObject.SetActive(true);
                PlayerController.Instance.RunicUI.SetRunic(activeSummonedRunic);
            }
        }

        selectedRunicFromWheel = null;
        PlayerController.Instance.ToggleAimIndicator(true);
        RaiseSpellResolved();
    }

    private void UnsummonRunic()
    {
        if (activeSummonedRunic != null)
        {
            Debug.Log($"Unsummoning {activeSummonedRunic.name}");
            StartCoroutine(UnsummonSequence(activeSummonedRunic));
            activeSummonedRunic = null;
            if (PlayerController.Instance != null && PlayerController.Instance.RunicUI != null)
            {
                PlayerController.Instance.RunicUI.SetRunic(null);
                PlayerController.Instance.RunicUI.gameObject.SetActive(false);
            }
        }
    }

    private System.Collections.IEnumerator UnsummonSequence(Runic runicToUnsummon)
    {
        if (runicToUnsummon == null) yield break;

        Vector3 unsummonPosition = runicToUnsummon.transform.position;
        float width = runicToUnsummon.Width;
        float height = runicToUnsummon.Height;

        float waitTime = 0f;

        if (summonLightPrefab != null)
        {
            GameObject lightObj = Instantiate(summonLightPrefab, unsummonPosition, Quaternion.identity);
            SummonLight summonLight = lightObj.GetComponent<SummonLight>();
            if (summonLight != null)
            {
                summonLight.SetSize(width, height);
                // Caso seu componente SummonLight use outra duração para o "sair" (fade out), 
                // você pode ajustar aqui. Usando FlashInDuration por padrão similar ao summon.
                waitTime = summonLight.FlashInDuration; 
            }
        }

        // Destroi o modelo imediatamente ou espera a luz sumir junto com o objeto
        Destroy(runicToUnsummon.gameObject);

        if (waitTime > 0f)
            yield return new WaitForSeconds(waitTime);
    }
}