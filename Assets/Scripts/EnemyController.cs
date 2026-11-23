using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// Comportamiento base de un enemigo. Todo lo importante es virtual:
/// crea una subclase (ej. RangedEnemy : EnemyController) y sobreescribe
/// Move(), GetDesiredDirection(), OnTouchPlayer(), Die()... en el prefab.
///
/// Prefab: SpriteRenderer + Rigidbody2D (Dynamic, Gravity 0) + Collider2D NO trigger.
/// Al ser Rigidbody2D con collider, los enemigos NO se atraviesan entre si.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour, IDamageable
{
    [SerializeField] protected EnemyData data;
    [SerializeField] protected SpriteRenderer spriteRenderer;

    public EnemyData Data => data;
    public float CurrentHealth { get; protected set; }
    public bool IsDead { get; protected set; }

    protected float maxHealth, moveSpeed, contactDamage;
    protected Rigidbody2D rb;
    protected Transform target;
    float nextDamageTime;

    /// <summary>La asigna el spawner para devolver el enemigo al pool.</summary>
    public Action<EnemyController> OnReleased;
    public static event Action<EnemyController> OnAnyEnemyDied;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    /// <summary>Se llama cada vez que el enemigo sale del pool.</summary>
    public virtual void Initialize(EnemyData enemyData, Transform player, float healthMult, float damageMult)
    {
        data = enemyData;
        target = player;
        if (!data.scalesWithDifficulty) { healthMult = 1f; damageMult = 1f; }

        maxHealth = data.maxHealth * healthMult;
        moveSpeed = data.moveSpeed;
        contactDamage = data.contactDamage * damageMult;
        CurrentHealth = maxHealth;
        IsDead = false;
        nextDamageTime = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    protected virtual void FixedUpdate()
    {
        if (IsDead || target == null) return;
        Move();
    }

    protected virtual Vector2 GetDesiredDirection()
    {
        return ((Vector2)target.position - rb.position).normalized;
    }

    protected virtual void Move()
    {
        Vector2 dir = GetDesiredDirection();
        rb.linearVelocity = dir * moveSpeed;
        if (spriteRenderer != null && Mathf.Abs(dir.x) > 0.01f)
            spriteRenderer.flipX = dir.x < 0f;
    }

    // ---------- Ataque por contacto ----------
    protected virtual void OnCollisionStay2D(Collision2D col)
    {
        if (IsDead || Time.time < nextDamageTime) return;
        if (col.gameObject.TryGetComponent(out PlayerController player))
        {
            OnTouchPlayer(player);
            nextDamageTime = Time.time + data.damageCooldown;
        }
    }

    protected virtual void OnTouchPlayer(IDamageable player)
    {
        player.TakeDamage(contactDamage);
    }

    // ---------- Dano y muerte ----------
    public virtual void TakeDamage(float amount)
    {
        if (IsDead) return;
        CurrentHealth -= amount;
        if (CurrentHealth <= 0f) Die();
    }

    protected virtual void Die()
    {
        IsDead = true;
        rb.linearVelocity = Vector2.zero;
        DropRewards();
        if (GameManager.Instance != null) GameManager.Instance.RegisterKill(data);
        OnAnyEnemyDied?.Invoke(this);
        Release();
    }

    protected virtual void DropRewards()
    {
        if (data.xpOrbPrefab != null && Random.value <= data.xpDropChance)
            SpawnPickup(data.xpOrbPrefab, data.xpAmount);
        if (data.coinPrefab != null && Random.value <= data.coinDropChance)
            SpawnPickup(data.coinPrefab, data.coinAmount);
    }

    protected void SpawnPickup(Pickup prefab, int amount)
    {
        Vector3 pos = transform.position + (Vector3)(Random.insideUnitCircle * 0.25f);
        Pickup p = Instantiate(prefab, pos, Quaternion.identity);
        p.amount = amount;
    }

    protected virtual void Release()
    {
        if (OnReleased != null) OnReleased(this);
        else Destroy(gameObject);
    }
}