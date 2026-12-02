using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Una mejora global con niveles, estilo Vampire Survivors.</summary>
public class UpgradeOption
{
    public string title;
    public int maxLevel = 5;
    public bool showLevel = true;
    public Func<int, string> describe;
    public Action<PlayerController, PlayerStats> apply;
    public Func<PlayerController, PlayerStats, bool> isAvailable;

    public int CurrentLevel { get; set; }
    public bool IsMaxed => CurrentLevel >= maxLevel;
}

/// <summary>
/// Panel de mejoras GLOBALES (gratis), 3 opciones al azar. Se abre despues de la tienda.
/// Poner en un objeto SIEMPRE ACTIVO (el Canvas); 'panel' es un hijo desactivado.
/// Para agregar mejoras: añade una entrada en BuildPool().
/// </summary>
public class LevelUpUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button[] optionButtons;   // 3 botones
    [SerializeField] TMP_Text[] optionLabels;  // 1 texto por boton, mismo orden

    [Tooltip("Si es true se abre solo al subir de nivel. ShopUI lo apaga porque lo abre despues de la tienda.")]
    public bool OpenOnLevelUp = true;

    readonly List<UpgradeOption> pool = new List<UpgradeOption>();

    void Awake()
    {
        BuildPool();
        panel.SetActive(false);
    }

    void Start() => GameManager.Instance.OnLevelUp += HandleLevelUp;

    void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnLevelUp -= HandleLevelUp;
    }

    void HandleLevelUp(int level)
    {
        if (OpenOnLevelUp) Open();
    }

#if UNITY_EDITOR
    // Atajo de pruebas: presiona L para subir de nivel al instante.
    void Update()
    {
        var gm = GameManager.Instance;
        if (gm != null && gm.State == GameState.Playing &&
            Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame)
            gm.AddXp(gm.XpToNext);
    }
#endif

    // ------------------------------------------------------------
    //  MEJORAS GLOBALES (aqui agregas/editas)
    // ------------------------------------------------------------
    void BuildPool()
    {
        pool.Add(new UpgradeOption
        {
            title = "Pelaje grueso", maxLevel = 5,
            describe = lv => "+20 de vida maxima",
            apply = (p, s) => p.IncreaseMaxHealth(20f)
        });

        pool.Add(new UpgradeOption
        {
            title = "Zanahoria curativa", maxLevel = int.MaxValue, showLevel = false,
            describe = lv => "Recupera 30 de vida",
            apply = (p, s) => p.Heal(30f),
            isAvailable = (p, s) => p.CurrentHealth < p.maxHealth
        });

        pool.Add(new UpgradeOption
        {
            title = "Garras de acero", maxLevel = 8,
            describe = lv => "+15% de dano en TODAS las armas",
            apply = (p, s) => s.damageMultiplier *= 1.15f
        });

        pool.Add(new UpgradeOption
        {
            title = "Mirada de aguila", maxLevel = 5,
            describe = lv => "+12% de rango en TODAS las armas",
            apply = (p, s) => s.rangeMultiplier *= 1.12f
        });

        pool.Add(new UpgradeOption
        {
            title = "Ritmo veloz", maxLevel = 5,
            describe = lv => "Todas las armas atacan 8% mas rapido",
            apply = (p, s) => s.cooldownMultiplier *= 0.92f
        });

        pool.Add(new UpgradeOption
        {
            title = "Saltos agiles", maxLevel = 5,
            describe = lv => "+10% de velocidad de movimiento",
            apply = (p, s) => p.moveSpeed *= 1.1f
        });
    }

    // ------------------------------------------------------------
    //  PANEL
    // ------------------------------------------------------------
    public void Open()
    {
        var player = GameManager.Instance.Player;
        var stats = player.GetComponent<PlayerStats>();

        var available = pool.FindAll(o => !o.IsMaxed && (o.isAvailable == null || o.isAvailable(player, stats)));

        for (int i = available.Count - 1; i > 0; i--) // mezclar
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (available[i], available[j]) = (available[j], available[i]);
        }

        if (available.Count == 0) { GameManager.Instance.ResumeAfterLevelUp(); return; }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool has = i < available.Count;
            optionButtons[i].gameObject.SetActive(has);
            if (!has) continue;

            UpgradeOption opt = available[i];
            int nextLevel = opt.CurrentLevel + 1;
            string levelTag = !opt.showLevel ? "" :
                (opt.CurrentLevel == 0 ? "  <color=#FFD54F>NUEVA</color>" : $"  Nv. {nextLevel}");

            optionLabels[i].text = $"{opt.title}{levelTag}\n<size=60%>{opt.describe(opt.CurrentLevel)}</size>";
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => Choose(opt, player, stats));
        }
        panel.SetActive(true);
    }

    void Choose(UpgradeOption opt, PlayerController player, PlayerStats stats)
    {
        opt.apply(player, stats);
        opt.CurrentLevel++;
        panel.SetActive(false);
        GameManager.Instance.ResumeAfterLevelUp();
    }
}