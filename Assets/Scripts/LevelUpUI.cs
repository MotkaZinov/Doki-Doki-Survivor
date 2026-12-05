using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>Una oferta del menu (arma nueva, mejora de arma o mejora del personaje).</summary>
public class MenuOffer
{
    public string title;
    public string description;
    public Sprite icon;
    public int cost;
    public bool purchased;
    public Action apply;
    public Func<bool> canBuy;
}

/// <summary>Una mejora del personaje con niveles.</summary>
public class UpgradeOption
{
    public string title;
    public Sprite icon;
    public int maxLevel = 5;
    public bool showLevel = true;
    public float costFactor = 1f;                       // multiplica el costo base
    public Func<int, string> describe;
    public Action<PlayerController, PlayerStats> apply;
    public Func<PlayerController, PlayerStats, bool> isAvailable;

    public int CurrentLevel { get; set; }
    public bool IsMaxed => CurrentLevel >= maxLevel;
}

/// <summary>
/// MENU UNICO al subir de nivel: 3 ofertas AL AZAR mezclando armas nuevas, mejoras de armas
/// y mejoras del personaje. Todo se paga con runas; compras lo que te alcance y pulsas Continuar.
/// </summary>
public class LevelUpUI : MonoBehaviour
{
    [SerializeField] GameObject panel;

    [Header("Las 3 ofertas (mezcla de armas y personaje)")]
    [FormerlySerializedAs("characterButtons"), FormerlySerializedAs("optionButtons"), SerializeField] Button[] offerButtons;
    [FormerlySerializedAs("characterLabels"), FormerlySerializedAs("optionLabels"), SerializeField] TMP_Text[] offerLabels;
    [FormerlySerializedAs("weaponIcons"), SerializeField] Image[] offerIcons;   // opcional

    [Header("Que puede salir")]
    [Tooltip("Armas que pueden aparecer a la venta (sin incluir la inicial)")]
    [SerializeField] List<WeaponData> weaponPool = new List<WeaponData>();
    [Tooltip("Probabilidad de que cada oferta sea una mejora del personaje (el resto serian armas). 0.4 = 40%")]
    [Range(0f, 1f)] [SerializeField] float characterOfferChance = 0.4f;
    [Tooltip("Costo base en runas de las mejoras del personaje. 0 = gratis. Se multiplica por el nivel siguiente.")]
    [SerializeField] int characterUpgradeBaseCost = 10;

    [Header("Iconos de las mejoras del personaje (opcional)")]
    [SerializeField] Sprite iconMaxHealth;      // Pelaje grueso
    [SerializeField] Sprite iconHeal;           // Zanahoria curativa
    [SerializeField] Sprite iconGlobalDamage;   // Garras de acero
    [SerializeField] Sprite iconGlobalRange;    // Mirada de aguila
    [SerializeField] Sprite iconAttackSpeed;    // Ritmo veloz
    [SerializeField] Sprite iconMoveSpeed;      // Saltos agiles

    [Header("Comun")]
    [SerializeField] TMP_Text balanceText;
    [SerializeField] Button continueButton;

    [Header("Sonidos (opcional - elige tus clips)")]
    [Tooltip("Suena al subir de nivel, cuando se abre el menu")]
    [SerializeField] AudioClip levelUpSound;
    [Tooltip("Suena al comprar/elegir una oferta")]
    [SerializeField] AudioClip chooseSound;
    [Tooltip("Suena al pulsar Continuar")]
    [SerializeField] AudioClip continueSound;
    [Range(0f, 1f)] [SerializeField] float sfxVolume = 0.8f;

    GameManager gm;
    WeaponInventory inventory;
    readonly List<UpgradeOption> pool = new List<UpgradeOption>();
    readonly List<MenuOffer> offers = new List<MenuOffer>();

    void Awake()
    {
        BuildPool();
        panel.SetActive(false);
    }

    void Start()
    {
        gm = GameManager.Instance;
        inventory = gm.Player.GetComponent<WeaponInventory>();
        if (inventory == null) Debug.LogError("LevelUpUI: el Player no tiene WeaponInventory.", this);

        gm.OnLevelUp += HandleLevelUp;
        gm.OnCoinsChanged += _ => { if (panel.activeSelf) Refresh(); };
        continueButton.onClick.AddListener(Close);

        for (int i = 0; i < offerButtons.Length; i++)
        {
            int idx = i;
            offerButtons[i].onClick.AddListener(() => Buy(idx));
        }
    }

