using System;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FootstepController : MonoBehaviour
{
    [Serializable]
    public class SurfaceSounds
    {
        [Tooltip("Nome do tipo de solo. Deve bater com o SurfaceType do chão (ou com o nome do TerrainLayer).")]
        public string surfaceName = "Grass";
        public AudioClip[] walkClips;
        public AudioClip[] runClips;
        public AudioClip[] jumpClips;
        [Range(0f, 1f)] public float volume = 0.8f;
    }

    [Header("Surfaces")]
    [SerializeField] private SurfaceSounds[] surfaces;
    [SerializeField] private string defaultSurface = "Grass";

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float rayStartHeight = 0.2f;
    [SerializeField] private float rayDistance = 0.6f;

    [Tooltip("Random variation of pitch and volume to avoid repetition.")]
    [SerializeField] private Vector2 pitchRange = new Vector2(0.92f, 1.08f);
    [SerializeField] private float volumeJitter = 0.1f;

    [Header("References")]
    [SerializeField] private PlayerController player;

    private AudioSource source;
    private CapsuleCollider playerCapsule;
    private float lastFootstepTime = float.NegativeInfinity;
    private int lastClipIndex = -1;
    private const float DuplicateFootstepWindow = 0.08f;

    private void Awake()
    {
        if (player == null)
            player = GetComponentInParent<PlayerController>();

        source = GetComponent<AudioSource>();
        if (player != null)
            playerCapsule = player.GetComponent<CapsuleCollider>();

        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D
    }

    private void OnEnable()
    {
        if (player == null)
        {
            Debug.LogError("FootstepController requires a PlayerController on this object or a parent.", this);
            enabled = false;
            return;
        }

        player.OnJumped += HandleJump;
        player.OnLanded += HandleLanding;
    }

    private void OnDisable()
    {
        if (player == null) return;

        player.OnJumped -= HandleJump;
        player.OnLanded -= HandleLanding;
    }

    private bool TryGetGround(out RaycastHit hit)
    {
        if (playerCapsule == null)
        {
            hit = new RaycastHit();
            return false;
        }

        Bounds playerBounds = playerCapsule.bounds;
        Vector3 origin = new Vector3(
            playerBounds.center.x,
            playerBounds.min.y + rayStartHeight,
            playerBounds.center.z);

        return Physics.Raycast(origin, Vector3.down, out hit, rayDistance + rayStartHeight,
            groundMask, QueryTriggerInteraction.Ignore);
    }

    private void HandleJump()
    {
        if (TryGetGround(out RaycastHit hit))
            PlayJumpStep(hit, 1f);
    }

    private void HandleLanding()
    {
        if (TryGetGround(out RaycastHit hit))
            PlayWalkStep(hit, 1.2f);
    }

    public void PlayFootstepFromAnimation()
    {
        if (player == null || player.MovementMode == MovementMode.Idle)
            return;

        if (!TryGetGround(out RaycastHit hit))
            return;

        if (player.MovementMode == MovementMode.Walking)
            PlayWalkStep(hit, 1f);
        else
            PlayRunStep(hit, 1f);
    }

    private void PlayWalkStep(RaycastHit hit, float volumeMultiplier)
    {
        SurfaceSounds set = FindSurface(GetSurfaceName(hit));
        if (set == null || set.walkClips == null || set.walkClips.Length == 0) return;
        if (!CanPlayFootstep()) return;

        // Escolhe um clipe aleatório sem repetir o anterior
        int index = UnityEngine.Random.Range(0, set.walkClips.Length);
        if (set.walkClips.Length > 1 && index == lastClipIndex)
            index = (index + 1) % set.walkClips.Length;
        lastClipIndex = index;

        source.pitch = UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
        float vol = set.volume * volumeMultiplier *
                    (1f + UnityEngine.Random.Range(-volumeJitter, volumeJitter));
        source.PlayOneShot(set.walkClips[index], SettingsManager.ScaleSfxVolume(Mathf.Clamp01(vol)));
    }

    private void PlayRunStep(RaycastHit hit, float volumeMultiplier)
    {
        SurfaceSounds set = FindSurface(GetSurfaceName(hit));
        if (set == null || set.runClips == null || set.runClips.Length == 0) return;
        if (!CanPlayFootstep()) return;

        // Escolhe um clipe aleatório sem repetir o anterior
        int index = UnityEngine.Random.Range(0, set.runClips.Length);
        if (set.runClips.Length > 1 && index == lastClipIndex)
            index = (index + 1) % set.runClips.Length;
        lastClipIndex = index;

        source.pitch = UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
        float vol = set.volume * volumeMultiplier *
                    (1f + UnityEngine.Random.Range(-volumeJitter, volumeJitter));
        source.PlayOneShot(set.runClips[index], SettingsManager.ScaleSfxVolume(Mathf.Clamp01(vol)));
    }

    private bool CanPlayFootstep()
    {
        if (Time.time - lastFootstepTime < DuplicateFootstepWindow)
            return false;

        lastFootstepTime = Time.time;
        return true;
    }

    public void PlayJumpStep(RaycastHit hit, float volumeMultiplier)
    {
        SurfaceSounds set = FindSurface(GetSurfaceName(hit));
        if (set == null || set.jumpClips == null || set.jumpClips.Length == 0) return;

        // Escolhe um clipe aleatório sem repetir o anterior
        int index = UnityEngine.Random.Range(0, set.jumpClips.Length);
        if (set.jumpClips.Length > 1 && index == lastClipIndex)
            index = (index + 1) % set.jumpClips.Length;
        lastClipIndex = index;

        source.pitch = UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
        float vol = set.volume * volumeMultiplier *
                    (1f + UnityEngine.Random.Range(-volumeJitter, volumeJitter));
        source.PlayOneShot(set.jumpClips[index], SettingsManager.ScaleSfxVolume(Mathf.Clamp01(vol)));
    }

    private string GetSurfaceName(RaycastHit hit)
    {
        // 1) Componente SurfaceType no objeto (ou em um pai)
        SurfaceType marker = hit.collider.GetComponentInParent<SurfaceType>();
        if (marker != null) return marker.surfaceName;

        // 2) Terrain: usa o TerrainLayer dominante naquele ponto
        Terrain terrain = hit.collider.GetComponent<Terrain>();
        if (terrain != null)
        {
            string layerName = GetDominantTerrainLayer(terrain, hit.point);
            if (!string.IsNullOrEmpty(layerName)) return layerName;
        }

        return defaultSurface;
    }

    private string GetDominantTerrainLayer(Terrain terrain, Vector3 worldPos)
    {
        TerrainData data = terrain.terrainData;
        if (data.terrainLayers == null || data.terrainLayers.Length == 0) return null;

        Vector3 local = worldPos - terrain.transform.position;
        int x = Mathf.Clamp((int)(local.x / data.size.x * data.alphamapWidth), 0, data.alphamapWidth - 1);
        int z = Mathf.Clamp((int)(local.z / data.size.z * data.alphamapHeight), 0, data.alphamapHeight - 1);

        float[,,] map = data.GetAlphamaps(x, z, 1, 1);
        int best = 0;
        float bestWeight = 0f;
        for (int i = 0; i < map.GetLength(2); i++)
        {
            if (map[0, 0, i] > bestWeight)
            {
                bestWeight = map[0, 0, i];
                best = i;
            }
        }
        return data.terrainLayers[best].name;
    }

    private SurfaceSounds FindSurface(string name)
    {
        foreach (SurfaceSounds s in surfaces)
            if (string.Equals(s.surfaceName, name, StringComparison.OrdinalIgnoreCase))
                return s;

        foreach (SurfaceSounds s in surfaces)
            if (string.Equals(s.surfaceName, defaultSurface, StringComparison.OrdinalIgnoreCase))
                return s;

        return null;
    }
}