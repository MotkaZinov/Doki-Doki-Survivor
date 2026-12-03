using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Onda de dano en area alrededor del jugador. 'Range' = radio,
/// 'Count' = ondas seguidas por ataque.
/// </summary>
public class PulseWeapon : WeaponBase
{
    static readonly List<EnemyController> tmp = new List<EnemyController>();

    protected override void Tick(float dt)
    {
        timer -= dt;
        if (timer > 0f) return;
        timer = Cooldown;
        StartCoroutine(Burst());
    }

    IEnumerator Burst()
    {
        int n = Count;
        for (int i = 0; i < n; i++)
        {
            Emit();
            if (i < n - 1) yield return new WaitForSeconds(0.2f);
        }
    }

    void Emit()
    {
        Vector2 center = player.transform.position;
        float r = Range;

        WeaponUtil.OverlapEnemies(center, r, inv.EnemyLayer, tmp);
        for (int i = 0; i < tmp.Count; i++) tmp[i].TakeHit(Damage, center, Data.knockback);

        SimpleVfx.Spawn(center, r * 0.6f, r * 2f,
            new Color(Data.tint.r, Data.tint.g, Data.tint.b, 0.45f), 0.3f);
    }
}