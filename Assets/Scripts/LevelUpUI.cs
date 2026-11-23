using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Una mejora con niveles, estilo Vampire Survivors.</summary>
public class UpgradeOption
{
    public string title;
    public int maxLevel = 5;
    public bool showLevel = true;                       // false para mejoras repetibles (curacion)
    public Func<int, string> describe;                  // texto segun el nivel que se va a obtener
    public Action<PlayerController, PlayerAttack> apply;
    public Func<PlayerController, PlayerAttack, bool> isAvailable;

    public int CurrentLevel { get; set; }
    public bool IsMaxed => CurrentLevel >= maxLevel;
}

/// <summary>
/// Pantalla de mejoras al subir de nivel: ofrece hasta 3 opciones al azar.
/// Poner en un objeto SIEMPRE ACTIVO (el Canvas); 'panel' es un hijo desactivado.
/// Para agregar mejoras: añade una entrada en BuildPool().
/// </summary>
public class LevelUpUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button[] optionButtons;   // 3 botones
    [SerializeField] TMP_Text[] optionLabels;  // 1 texto por boton, mismo orden

    readonly List<UpgradeOption> pool = new List<UpgradeOption>();

    void Awake()
    {
        BuildPool();
        panel.SetActive(false);
    }

    void Start() => GameManager.Instance.OnLevelUp += Show;

    void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnLevelUp -= Show;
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
    //  LISTA DE MEJORAS  (aqui agregas/editas)
    // ------------------------------------------------------------
    void BuildPool()
    {
        pool.Add(new UpgradeOption
        {
            title = "Garras afiladas", maxLevel = 6,
            describe = lv => "+25% de dano",
            apply = (p, a) => a.damage *= 1.25f
        });

        pool.Add(new UpgradeOption
        {
            title = "Patitas veloces", maxLevel = 5,
            describe = lv => "Ataca 12% mas rapido",
            apply = (p, a) => a.cooldown = Mathf.Max(0.2f, a.cooldown * 0.88f)
        });

        pool.Add(new UpgradeOption
        {
            title = "Golpe multiple", maxLevel = 7,
            describe = lv => $"Ataca en {lv + 1} direcciones",
            apply = (p, a) => a.directions = Mathf.Min(8, a.directions + 1),
            isAvailable = (p, a) => a.directions < 8
        });

        pool.Add(new UpgradeOption
        {
            title = "Doble zarpazo", maxLevel = 3,
            describe = lv => $"{lv + 1} golpes por ataque",
            apply = (p, a) => a.attacksPerCycle += 1
        });

        pool.Add(new UpgradeOption
        {
            title = "Zarpazo amplio", maxLevel = 4,
            describe = lv => "+15% de area de golpe",
            apply = (p, a) => a.hitRadius *= 1.15f
        });

        pool.Add(new UpgradeOption
        {
            title = "Pelaje grueso", maxLevel = 5,
            describe = lv => "+20 de vida maxima",
            apply = (p, a) => p.IncreaseMaxHealth(20f)
        });

        pool.Add(new UpgradeOption
        {
            title = "Saltos agiles", maxLevel = 5,
            describe = lv => "+10% de velocidad",
            apply = (p, a) => p.moveSpeed *= 1.1f
        });

        // Siempre disponible: asi nunca se quedan los botones vacios.
        pool.Add(new UpgradeOption
        {
            title = "Zanahoria curativa", maxLevel = int.MaxValue, showLevel = false,
            describe = lv => "Recupera 30 de vida",
            apply = (p, a) => p.Heal(30f),
            isAvailable = (p, a) => p.CurrentHealth < p.maxHealth
        });
    }

    // ------------------------------------------------------------
    //  PANEL
    // ------------------------------------------------------------
    void Show(int level)
    {
        var player = GameManager.Instance.Player;
        var attack = player.GetComponent<PlayerAttack>();

        var available = pool.FindAll(o => !o.IsMaxed && (o.isAvailable == null || o.isAvailable(player, attack)));

        // Mezclar (Fisher-Yates)
        for (int i = available.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (available[i], available[j]) = (available[j], available[i]);
        }

        // Si no hay nada que ofrecer, seguimos jugando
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
            optionButtons[i].onClick.AddListener(() => Choose(opt, player, attack));
        }
        panel.SetActive(true);
    }

    void Choose(UpgradeOption opt, PlayerController player, PlayerAttack attack)
    {
        opt.apply(player, attack);
        opt.CurrentLevel++;
        panel.SetActive(false);
        GameManager.Instance.ResumeAfterLevelUp();
    }
}