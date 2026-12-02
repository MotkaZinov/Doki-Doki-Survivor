using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Dispara proyectiles al enemigo mas cercano. 'Count' = proyectiles por disparo
/// (cada uno apunta a un enemigo distinto; si faltan enemigos, salen en abanico).
/// </summary>
public class ProjectileWeapon : WeaponBase
{
    readonly List<EnemyController> candidates = new List<EnemyController>();

    protected override void Tick(float dt)
    {
        timer -= dt;
        if (timer > 0f) return;

        Vector2 origin = player.transform.position;
        WeaponUtil.OverlapEnemies(origin, Range, inv.EnemyLayer, candidates);
        if (candidates.Count == 0) return; // reintenta el siguiente frame

        WeaponUtil.SortByDistance(candidates, origin);
        int n = Count;
        for (int i = 0; i < n; i++)
        {
            int ti = Mathf.Min(i, candidates.Count - 1);
            Vector2 dir = ((Vector2)candidates[ti].transform.position - origin).normalized;
            if (dir.sqrMagnitude < 0.0001f) dir = player.LastMoveDir;
            if (i >= candidates.Count)
                dir = WeaponUtil.Rotate(dir, WeaponUtil.SpreadOffset(i - candidates.Count + 1, 12f));

            WeaponProjectile.Spawn(Data, WeaponProjectile.Mode.Straight, origin, dir,
                Damage, Data.speed, Data.hitRadius, Range * 1.15f, Data.pierce,
                inv.EnemyLayer, player.transform);
        }
        timer = Cooldown;
    }
}
