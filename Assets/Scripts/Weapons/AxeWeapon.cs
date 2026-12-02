using UnityEngine;

/// <summary>
/// Hachas estilo Vampire Survivors: salen hacia arriba, giran y caen en arco,
/// atravesando a todos los enemigos que tocan. 'Range' = tamano del hacha.
/// 'Count' = hachas por lanzamiento.
/// </summary>
public class AxeWeapon : WeaponBase
{
    protected override void Tick(float dt)
    {
        timer -= dt;
        if (timer > 0f) return;
        timer = Cooldown;

        Vector2 origin = player.transform.position;
        int n = Count;
        for (int i = 0; i < n; i++)
        {
            float vx = Random.Range(-1f, 1f) * Data.speed;
            float vy = Random.Range(8f, 10f);
            WeaponProjectile.Spawn(Data, WeaponProjectile.Mode.Axe, origin, Vector2.up,
                Damage, 0f, Range, 0f, 1,
                inv.EnemyLayer, player.transform, new Vector2(vx, vy));
        }
    }
}
