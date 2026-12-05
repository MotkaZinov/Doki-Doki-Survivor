using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ataque basico cuerpo a cuerpo. 'Count' = cuantas direcciones golpea (1 a 8),
/// repartidas en circulo empezando hacia donde mira el jugador.
/// </summary>
public class MeleeWeapon : WeaponBase
{
    static readonly List<EnemyController> hits = new List<EnemyController>();
    readonly HashSet<EnemyController> alreadyHit = new HashSet<EnemyController>();

    protected override void Tick(float dt)
    {
        timer -= dt;
        if (timer > 0f) return;
        timer = Cooldown;
        Swing();
    }

    void Swing()
    {
        alreadyHit.Clear();
        Vector2 facing = player.LastMoveDir;
        float baseAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
        int n = Mathf.Clamp(Count, 1, 8);
        float step = 360f / n;
        float radius = Range;
        float reach = Range * 1.3f;

        for (int i = 0; i < n; i++)
        {
            float angle = baseAngle + step * i;
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            Vector2 center = (Vector2)player.transform.position + dir * reach;

            WeaponUtil.OverlapEnemies(center, radius, inv.EnemyLayer, hits);
            for (int h = 0; h < hits.Count; h++)
                if (alreadyHit.Add(hits[h])) hits[h].TakeHit(Damage, player.transform.position, Data.knockback);

            if (Data.visualPrefab != null)
            {
                var vfx = Instantiate(Data.visualPrefab, SortingUtil.AtPlayerZ(center), Quaternion.Euler(0, 0, angle));
                SortingUtil.Apply(vfx, 1);
                Destroy(vfx, 0.2f);
            }
            else
            {
                SimpleVfx.Spawn(center, radius * 1.2f, radius * 2f,
                    new Color(Data.tint.r, Data.tint.g, Data.tint.b, 0.5f), 0.15f);
            }
        }
    }
}