/// <summary>
/// Limpia todo lo que queda en pantalla al empezar la siguiente run:
/// orbes y runas del suelo, proyectiles (de enemigos y del jugador) y telaranas.
/// Los enemigos los limpia el EnemySpawner.
/// </summary>
public static class RunCleanup
{
    public static void ClearAll()
    {
        Pickup.ClearAll();
        EnemyProjectile.ClearAll();
        WebProjectile.ClearAll();
        WebPatch.ClearAll();
        WeaponProjectile.ClearAll();
    }
}