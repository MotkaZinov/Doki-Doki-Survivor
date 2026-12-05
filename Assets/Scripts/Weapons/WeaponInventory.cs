using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Las armas del jugador (maximo 6). Va en el objeto Player.
/// 'Starting Weapon' es el ataque basico con el que se empieza.
/// </summary>
[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(PlayerStats))]
public class WeaponInventory : MonoBehaviour
{
    [SerializeField] WeaponData startingWeapon;
    [SerializeField, Min(1)] int maxSlots = 6;
    [Tooltip("Layer de los enemigos. Si se deja vacio usa el layer 'Enemy'.")]
    [SerializeField] LayerMask enemyLayer;

    readonly List<WeaponBase> weapons = new List<WeaponBase>();

    public IReadOnlyList<WeaponBase> Weapons => weapons;
    public int MaxSlots => maxSlots;
    public bool HasFreeSlot => weapons.Count < maxSlots;
    public LayerMask EnemyLayer => enemyLayer;
    public PlayerController Player { get; private set; }
    public PlayerStats Stats { get; private set; }

    void Awake()
    {
        Player = GetComponent<PlayerController>();
        Stats = GetComponent<PlayerStats>();

        if (enemyLayer.value == 0) enemyLayer = LayerMask.GetMask("Enemy");
        if (enemyLayer.value == 0)
            Debug.LogError("WeaponInventory: no hay layer de enemigos. Crea el layer 'Enemy' o asignalo en 'Enemy Layer'.", this);

        if (startingWeapon != null) AddWeapon(startingWeapon);
    }

    public bool Has(WeaponData data) => Get(data) != null;

    public WeaponBase Get(WeaponData data)
    {
        foreach (var w in weapons) if (w.Data == data) return w;
        return null;
    }

    public WeaponBase AddWeapon(WeaponData data)
    {
        if (data == null || Has(data) || !HasFreeSlot) return null;

        var go = new GameObject("Weapon_" + data.weaponName);
        go.transform.SetParent(transform, false);

        WeaponBase w;
        switch (data.kind)
        {
            case WeaponKind.Projectile: w = go.AddComponent<ProjectileWeapon>(); break;
            case WeaponKind.Orbit: w = go.AddComponent<OrbitWeapon>(); break;
            case WeaponKind.Pulse: w = go.AddComponent<PulseWeapon>(); break;
            case WeaponKind.Boomerang: w = go.AddComponent<BoomerangWeapon>(); break;
            case WeaponKind.Axe: w = go.AddComponent<AxeWeapon>(); break;
            default: w = go.AddComponent<MeleeWeapon>(); break;
        }
        w.Init(data, this);
        weapons.Add(w);
        return w;
    }
}
