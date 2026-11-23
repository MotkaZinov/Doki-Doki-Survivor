using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>HUD superior: vida, nivel, XP, monedas, puntos y temporizador.</summary>
public class HUDController : MonoBehaviour
{
    [Header("Barras")]
    [SerializeField] Slider healthBar;
    [SerializeField] Slider xpBar;

    [Header("Textos (TextMeshPro)")]
    [SerializeField] TMP_Text healthText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] TMP_Text coinsText;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timerText;

    GameManager gm;

    void Start()
    {
        gm = GameManager.Instance;
        gm.Player.OnHealthChanged += UpdateHealth;
        gm.OnXpChanged += UpdateXp;
        gm.OnCoinsChanged += c => SetText(coinsText, $"Runas: {c}");
        gm.OnScoreChanged += s => SetText(scoreText, $"Puntos: {s}");
        gm.OnLevelUp += l => SetText(levelText, $"Lvl. {l}");

        // valores iniciales
        UpdateHealth(gm.Player.CurrentHealth, gm.Player.maxHealth);
        UpdateXp(gm.Xp, gm.XpToNext);
        SetText(coinsText, "Runas: 0");
        SetText(scoreText, "Puntos: 0");
        SetText(levelText, $"Lvl. {gm.Stats.level}");
    }

    void Update()
    {
        if (gm == null) return;
        int s = Mathf.CeilToInt(gm.Remaining);
        SetText(timerText, $"{s / 60:00}:{s % 60:00}");
    }

    void UpdateHealth(float current, float max)
    {
        if (healthBar != null) { healthBar.maxValue = max; healthBar.value = current; }
        SetText(healthText, $"{Mathf.CeilToInt(current)}/{Mathf.CeilToInt(max)}");
    }

    void UpdateXp(int xp, int needed)
    {
        if (xpBar != null) { xpBar.maxValue = needed; xpBar.value = xp; }
    }

    static void SetText(TMP_Text t, string value)
    {
        if (t != null) t.text = value;
    }
}