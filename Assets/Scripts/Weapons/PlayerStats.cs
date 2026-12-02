using UnityEngine;

/// <summary>
/// Multiplicadores globales del jugador. Afectan a TODAS las armas.
/// Se modifican desde el panel de mejoras (LevelUpUI).
/// </summary>
public class PlayerStats : MonoBehaviour
{
    [Tooltip("Multiplica el dano de todas las armas")]
    public float damageMultiplier = 1f;
    [Tooltip("Multiplica el rango/tamano de todas las armas")]
    public float rangeMultiplier = 1f;
    [Tooltip("Multiplica el tiempo de espera entre ataques (menor = mas rapido)")]
    public float cooldownMultiplier = 1f;
}
