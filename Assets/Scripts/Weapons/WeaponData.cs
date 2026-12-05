using UnityEngine;

public enum WeaponKind { Melee, Projectile, Orbit, Pulse, Boomerang, Axe }

/// <summary>
/// Datos de un arma. Crea uno por arma desde:
/// clic derecho en Project > Create > DokiDoki > Weapon Data.
/// Todo se ajusta desde el Inspector.
/// </summary>
[CreateAssetMenu(menuName = "DokiDoki/Weapon Data", fileName = "Weapon_")]
public class WeaponData : ScriptableObject
{
    [Header("Identidad")]
    public string weaponName = "Arma";
    [TextArea] public string description = "";
    public Sprite icon;
    public WeaponKind kind = WeaponKind.Melee;
    public Color tint = Color.white;
    [Tooltip("Opcional: prefab visual. Si esta vacio se dibuja una figura simple de color.")]
    public GameObject visualPrefab;

    [Header("Estadisticas base")]
    public float damage = 5f;
    [Tooltip("Segundos entre ataques")]
    public float cooldown = 1f;
    [Tooltip("Melee: radio del golpe | Pulse: radio de la onda | Orbit: radio de la orbita | Projectile: alcance | Boomerang: distancia de ida | Axe: tamano")]
    public float range = 1f;
    [Tooltip("Melee: direcciones | Projectile: proyectiles | Orbit: orbes | Pulse: ondas | Boomerang: boomerangs | Axe: hachas")]
    [Min(1)] public int count = 1;
    [Tooltip("Projectile/Boomerang: unidades por segundo | Orbit: grados por segundo | Axe: dispersion horizontal")]
    public float speed = 8f;
    [Tooltip("Tamano del proyectil, orbe o boomerang")]
    public float hitRadius = 0.3f;
    [Tooltip("Cuantos enemigos atraviesa un proyectil recto")]
    [Min(1)] public int pierce = 1;
    [Tooltip("Cuanto empuja a los enemigos al golpearlos (unidades/s). 0 = no empuja")]
    public float knockback = 6f;

    [Header("Tienda")]
    [Tooltip("Costo en runas de comprar el arma por primera vez")]
    public int price = 20;
    [Tooltip("Costo base de una mejora. Se multiplica por el nivel siguiente")]
    public int upgradeBaseCost = 8;

    [Header("Mejoras por nivel")]
    [Tooltip("+% del dano base por cada nivel (0.25 = +25%)")]
    public float damageStep = 0.25f;
    [Tooltip("-% de tiempo de espera por cada nivel (0.12 = -12%)")]
    public float speedStep = 0.12f;
    [Tooltip("+% de rango por cada nivel")]
    public float rangeStep = 0.15f;
    public int maxDamageLevel = 5;
    public int maxSpeedLevel = 5;
    public int maxRangeLevel = 4;
    [Tooltip("Cuantas veces se puede comprar +1 cantidad")]
    public int maxCountLevel = 3;
}