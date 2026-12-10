using System.Collections.Generic;
using UnityEngine;

public enum PickupType { Xp, Coin }

/// <summary>
/// Orbe de experiencia o moneda. Se atrae hacia el jugador al acercarse.
/// No necesita collider.
/// </summary>
public class Pickup : MonoBehaviour
{
    public PickupType type = PickupType.Xp;
    public int amount = 1;
    [SerializeField] float magnetRadius = 2.5f;
    [SerializeField] float magnetSpeed = 9f;
    [SerializeField] float collectDistance = 0.25f;
    [Tooltip("Orden de dibujado respecto al jugador (0 = igual, -1 = justo debajo)")]
    [SerializeField] int sortingOffset = 0;

    [Header("Limites en escena (rendimiento)")]
    [Tooltip("Maximo de orbes de XP activos a la vez; si se pasa, se fusionan en el mas viejo")]
    [SerializeField] int maxXpPickups = 180;
    [Tooltip("Maximo de monedas/runas activas a la vez; si se pasa, se fusionan en el mas viejo")]
    [SerializeField] int maxCoinPickups = 80;

    static readonly List<Pickup> all = new List<Pickup>();

    void OnEnable()
    {
        all.Add(this);
        EnforceTypeLimit();
    }

    void OnDisable() => all.Remove(this);

    /// <summary>Borra todos los orbes y runas que hay en el suelo.</summary>
    public static void ClearAll()
    {
        var copy = new List<Pickup>(all);
        foreach (var p in copy) if (p != null) Destroy(p.gameObject);
        all.Clear();
    }

    void Start()
    {
        SortingUtil.Apply(gameObject, sortingOffset);
        SortingUtil.MatchDepth(transform);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing || gm.Player == null) return;

        Transform p = gm.Player.transform;
        float dist = Vector2.Distance(transform.position, p.position);

        if (dist <= collectDistance) { Collect(); return; }
        if (dist <= magnetRadius)
            transform.position = Vector3.MoveTowards(transform.position,
                new Vector3(p.position.x, p.position.y, transform.position.z), magnetSpeed * Time.deltaTime);
    }

    void Collect()
    {
        if (GameManager.Instance != null)
        {
            if (type == PickupType.Xp) GameManager.Instance.AddXp(amount);
            else GameManager.Instance.AddCoins(amount);
        }
        Destroy(gameObject);
    }

    void EnforceTypeLimit()
    {
        int cap = type == PickupType.Xp ? maxXpPickups : maxCoinPickups;
        if (cap <= 0) return;

        Pickup oldestSameType = null;
        int count = 0;

        for (int i = 0; i < all.Count; i++)
        {
            Pickup item = all[i];
            if (item == null || item == this || item.type != type) continue;
            count++;
            if (oldestSameType == null) oldestSameType = item;
        }

        if (count >= cap && oldestSameType != null)
        {
            oldestSameType.amount += amount;
            amount = 0;
            Destroy(gameObject);
        }
    }
}   