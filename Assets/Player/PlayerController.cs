using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 4f;
    [SerializeField] float invulnerabilitySeconds = 0.3f;
    [SerializeField] SpriteRenderer spriteRenderer;

    public float CurrentHealth { get; private set; }
    public Vector2 LastMoveDir { get; private set; } = Vector2.right;
    public bool IsDead { get; private set; }

    public event Action<float, float> OnHealthChanged; // (actual, max)
    public event Action OnDied;

    Rigidbody2D rb;
    InputAction moveAction;
    Vector2 input;
    float invulnerableUntil;

    // ===== Ralentizacion (telaranas, etc.) =====
    [Header("Ralentizacion (telaranas, etc.)")]
    [SerializeField] Color slowTint = new Color(0.75f, 0.85f, 1f, 1f);
    float slowFactor = 1f;
    float slowTimer;
    Color baseColor = Color.white;

    // ===== Feedback de dano (color + GameSfx con cooldown) =====
    [Header("Feedback de dano")]
    [SerializeField] Color damageTint = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] float damageFlashDuration = 0.25f;
    [Tooltip("Sonido al recibir dano (se reproduce via GameSfx para respetar los sliders)")]
    [SerializeField] AudioClip damageClip;
    [Range(0f, 1f)] [SerializeField] float damageVolume = 0.8f;
    [SerializeField] float damageSoundCooldown = 0.5f;
    [SerializeField] float damagePitchVariation = 0.1f;

    float damageFlashTimer;
    float nextDamageSoundTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) baseColor = spriteRenderer.color;
        CurrentHealth = maxHealth;

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
    }

    void OnEnable() => moveAction.Enable();
    void OnDisable() => moveAction.Disable();
    void Start() => OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

    void Update()
    {
        TickSlow();
        TickDamageFlash();
        RefreshVisualColor();

        if (IsDead) { input = Vector2.zero; return; }
        input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        if (input.sqrMagnitude > 0.01f)
        {
            LastMoveDir = input.normalized;
            if (spriteRenderer != null && Mathf.Abs(input.x) > 0.01f)
                spriteRenderer.flipX = input.x > 0f;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = IsDead ? Vector2.zero : input * moveSpeed * (slowTimer > 0f ? slowFactor : 1f);
    }

    void TickSlow()
    {
        if (slowTimer <= 0f) return;
        slowTimer -= Time.deltaTime;
        if (slowTimer <= 0f)
            slowFactor = 1f;
    }

    void TickDamageFlash()
    {
        if (damageFlashTimer <= 0f) return;
        damageFlashTimer -= Time.deltaTime;
        if (damageFlashTimer < 0f)
            damageFlashTimer = 0f;
    }

    void RefreshVisualColor()
    {
        if (spriteRenderer == null) return;

        if (damageFlashTimer > 0f)
            spriteRenderer.color = damageTint;
        else if (slowTimer > 0f)
            spriteRenderer.color = slowTint;
        else
            spriteRenderer.color = baseColor;
    }

    /// <summary>
    /// Ralentiza al jugador. factor 0.5 = a la mitad de velocidad.
    /// Si ya esta ralentizado se queda el efecto mas fuerte y el tiempo mas largo.
    /// </summary>
    public void ApplySlow(float factor, float seconds)
    {
        if (IsDead) return;
        factor = Mathf.Clamp(factor, 0.1f, 1f);
        slowFactor = slowTimer > 0f ? Mathf.Min(slowFactor, factor) : factor;
        slowTimer = Mathf.Max(slowTimer, seconds);
        RefreshVisualColor();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || Time.time < invulnerableUntil) return;
        invulnerableUntil = Time.time + invulnerabilitySeconds;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        damageFlashTimer = Mathf.Max(damageFlashTimer, damageFlashDuration);
        TryPlayDamageSound();
        RefreshVisualColor();

        if (CurrentHealth <= 0f)
        {
            IsDead = true;
            damageFlashTimer = 0f;
            RefreshVisualColor();
            OnDied?.Invoke();
        }
    }

    void TryPlayDamageSound()
    {
        if (damageClip == null) return;
        if (Time.time < nextDamageSoundTime) return;

        nextDamageSoundTime = Time.time + Mathf.Max(0f, damageSoundCooldown);
        GameSfx.Play(damageClip, damageVolume, damagePitchVariation, damageSoundCooldown);
    }

    // Para perks / habilidades
    public void Heal(float amount)
    {
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        CurrentHealth += amount;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}