using UnityEngine;

/// <summary>
/// Jefe que lanza telaranas. Se comporta igual que BossController (se mantiene a distancia,
/// rodea al jugador, se enfurece con poca vida) pero en vez de acido dispara telaranas:
/// el jugador que las toca, o que pisa las que quedan en el suelo, se mueve mas lento.
///
/// Prefab: el mismo del otro jefe, pero reemplazando el componente BossController por este.
/// IGNORA los campos "Disparo de acido" (Projectile Speed, Damage, Radius, Acid Color, Prefab):
/// aqui se usan los de "Web" de abajo. Si usa los de abajo: Shoot Interval, Shoot Range,
/// Projectiles Per Shot y Spread Angle.
/// </summary>
public class WebBossController : BossController
{
    [Header("Telarana")]
    [SerializeField] WebSettings web = new WebSettings();

    protected override void Shoot()
    {
        Vector2 origin = transform.position;
        Vector2 toPlayer = (Vector2)target.position - origin;
        float dist = toPlayer.magnitude;
        Vector2 dir = dist > 0.001f ? toPlayer / dist : Vector2.down;

        int n = CurrentProjectileCount;
        for (int i = 0; i < n; i++)
        {
            float offset = (i - (n - 1) / 2f) * SpreadAngle;       // abanico centrado en el jugador
            Vector2 d = WeaponUtil.Rotate(dir, offset);
            Vector2 landing = origin + d * dist;                    // cae donde estaba el jugador
            WebProjectile.Spawn(origin, landing, web);
        }
    }
}