    void OnDestroy()
    {
        if (gm != null) gm.OnLevelUp -= HandleLevelUp;
    }

#if UNITY_EDITOR
    // Atajos de pruebas: L = subir de nivel, K = +50 runas
    void Update()
    {
        if (gm == null || Keyboard.current == null) return;
        if (gm.State == GameState.Playing && Keyboard.current.lKey.wasPressedThisFrame) gm.AddXp(gm.XpToNext);
        if (Keyboard.current.kKey.wasPressedThisFrame) gm.AddCoins(50);
    }
#endif

    // ------------------------------------------------------------
    //  MEJORAS DEL PERSONAJE (aqui agregas/editas)
    // ------------------------------------------------------------
    void BuildPool()
    {
        pool.Add(new UpgradeOption
        {
            title = "Pelaje grueso", icon = iconMaxHealth, maxLevel = 5,
            describe = lv => "+20 de vida maxima",
            apply = (p, s) => p.IncreaseMaxHealth(20f)
        });

        pool.Add(new UpgradeOption
        {
            title = "Zanahoria curativa", icon = iconHeal, maxLevel = int.MaxValue, showLevel = false, costFactor = 0.6f,
            describe = lv => "Recupera 30 de vida",
            apply = (p, s) => p.Heal(30f),
            isAvailable = (p, s) => p.CurrentHealth < p.maxHealth
        });

        pool.Add(new UpgradeOption
        {
            title = "Garras de acero", icon = iconGlobalDamage, maxLevel = 8,
            describe = lv => "+15% de dano en TODAS las armas",
            apply = (p, s) => s.damageMultiplier *= 1.15f
        });

        pool.Add(new UpgradeOption
        {
            title = "Mirada de aguila", icon = iconGlobalRange, maxLevel = 5,
            describe = lv => "+12% de rango en TODAS las armas",
            apply = (p, s) => s.rangeMultiplier *= 1.12f
        });

        pool.Add(new UpgradeOption
        {
            title = "Ritmo veloz", icon = iconAttackSpeed, maxLevel = 5,
            describe = lv => "Todas las armas atacan 8% mas rapido",
            apply = (p, s) => s.cooldownMultiplier *= 0.92f
        });

        pool.Add(new UpgradeOption
        {
            title = "Saltos agiles", icon = iconMoveSpeed, maxLevel = 5,
            describe = lv => "+10% de velocidad de movimiento",
            apply = (p, s) => p.moveSpeed *= 1.1f
        });
    }

    void HandleLevelUp(int level)
    {
        GameSfx.Play(levelUpSound, sfxVolume);
        Open();
    }

    public void Open()
    {
        offers.Clear();
        offers.AddRange(PickOffers(offerButtons.Length));

        if (offers.Count == 0)
        {
            gm.ResumeAfterLevelUp(); // no hay nada que ofrecer
            return;
        }

        panel.SetActive(true);
        Refresh();
    }

    void Close()
    {
        GameSfx.Play(continueSound, sfxVolume);
        panel.SetActive(false);
        gm.ResumeAfterLevelUp();
    }

   
    List<MenuOffer> PickOffers(int amount)
    {
        var weaponC = inventory != null ? BuildWeaponCandidates() : new List<MenuOffer>();
        var charC = BuildCharacterCandidates();
        var result = new List<MenuOffer>();

        while (result.Count < amount && (weaponC.Count > 0 || charC.Count > 0))
        {
            bool wantCharacter = UnityEngine.Random.value < characterOfferChance;

            List<MenuOffer> source;
            if (wantCharacter && charC.Count > 0) source = charC;
            else if (weaponC.Count > 0) source = weaponC;
            else source = charC;

            int i = UnityEngine.Random.Range(0, source.Count);
            result.Add(source[i]);
            source.RemoveAt(i);
        }
        return result;
    }

    List<MenuOffer> BuildWeaponCandidates()
    {
        var list = new List<MenuOffer>();

        if (inventory.HasFreeSlot)
            foreach (var d in weaponPool)
                if (d != null && !inventory.Has(d)) list.Add(NewWeaponOffer(d));

        foreach (var w in inventory.Weapons)
            foreach (WeaponStat s in Enum.GetValues(typeof(WeaponStat)))
                if (w.GetLevel(s) < w.GetMaxLevel(s)) list.Add(WeaponUpgradeOffer(w, s));

        return list;
    }

    List<MenuOffer> BuildCharacterCandidates()
    {
        var player = gm.Player;
        var stats = player.GetComponent<PlayerStats>();
        var list = new List<MenuOffer>();

        foreach (var opt in pool)
        {
            if (opt.IsMaxed || (opt.isAvailable != null && !opt.isAvailable(player, stats))) continue;
            list.Add(CharacterOffer(opt, player, stats));
        }
        return list;
    }

