using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Proyectil que lanza un enemigo (bolita de acido). Viaja recto y, si toca a Usagi, le hace dano.
/// Se crea con EnemyProjectile.Spawn(...). No necesita collider ni prefab.
/// </summary>
public class EnemyProjectile : MonoBehaviour
{
    const float MaxLife = 6f;
    const float PlayerHitRadius = 0.35f;   // "tamano" aproximado de Usagi

    static readonly List<EnemyProjectile> active = new List<EnemyProjectile>();

    Vector2 dir;
    float speed, damage, radius, life;

    void Awake() => active.Add(this);
    void OnDestroy() => active.Remove(this);

    /// <summary>Borra todos los proyectiles de enemigos que hay en el aire.</summary>
    public static void ClearAll()
    {
        var copy = new List<EnemyProjectile>(active);
        foreach (var p in copy) if (p != null) Destroy(p.gameObject);
        active.Clear();
    }

    public static EnemyProjectile Spawn(Vector2 pos, Vector2 dir, float speed, float damage,
        float radius, Color color, GameObject prefab = null)
    {
        GameObject go;
        if (prefab != null)
        {
            go = Instantiate(prefab, SortingUtil.AtPlayerZ(pos), Quaternion.identity);
        }
        else
        {
            go = new GameObject("AcidBall");
            go.transform.position = SortingUtil.AtPlayerZ(pos);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = RuntimeSprites.Circle;
            sr.color = color;
            go.transform.localScale = Vector3.one * radius * 2f;
        }
        SortingUtil.Apply(go, 1);

        var p = go.AddComponent<EnemyProjectile>();
        p.dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.down;
        p.speed = speed;
        p.damage = damage;
        p.radius = radius;
        return p;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        float dt = Time.deltaTime;
        life += dt;
        transform.position += (Vector3)(dir * speed * dt);

        var player = gm.Player;
        if (player != null && !player.IsDead &&
            Vector2.Distance(transform.position, player.transform.position) <= radius + PlayerHitRadius)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (life >= MaxLife) Destroy(gameObject);
    }
}