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

    // ===== NUEVO (1/5): ralentizacion (telaranas, etc.) =====
    [Header("Ralentizacion (telaranas, etc.)")]
    [SerializeField] Color slowTint = new Color(0.75f, 0.85f, 1f, 1f);
    float slowFactor = 1f;
    float slowTimer;
    Color baseColor = Color.white;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) baseColor = spriteRenderer.color;   // NUEVO (2/5)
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
        TickSlow();                                                      // NUEVO (3/5)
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
        // NUEVO (4/5): se multiplica por la ralentizacion
        rb.linearVelocity = IsDead ? Vector2.zero : input * moveSpeed * (slowTimer > 0f ? slowFactor : 1f);
    }

    // ===== NUEVO (5/5): metodos de ralentizacion =====
    void TickSlow()
    {
        if (slowTimer <= 0f) return;
        slowTimer -= Time.deltaTime;
        if (slowTimer <= 0f)
        {
            slowFactor = 1f;
            if (spriteRenderer != null) spriteRenderer.color = baseColor;
        }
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
        if (spriteRenderer != null) spriteRenderer.color = slowTint;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || Time.time < invulnerableUntil) return;
        invulnerableUntil = Time.time + invulnerabilitySeconds;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        if (CurrentHealth <= 0f) { IsDead = true; OnDied?.Invoke(); }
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