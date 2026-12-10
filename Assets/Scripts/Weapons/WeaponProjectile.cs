using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Objeto que viaja y golpea enemigos: proyectil recto, boomerang o hacha.
/// Se crea con WeaponProjectile.Spawn(...). No necesita collider ni prefab.
/// </summary>
public class WeaponProjectile : MonoBehaviour
{
    public enum Mode { Straight, Boomerang, Axe }

    const float RehitDelay = 0.4f;
    const float AxeGravity = 18f;

    Mode mode;
    float damage, speed, hitRadius, maxDistance, age, knockback;
    int pierceLeft;
    LayerMask mask;
    Transform owner;
    Vector2 dir, startPos, velocity;
    bool returning;

    readonly Dictionary<EnemyController, float> lastHit = new Dictionary<EnemyController, float>();
    static readonly List<EnemyController> tmp = new List<EnemyController>();
    static readonly List<WeaponProjectile> active = new List<WeaponProjectile>();

    void Awake() => active.Add(this);
    void OnDestroy() => active.Remove(this);

    /// <summary>Borra los proyectiles, boomerangs y hachas del jugador que van en el aire.</summary>
    public static void ClearAll()
    {
        var copy = new List<WeaponProjectile>(active);
        foreach (var p in copy) if (p != null) Destroy(p.gameObject);
        active.Clear();
    }

    public static WeaponProjectile Spawn(WeaponData data, Mode mode, Vector2 pos, Vector2 dir,
        float damage, float speed, float hitRadius, float maxDistance, int pierce,
        LayerMask mask, Transform owner, Vector2 initialVelocity = default)
    {
        GameObject go;
        if (data.visualPrefab != null)
        {
            go = Instantiate(data.visualPrefab, SortingUtil.AtPlayerZ(pos), Quaternion.identity);
        }
        else
        {
            go = new GameObject("Weapon_" + data.weaponName);
            go.transform.position = SortingUtil.AtPlayerZ(pos);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.color = data.tint;
            sr.sortingOrder = 10;
            switch (mode)
            {
                case Mode.Boomerang:
                    sr.sprite = RuntimeSprites.Square;
                    go.transform.localScale = new Vector3(hitRadius * 3f, hitRadius * 0.9f, 1f);
                    break;
                case Mode.Axe:
                    sr.sprite = RuntimeSprites.Square;
                    go.transform.localScale = Vector3.one * hitRadius * 2f;
                    break;
                default:
                    sr.sprite = RuntimeSprites.Circle;
                    go.transform.localScale = Vector3.one * hitRadius * 2f;
                    break;
            }
        }

        SortingUtil.Apply(go, 1);

        var p = go.AddComponent<WeaponProjectile>();
        p.mode = mode;
        p.dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
        p.damage = damage;
        p.knockback = data.knockback;
        p.speed = speed;
        p.hitRadius = hitRadius;
        p.maxDistance = maxDistance;
        p.pierceLeft = Mathf.Max(1, pierce);
        p.mask = mask;
        p.owner = owner;
        p.startPos = pos;
        p.velocity = initialVelocity;

        if (mode == Mode.Straight)
            go.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(p.dir.y, p.dir.x) * Mathf.Rad2Deg);
        return p;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm != null && gm.State != GameState.Playing) return;

        float dt = Time.deltaTime;
        age += dt;

        switch (mode)
        {
            case Mode.Straight:
                transform.position += (Vector3)(dir * speed * dt);
                if (Vector2.Distance(transform.position, startPos) >= maxDistance) { Destroy(gameObject); return; }
                break;

            case Mode.Boomerang:
                if (!returning)
                {
                    transform.position += (Vector3)(dir * speed * dt);
                    if (Vector2.Distance(transform.position, startPos) >= maxDistance) returning = true;
                }
                else
                {
                    if (owner == null) { Destroy(gameObject); return; }
                    Vector2 to = (Vector2)owner.position - (Vector2)transform.position;
                    if (to.magnitude <= 0.4f) { Destroy(gameObject); return; }
                    transform.position += (Vector3)(to.normalized * speed * 1.2f * dt);
                }
                transform.Rotate(0, 0, 720f * dt);
                if (age > 8f) { Destroy(gameObject); return; }
                break;

            case Mode.Axe:
                transform.position += (Vector3)(velocity * dt);
                velocity.y -= AxeGravity * dt;
                transform.Rotate(0, 0, -540f * dt);
                if (age > 3f || transform.position.y < startPos.y - 7f) { Destroy(gameObject); return; }
                break;
        }

        CheckHits();
    }

    void CheckHits()
    {
        WeaponUtil.OverlapEnemies(transform.position, hitRadius, mask, tmp);
        for (int i = 0; i < tmp.Count; i++)
        {
            var e = tmp[i];
            if (lastHit.TryGetValue(e, out float t) && Time.time - t < RehitDelay) continue;
            lastHit[e] = Time.time;
            e.TakeHit(damage, transform.position, knockback);

            if (mode == Mode.Straight)
            {
                pierceLeft--;
                if (pierceLeft <= 0) { Destroy(gameObject); return; }
            }
        }
    }
}