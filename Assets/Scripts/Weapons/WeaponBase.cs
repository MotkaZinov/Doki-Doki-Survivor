using UnityEngine;

public enum WeaponStat { Damage, Speed, Range, Count }

/// <summary>
/// Base de todas las armas. Calcula los stats finales a partir de:
/// datos base (WeaponData) + niveles comprados en la tienda + multiplicadores globales (PlayerStats).
/// </summary>
public abstract class WeaponBase : MonoBehaviour
{
    public WeaponData Data { get; private set; }

    public int damageLevel, speedLevel, rangeLevel, countLevel;

    protected WeaponInventory inv;
    protected PlayerController player;
    protected PlayerStats stats;
    protected float timer;

    public float Damage => Data.damage * (1f + Data.damageStep * damageLevel) * stats.damageMultiplier;

    public float Cooldown =>
        Mathf.Max(0.12f, Data.cooldown * Mathf.Pow(1f - Data.speedStep, speedLevel) * stats.cooldownMultiplier);

    /// <summary>Cuanto mas rapido va el arma respecto a su base (1 = igual).</summary>
    public float SpeedFactor => Data.cooldown / Cooldown;

    public float Range => Data.range * (1f + Data.rangeStep * rangeLevel) * stats.rangeMultiplier;

    public int Count => Mathf.Max(1, Data.count + countLevel);

    public void Init(WeaponData data, WeaponInventory inventory)
    {
        Data = data;
        inv = inventory;
        player = inventory.Player;
        stats = inventory.Stats;
        OnInit();
    }

    protected virtual void OnInit() { }

    protected virtual void Update()
    {
        if (Data == null) return;
        var gm = GameManager.Instance;
        if (player.IsDead || (gm != null && gm.State != GameState.Playing)) return;
        Tick(Time.deltaTime);
    }

    protected abstract void Tick(float dt);

    public int GetLevel(WeaponStat s)
    {
        switch (s)
        {
            case WeaponStat.Damage: return damageLevel;
            case WeaponStat.Speed: return speedLevel;
            case WeaponStat.Range: return rangeLevel;
            default: return countLevel;
        }
    }

    public int GetMaxLevel(WeaponStat s)
    {
        switch (s)
        {
            case WeaponStat.Damage: return Data.maxDamageLevel;
            case WeaponStat.Speed: return Data.maxSpeedLevel;
            case WeaponStat.Range: return Data.maxRangeLevel;
            default: return Data.maxCountLevel;
        }
    }

    public void Upgrade(WeaponStat s)
    {
        if (GetLevel(s) >= GetMaxLevel(s)) return;
        switch (s)
        {
            case WeaponStat.Damage: damageLevel++; break;
            case WeaponStat.Speed: speedLevel++; break;
            case WeaponStat.Range: rangeLevel++; break;
            default: countLevel++; break;
        }
    }
}
