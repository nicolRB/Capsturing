using UnityEngine;
using System.Collections.Generic;

public enum ProjectileLimiter {
    UntilHit,
    Range,
    Time
}

[RequireComponent(typeof(Rigidbody))]
public class ProjectileScript : MonoBehaviour
{
    [SerializeField] private float power;
    [SerializeField] private float knockback;
    [SerializeField] private float range;
    [SerializeField] private bool playerProjectile;
    private Vector3 spawnPosition;
    [SerializeField] private ProjectileLimiter limiter;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private Runic owner;
    [SerializeField] private LayerMask hitLayerMask;
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private Collider hitbox;
    [SerializeField] private Element element;
    [SerializeField] private SkillDamageType damageType;
    [Tooltip("0: hits one target and disappears. -1: goes through infinite targets.")]
    [SerializeField] private int maxPierce = 0; 
    [SerializeField] private AudioClip impactSFX;

    private float sourceAttackStat;
    private Rigidbody rb;
    private int pierceCount;
    private HitGroup hitGroup;
    private readonly HashSet<Component> alreadyHit = new HashSet<Component>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawnPosition = transform.position;
    }

    void Update()
    {
        if (limiter == ProjectileLimiter.Range)
        {
            if (Vector3.Distance(spawnPosition, transform.position) >= range)
            {
                // Optional Dissipation effect goes here maybe
                Destroy(gameObject);
            }
        }
    }

    public void Setup
    (
        float pwr, float kb, float speed, ProjectileLimiter limit, 
        float mass, bool gravity, LayerMask layerMask, float rng = 0, float lifeTime = 0, Runic own = null, 
        bool player = false, SkillDamageType? projectileDamageType = null, Element element = null, 
        float attackStat = 0f, HitGroup group = null
    )
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        power = pwr;
        knockback = kb;
        range = rng;
        limiter = limit;
        owner = own;
        playerProjectile = player;
        hitGroup = group;
        if (projectileDamageType.HasValue)
            damageType = projectileDamageType.Value;
        if (element != null)
            this.element = element;
        sourceAttackStat = attackStat;
        if (layerMask != 0)
        {
            hitLayerMask = layerMask;
        }

        if (rb != null)
        {
            rb.useGravity = gravity;
            rb.mass = mass;
            rb.linearVelocity = transform.forward * speed;
            
            if (layerMask != 0)
                rb.includeLayers = layerMask;
        }

        if (limit == ProjectileLimiter.Time)
            Destroy(gameObject, lifeTime);

        rb.linearVelocity = transform.forward * speed;
    }

    public void Setup(Runic own, Skill skill, float projectileSpeed, float attackStat, bool player, HitGroup group = null)
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        owner = own;
        playerProjectile = player;
        power = DamageCalculator.GetSkillTotalPower(skill, attackStat);
        knockback = skill.KnockBackValue;
        damageType = skill.DamageType;
        element = skill.SkillElement;
        sourceAttackStat = attackStat;
        spawnPosition = transform.position;
        hitGroup = group;
        if (limiter == ProjectileLimiter.Range && range <= 0f)
            range = skill.Range;

        if (rb != null)
        {
            rb.useGravity = false;
            rb.linearVelocity = transform.forward * projectileSpeed;
        }

        if (limiter == ProjectileLimiter.Time)
            Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        Runic targetRunic = other.GetComponentInParent<Runic>();
        if (owner != null && targetRunic == owner) return;

        if (hitLayerMask.value != 0 && (hitLayerMask.value & (1 << other.gameObject.layer)) == 0)
            return;

        if (impactSFX != null)
        {
            AudioSource.PlayClipAtPoint(
                impactSFX,
                transform.position,
                SettingsManager.ScaleSfxVolume(1f));
        }

        PlayerController targetPlayer = other.GetComponentInParent<PlayerController>();

        if (targetRunic == null && targetPlayer == null)
        {
            SpawnHitEffect();
            Destroy(gameObject);
            return;
        }

        bool consumedByHit = false;

        if (targetRunic != null && targetRunic != owner
            && targetRunic.InvencibilityTime <= 0f
            && !(targetRunic.TameState == RunicState.Tamed && playerProjectile))
        {
            if (!TryRegisterHit(targetRunic))
                return;

            if (owner != null || playerProjectile)
                ApplyDamageToRunic(targetRunic);
            consumedByHit = true;
        }
        else if (targetPlayer != null && targetPlayer.InvencibilityTime <= 0f
            && !(playerProjectile || (owner != null && owner.TameState == RunicState.Tamed)))
        {
            if (!TryRegisterHit(targetPlayer))
                return;

            ApplyDamageToPlayer(targetPlayer);
            consumedByHit = true;
        }

        if (!consumedByHit)
        {
            if (maxPierce == 0) { SpawnHitEffect(); Destroy(gameObject); }
            return;
        }

        SpawnHitEffect();
        if (maxPierce >= 0 && pierceCount++ >= maxPierce)
            Destroy(gameObject);
    }

    private bool TryRegisterHit(Component target)
    {
        if (hitGroup != null) return hitGroup.TryRegisterHit(target);
        return alreadyHit.Add(target); // HashSet.Add returns false if it already existed.
    }

    private DamageProfile CreateDamageProfile()
    {
        float attackStat = sourceAttackStat;
        if (attackStat <= 0f && owner != null)
            attackStat = owner.GetKeyStatValue(damageType == SkillDamageType.Magical
                ? SkillKeyStat.Magic
                : SkillKeyStat.Attack);

        bool hasStab = owner != null && owner.Elements != null && owner.Elements.Contains(element);
        return new DamageProfile(damageType, element, attackStat, hasStab);
    }

    private void ApplyDamageToRunic(Runic target)
    {
        DamageProfile profile = CreateDamageProfile();
        int damage = target.CalculateDamage(power, profile);
        Color damageColor = profile.Element != null ? profile.Element.ElementColor : Color.white;
        float damageScale = DamageCalculator.GetDamageMultiplier(profile, target.Elements);

        target.TakeDamage(
            damage,
            owner,
            playerAttacker: owner == null && playerProjectile,
            damageColor: damageColor,
            damageScale: damageScale);
    }

    private void ApplyDamageToPlayer(PlayerController target)
    {
        DamageProfile profile = CreateDamageProfile();
        target.TakeDamage(target.CalculateDamage(power, profile));
    }

    private void SpawnHitEffect()
    {
        if (hitEffectPrefab != null)
            Instantiate(hitEffectPrefab, transform.position, Quaternion.LookRotation(transform.forward));
    }
}
