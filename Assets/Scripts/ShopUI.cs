using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ShopOffer
{
    public string title;
    public string description;
    public Sprite icon;
    public int cost;
    public bool purchased;
    public Action apply;
    public Func<bool> canBuy;
}

/// <summary>
/// Tienda que se abre al subir de nivel (ANTES del panel de mejoras).
/// Ofrece 3 cosas al azar: armas nuevas o mejoras de armas que ya tienes.
/// Se paga con runas; puedes comprar todas las que te alcancen y luego pulsar Continuar.
/// Poner en un objeto SIEMPRE ACTIVO (el Canvas); 'panel' es un hijo desactivado.
/// </summary>
public class ShopUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button[] optionButtons;   // 3 botones
    [SerializeField] TMP_Text[] optionLabels;  // 1 texto por boton, mismo orden
    [SerializeField] Image[] optionIcons;      // opcional
    [SerializeField] TMP_Text balanceText;
    [SerializeField] Button continueButton;
    [SerializeField] LevelUpUI levelUpUI;
    [Tooltip("Armas que pueden aparecer a la venta (sin incluir la inicial)")]
    [SerializeField] List<WeaponData> weaponPool = new List<WeaponData>();

    GameManager gm;
    WeaponInventory inventory;
    readonly List<ShopOffer> offers = new List<ShopOffer>();

    void Awake() => panel.SetActive(false);

    void Start()
    {
        gm = GameManager.Instance;
        inventory = gm.Player.GetComponent<WeaponInventory>();
        if (inventory == null) Debug.LogError("ShopUI: el Player no tiene WeaponInventory.", this);

        if (levelUpUI != null) levelUpUI.OpenOnLevelUp = false; // la tienda abre el panel despues

        gm.OnLevelUp += OnLevelUp;
        gm.OnCoinsChanged += _ => { if (panel.activeSelf) Refresh(); };
        continueButton.onClick.AddListener(Close);
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int idx = i;
            optionButtons[i].onClick.AddListener(() => Buy(idx));
        }
    }

    void OnDestroy()
    {
        if (gm != null) gm.OnLevelUp -= OnLevelUp;
    }

#if UNITY_EDITOR
    // Atajo de pruebas: K = +50 runas
    void Update()
    {
        if (gm != null && Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame)
            gm.AddCoins(50);
    }
#endif

    // ------------------------------------------------------------
    void OnLevelUp(int level)
    {
        offers.Clear();
        if (inventory != null) offers.AddRange(PickOffers(optionButtons.Length));

        if (offers.Count == 0) { Close(); return; } // nada que vender: pasamos directo a las mejoras

        panel.SetActive(true);
        Refresh();
    }

    List<ShopOffer> PickOffers(int amount)
    {
        var candidates = new List<ShopOffer>();

        // Armas nuevas
        if (inventory.HasFreeSlot)
            foreach (var d in weaponPool)
                if (d != null && !inventory.Has(d)) candidates.Add(NewWeaponOffer(d));

        // Mejoras de armas que ya tienes
        foreach (var w in inventory.Weapons)
            foreach (WeaponStat s in Enum.GetValues(typeof(WeaponStat)))
                if (w.GetLevel(s) < w.GetMaxLevel(s)) candidates.Add(UpgradeOffer(w, s));

        for (int i = candidates.Count - 1; i > 0; i--) // mezclar
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }
        return candidates.GetRange(0, Mathf.Min(amount, candidates.Count));
    }

    ShopOffer NewWeaponOffer(WeaponData d)
    {
        return new ShopOffer
        {
            title = "Nueva arma: " + d.weaponName,
            description = d.description,
            icon = d.icon,
            cost = d.price,
            canBuy = () => inventory.HasFreeSlot && !inventory.Has(d),
            apply = () => inventory.AddWeapon(d)
        };
    }

    ShopOffer UpgradeOffer(WeaponBase w, WeaponStat s)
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

        return new ShopOffer
        {
            title = title,
            description = $"{desc}  (Nv. {level + 1}/{max})",
            icon = d.icon,
            cost = d.upgradeBaseCost * (level + 1) * (s == WeaponStat.Count ? 2 : 1),
            apply = () => w.Upgrade(s)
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

    // ------------------------------------------------------------
    void Buy(int index)
    {
        if (index >= offers.Count) return;
        var o = offers[index];
        if (o.purchased || (o.canBuy != null && !o.canBuy())) return;
        if (!gm.TrySpendCoins(o.cost)) return;

        o.apply();
        o.purchased = true;
        Refresh();
    }

    void Refresh()
    {
        if (balanceText != null) balanceText.text = "Runas: " + gm.CoinBalance;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            bool has = i < offers.Count;
            optionButtons[i].gameObject.SetActive(has);
            if (!has) continue;

            var o = offers[i];
            bool affordable = gm.CoinBalance >= o.cost;
            bool allowed = o.canBuy == null || o.canBuy();
            optionButtons[i].interactable = !o.purchased && affordable && allowed;

            if (o.purchased)
                optionLabels[i].text = $"{o.title}\n<size=60%><color=#9BE564>COMPRADO</color></size>";
            else
            {
                string color = affordable ? "#FFD54F" : "#FF6B6B";
                optionLabels[i].text =
                    $"{o.title}\n<size=60%>{o.description}</size>\n<size=70%><color={color}>{o.cost} runas</color></size>";
            }

            if (optionIcons != null && i < optionIcons.Length && optionIcons[i] != null)
            {
                optionIcons[i].sprite = o.icon;
                optionIcons[i].enabled = o.icon != null;
            }
        }
    }

    void Close()
    {
        panel.SetActive(false);
        if (levelUpUI != null) levelUpUI.Open();
        else gm.ResumeAfterLevelUp();
    }
}
