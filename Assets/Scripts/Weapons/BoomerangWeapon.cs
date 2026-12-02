using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lanza boomerangs hacia el enemigo mas cercano; van hasta 'Range' y regresan al jugador,
/// golpeando a ida y vuelta. 'Count' = boomerangs por lanzamiento (en abanico).
/// </summary>
public class BoomerangWeapon : WeaponBase
{
    readonly List<EnemyController> candidates = new List<EnemyController>();

    protected override void Tick(float dt)
    {
        timer -= dt;
        if (timer > 0f) return;

        Vector2 origin = player.transform.position;
        WeaponUtil.OverlapEnemies(origin, Range * 1.5f, inv.EnemyLayer, candidates);
        if (candidates.Count == 0) return;

        WeaponUtil.SortByDistance(candidates, origin);
        Vector2 baseDir = ((Vector2)candidates[0].transform.position - origin).normalized;
        if (baseDir.sqrMagnitude < 0.0001f) baseDir = player.LastMoveDir;

        int n = Count;
        for (int i = 0; i < n; i++)
        {
            Vector2 dir = WeaponUtil.Rotate(baseDir, WeaponUtil.SpreadOffset(i, 25f));
            WeaponProjectile.Spawn(Data, WeaponProjectile.Mode.Boomerang, origin, dir,
                Damage, Data.speed, Data.hitRadius, Range, 1,
                inv.EnemyLayer, player.transform);
        }
        timer = Cooldown;
    }
}
