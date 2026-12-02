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

    void Start()
    {
        SortingUtil.Apply(gameObject, sortingOffset);
        SortingUtil.MatchDepth(transform);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        Transform p = gm.Player.transform;
        float dist = Vector2.Distance(transform.position, p.position);

        if (dist <= collectDistance) { Collect(); return; }
        if (dist <= magnetRadius)
            transform.position = Vector3.MoveTowards(transform.position,
                new Vector3(p.position.x, p.position.y, transform.position.z), magnetSpeed * Time.deltaTime);
    }

    void Collect()
    {
        if (type == PickupType.Xp) GameManager.Instance.AddXp(amount);
        else GameManager.Instance.AddCoins(amount);
        Destroy(gameObject);
    }
}