using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Orbes que giran alrededor del jugador y dañan al contacto.
/// 'Count' = orbes, 'Range' = radio de la orbita, 'Speed' = giro mas rapido.
/// </summary>
public class OrbitWeapon : WeaponBase
{
    readonly List<Transform> orbs = new List<Transform>();
    readonly Dictionary<EnemyController, float> lastHit = new Dictionary<EnemyController, float>();
    static readonly List<EnemyController> tmp = new List<EnemyController>();
    float angle;

    protected override void Tick(float dt)
    {
        if (orbs.Count != Count) RebuildOrbs();

        angle += Data.speed * SpeedFactor * dt;
        float rehit = 0.5f / SpeedFactor;
        Vector2 center = player.transform.position;

        for (int i = 0; i < orbs.Count; i++)
        {
            float a = (angle + 360f / orbs.Count * i) * Mathf.Deg2Rad;
            Vector2 pos = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Range;
            orbs[i].position = SortingUtil.AtPlayerZ(pos);

            WeaponUtil.OverlapEnemies(pos, Data.hitRadius, inv.EnemyLayer, tmp);
            for (int h = 0; h < tmp.Count; h++)
            {
                var e = tmp[h];
                if (lastHit.TryGetValue(e, out float t) && Time.time - t < rehit) continue;
                lastHit[e] = Time.time;
                e.TakeHit(Damage, orbs[i].position, Data.knockback);
            }
        }
    }

    void RebuildOrbs()
    {
        foreach (var o in orbs) if (o != null) Destroy(o.gameObject);
        orbs.Clear();

        for (int i = 0; i < Count; i++)
        {
            GameObject go;
            if (Data.visualPrefab != null) go = Instantiate(Data.visualPrefab);
            else
            {
                go = new GameObject("Orb");
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = RuntimeSprites.Circle;
                sr.color = Data.tint;
                sr.sortingOrder = 10;
                go.transform.localScale = Vector3.one * Data.hitRadius * 2f;
            }
            SortingUtil.Apply(go, 1);
            orbs.Add(go.transform);
        }
    }

    void OnDestroy()
    {
        foreach (var o in orbs) if (o != null) Destroy(o.gameObject);
    }
}