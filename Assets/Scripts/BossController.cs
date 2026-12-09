using UnityEngine;

/// <summary>
/// Jefe: se mantiene a cierta distancia de Usagi (acercandose, alejandose o rodeandolo)
/// y le dispara bolitas de acido. Esta pensado para poder alcanzarlo: al retroceder va
/// mas lento que el jugador.
///
/// Prefab del jefe: el mismo de un enemigo, pero reemplazando el componente EnemyController
/// por BossController. Sus estadisticas (vida, velocidad, dano de contacto, recompensas)
/// siguen viniendo de su EnemyData.
/// </summary>
public class BossController : EnemyController
{
    [Header("Distancia al jugador")]
    [SerializeField] float preferredDistance = 4f;
    [Tooltip("Margen alrededor de la distancia ideal donde el jefe se queda rodeando")]
    [SerializeField] float distanceTolerance = 0.8f;
    [Tooltip("Velocidad al alejarse, como fraccion de su velocidad normal. Debe ser menor que la del jugador para poder alcanzarlo")]
    [Range(0.2f, 1f)] [SerializeField] float retreatSpeedFactor = 0.6f;
    [Tooltip("Cada cuantos segundos cambia de sentido al rodear al jugador")]
    [SerializeField] float strafeSwitchSeconds = 2.5f;

    [Header("Disparo de acido")]
    [SerializeField] float shootInterval = 2f;
    [Tooltip("Solo dispara si el jugador esta a esta distancia o menos")]
    [SerializeField] float shootRange = 9f;
    [SerializeField, Min(1)] int projectilesPerShot = 3;
    [Tooltip("Grados entre un proyectil y el siguiente")]
    [SerializeField] float spreadAngle = 18f;
    [SerializeField] float projectileSpeed = 5f;
    [SerializeField] float projectileDamage = 8f;
    [SerializeField] float projectileRadius = 0.25f;
    [SerializeField] Color acidColor = new Color(0.55f, 0.88f, 0.29f, 1f);
    [Tooltip("Opcional: prefab propio para la bolita. Vacio = circulo de color")]
    [SerializeField] GameObject projectilePrefab;

    [Header("Furia (con poca vida)")]
    [Range(0f, 1f)] [SerializeField] float enrageBelowHealth = 0.5f;
    [Tooltip("Multiplica el tiempo entre disparos en furia (menor = dispara mas rapido)")]
    [SerializeField] float enrageIntervalMultiplier = 0.65f;
    [SerializeField] int enrageExtraProjectiles = 2;

    float shootTimer;
    float strafeTimer;
    float strafeSign = 1f;

    protected bool Enraged => maxHealth > 0f && CurrentHealth / maxHealth <= enrageBelowHealth;
    protected int CurrentProjectileCount => projectilesPerShot + (Enraged ? enrageExtraProjectiles : 0);
    protected float SpreadAngle => spreadAngle;
    float CurrentInterval => Enraged ? shootInterval * enrageIntervalMultiplier : shootInterval;

    public override void Initialize(EnemyData enemyData, Transform player, float healthMult, float damageMult)
    {
        base.Initialize(enemyData, player, healthMult, damageMult);
        shootTimer = shootInterval;
        strafeTimer = strafeSwitchSeconds;
        strafeSign = Random.value < 0.5f ? -1f : 1f;
    }

    // ---------- Movimiento: mantener distancia ----------
    protected override void Move()
    {
        Vector2 toPlayer = (Vector2)target.position - rb.position;
        float dist = toPlayer.magnitude;
        Vector2 dirToPlayer = dist > 0.001f ? toPlayer / dist : Vector2.right;

        Vector2 dir;
        float speed = moveSpeed;

        if (dist > preferredDistance + distanceTolerance)
        {
            dir = dirToPlayer;                                  // muy lejos: acercarse
        }
        else if (dist < preferredDistance - distanceTolerance)
        {
            dir = -dirToPlayer;                                 // muy cerca: alejarse (mas lento)
            speed *= retreatSpeedFactor;
        }
        else
        {
            strafeTimer -= Time.fixedDeltaTime;                 // a buena distancia: rodear
            if (strafeTimer <= 0f)
            {
                strafeSign = -strafeSign;
                strafeTimer = strafeSwitchSeconds;
            }
            dir = new Vector2(-dirToPlayer.y, dirToPlayer.x) * strafeSign;
            speed *= 0.7f;
        }

        rb.linearVelocity = dir * speed;

        // Siempre mira hacia el jugador
        if (spriteRenderer != null && Mathf.Abs(dirToPlayer.x) > 0.01f)
            spriteRenderer.flipX = dirToPlayer.x < 0f;
    }

    // ---------- Disparo ----------
    void Update()
    {
        if (IsDead || target == null) return;
        var gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;

        shootTimer -= Time.deltaTime;
        if (shootTimer > 0f) return;

        if (Vector2.Distance(transform.position, target.position) > shootRange) return; // espera a estar en rango

        Shoot();
        shootTimer = CurrentInterval;
    }

    protected virtual void Shoot()
    {
        Vector2 origin = transform.position;
        Vector2 dir = ((Vector2)target.position - origin).normalized;
        int n = projectilesPerShot + (Enraged ? enrageExtraProjectiles : 0);

        for (int i = 0; i < n; i++)
        {
            float offset = (i - (n - 1) / 2f) * spreadAngle;   // abanico centrado en el jugador
            Vector2 d = WeaponUtil.Rotate(dir, offset);
            EnemyProjectile.Spawn(origin, d, projectileSpeed, projectileDamage,
                projectileRadius, acidColor, projectilePrefab);
        }
    }
}