    MenuOffer NewWeaponOffer(WeaponData d)
    {
        return new MenuOffer
        {
            title = "Nueva arma: " + d.weaponName,
            description = d.description,
            icon = d.icon,
            cost = d.price,
            canBuy = () => inventory.HasFreeSlot && !inventory.Has(d),
            apply = () => inventory.AddWeapon(d)
        };
    }

    MenuOffer WeaponUpgradeOffer(WeaponBase w, WeaponStat s)
    {
        int level = w.GetLevel(s);
        int max = w.GetMaxLevel(s);
        var d = w.Data;
        string title, desc;

        switch (s)
        {
            case WeaponStat.Damage:
                title = d.weaponName + ": mas dano";
                desc = $"+{Mathf.RoundToInt(d.damageStep * 100)}% de dano";
                break;
            case WeaponStat.Speed:
                title = d.weaponName + ": mas rapido";
                desc = $"-{Mathf.RoundToInt(d.speedStep * 100)}% de espera";
                break;
            case WeaponStat.Range:
                title = d.weaponName + ": mas rango";
                desc = $"+{Mathf.RoundToInt(d.rangeStep * 100)}% de rango";
                break;
            default:
                title = d.weaponName + ": +1 " + CountNoun(d.kind);
                desc = "Mas ataques a la vez";
                break;
        }

        return new MenuOffer
        {
            title = title,
            description = $"{desc}  (Nv. {level + 1}/{max})",
            icon = d.icon,
            cost = d.upgradeBaseCost * (level + 1) * (s == WeaponStat.Count ? 2 : 1),
            apply = () => w.Upgrade(s)
        };
    }

    MenuOffer CharacterOffer(UpgradeOption opt, PlayerController player, PlayerStats stats)
    {
        int next = opt.CurrentLevel + 1;
        int levelMult = opt.showLevel ? next : 1;
        string desc = opt.describe(opt.CurrentLevel);
        if (opt.showLevel) desc += $"  (Nv. {next}/{opt.maxLevel})";

        return new MenuOffer
        {
            title = opt.title,
            description = desc,
            icon = opt.icon,
            cost = Mathf.RoundToInt(characterUpgradeBaseCost * opt.costFactor * levelMult),
            apply = () => { opt.apply(player, stats); opt.CurrentLevel++; }
        };
    }

    static string CountNoun(WeaponKind k)
    {
        switch (k)
        {
            case WeaponKind.Melee: return "direccion";
            case WeaponKind.Projectile: return "proyectil";
            case WeaponKind.Orbit: return "orbe";
            case WeaponKind.Pulse: return "onda";
            case WeaponKind.Boomerang: return "boomerang";
            default: return "hacha";
        }
    }

   
    void Buy(int index)
    {
        if (index >= offers.Count) return;
        var o = offers[index];
        if (o.purchased || (o.canBuy != null && !o.canBuy())) return;
        if (!gm.TrySpendCoins(o.cost)) return;

        o.apply();
        o.purchased = true;
        GameSfx.Play(chooseSound, sfxVolume);
        Refresh();
    }

    void Refresh()
    {
        if (balanceText != null) balanceText.text = "Runas: " + gm.CoinBalance;

        for (int i = 0; i < offerButtons.Length; i++)
        {
            bool has = i < offers.Count;
            offerButtons[i].gameObject.SetActive(has);
            if (!has) continue;

            var o = offers[i];
            bool affordable = gm.CoinBalance >= o.cost;
            bool allowed = o.canBuy == null || o.canBuy();
            offerButtons[i].interactable = !o.purchased && affordable && allowed;

            if (o.purchased)
            {
                offerLabels[i].text = $"{o.title}\n<size=60%><color=#9BE564>COMPRADO</color></size>";
            }
            else
            {
                string price = o.cost == 0
                    ? "<color=#9BE564>GRATIS</color>"
                    : $"<color={(affordable ? "#FFD54F" : "#FF6B6B")}>{o.cost} runas</color>";
                offerLabels[i].text = $"{o.title}\n<size=60%>{o.description}</size>\n<size=70%>{price}</size>";
            }

            if (offerIcons != null && i < offerIcons.Length && offerIcons[i] != null)
            {
                offerIcons[i].sprite = o.icon;
                offerIcons[i].preserveAspect = true;
                offerIcons[i].enabled = o.icon != null;
            }
        }
    }
}