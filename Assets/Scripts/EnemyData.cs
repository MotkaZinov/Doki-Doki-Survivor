using UnityEngine;

/// <summary>
/// Datos de un tipo de enemigo. Crea uno por enemigo desde:
/// clic derecho en Project > Create > DokiDoki > Enemy Data.
/// Todo se edita desde el Inspector, sin tocar código.
/// </summary>
[CreateAssetMenu(menuName = "DokiDoki/Enemy Data", fileName = "Enemy_")]
public class EnemyData : ScriptableObject
{
    [Header("Identidad")]
    public string enemyName = "Gato";
    public EnemyController prefab;

    [Header("Estadisticas base")]
    public float maxHealth = 10f;
    public float moveSpeed = 1.5f;
    public float contactDamage = 5f;
    [Tooltip("Segundos entre golpes por contacto")]
    public float damageCooldown = 0.8f;
    [Tooltip("0 = se deja empujar por completo, 1 = inmune al empuje (jefes)")]
    [Range(0f, 1f)] public float knockbackResistance = 0f;

    [Header("Sonidos (opcional)")]
    [Tooltip("Suena cada vez que este enemigo recibe dano")]
    public AudioClip hurtSound;
    [Tooltip("Suena al morir. Si esta vacio, suena el de dano")]
    public AudioClip deathSound;
    [Range(0f, 1f)] public float sfxVolume = 0.6f;

    [Header("Recompensas")]
    [Tooltip("Puntos que suma a la puntuacion al morir")]
    public int scoreValue = 10;
    public Pickup xpOrbPrefab;
    public int xpAmount = 1;
    [Range(0f, 1f)] public float xpDropChance = 1f;
    public Pickup coinPrefab;
    public int coinAmount = 1;
    [Range(0f, 1f)] public float coinDropChance = 0.25f;

    [Header("Spawn")]
    [Tooltip("Minuto de la run en el que empieza a aparecer")]
    public float unlockMinute = 0f;
    [Tooltip("Minuto en el que deja de aparecer (-1 = nunca)")]
    public float lastMinute = -1f;
    [Min(0f)] public float spawnWeight = 1f;
    [Tooltip("Si es true, vida y dano crecen con la dificultad del tiempo")]
    public bool scalesWithDifficulty = true;
}