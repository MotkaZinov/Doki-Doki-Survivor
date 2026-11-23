using UnityEngine;

public enum PickupType { Xp, Coin }
//Recoger Objetos Y monedas y orbes y mierdas
public class Pickup : MonoBehaviour
{
    public PickupType type = PickupType.Xp;
    public int amount = 1;
    [SerializeField] float magnetRadius = 2.5f;
    [SerializeField] float magnetSpeed = 9f;
    [SerializeField] float collectDistance = 0.25f;

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        Transform p = gm.Player.transform;
        float dist = Vector2.Distance(transform.position, p.position);

        if (dist <= collectDistance) { Collect(); return; }
        if (dist <= magnetRadius)
            transform.position = Vector2.MoveTowards(transform.position, p.position, magnetSpeed * Time.deltaTime);
    }

    void Collect()
    {
        if (type == PickupType.Xp) GameManager.Instance.AddXp(amount);
        else GameManager.Instance.AddCoins(amount);
        Destroy(gameObject);
    }
}