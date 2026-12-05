using UnityEngine;

public enum PickupType { Xp, Coin }


public class Pickup : MonoBehaviour
{
    public PickupType type = PickupType.Xp;
    public int amount = 1;
    [SerializeField] float magnetRadius = 2.5f;
    [SerializeField] float magnetSpeed = 9f;
    [SerializeField] float collectDistance = 0.25f;
    [Tooltip("Orden de dibujado respecto al jugador (0 = igual, -1 = justo debajo)")]
    [SerializeField] int sortingOffset = 0;

    [Header("Sonidos SFX (respetan el volumen de efectos)")]
    [SerializeField] AudioClip xpPickupClip;
    [Range(0f, 1f)] [SerializeField] float xpVolume = 0.8f;
    [SerializeField] AudioClip coinPickupClip;
    [Range(0f, 1f)] [SerializeField] float coinVolume = 0.8f;
    [Tooltip("Variacion ligera de pitch para que no suene repetitivo al recoger muchos")]
    [SerializeField] float pitchJitter = 0.05f;
    [Tooltip("Tiempo minimo entre sonidos del mismo pickup para evitar saturacion")]
    [SerializeField] float minInterval = 0.04f;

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
        if (type == PickupType.Xp)
        {
            GameManager.Instance.AddXp(amount);
            GameSfx.Play(xpPickupClip, xpVolume, pitchJitter, minInterval);
        }
        else
        {
            GameManager.Instance.AddCoins(amount);
            GameSfx.Play(coinPickupClip, coinVolume, pitchJitter, minInterval);
        }

        Destroy(gameObject);
    }
}