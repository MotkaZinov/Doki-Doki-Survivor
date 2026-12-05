using UnityEngine;

/// <summary>
/// Hace que lo que aparece mientras juegas (armas, efectos, runas, orbes) se dibuje
/// igual que el jugador: misma capa, por encima segun el desplazamiento, y a la misma
/// profundidad (Z) que el SPRITE VISIBLE de Usagi.
/// </summary>
public static class SortingUtil
{
    /// <summary>
    /// Ajuste extra de profundidad para armas, efectos y recolectables.
    /// Si despues de todo algo sigue sin verse, prueba con 1f.
    /// </summary>
    public const float ExtraZ = 0f;

    static SpriteRenderer playerRenderer;

    static bool TryGetPlayerRenderer()
    {
        if (playerRenderer == null)
        {
            var gm = GameManager.Instance;
            if (gm != null && gm.Player != null)
                playerRenderer = gm.Player.GetComponentInChildren<SpriteRenderer>();
        }
        return playerRenderer != null;
    }

    /// <summary>Copia la capa y el orden del jugador a todos los SpriteRenderer de 'go'.</summary>
    public static void Apply(GameObject go, int orderOffset)
    {
        if (go == null || !TryGetPlayerRenderer()) return;
        int layer = playerRenderer.sortingLayerID;
        int order = playerRenderer.sortingOrder + orderOffset;
        foreach (var r in go.GetComponentsInChildren<SpriteRenderer>(true))
        {
            r.sortingLayerID = layer;
            r.sortingOrder = order;
        }
    }

    /// <summary>Igual que Apply pero para cualquier Renderer (por ejemplo el texto TextMeshPro).</summary>
    public static void ApplyToRenderer(Renderer r, int orderOffset)
    {
        if (r == null || !TryGetPlayerRenderer()) return;
        r.sortingLayerID = playerRenderer.sortingLayerID;
        r.sortingOrder = playerRenderer.sortingOrder + orderOffset;
    }

    /// <summary>Profundidad (Z) a la que se dibuja el sprite visible del jugador.</summary>
    public static float PlayerDepth()
    {
        if (TryGetPlayerRenderer()) return playerRenderer.transform.position.z;
        var gm = GameManager.Instance;
        return (gm != null && gm.Player != null) ? gm.Player.transform.position.z : 0f;
    }

    /// <summary>Convierte una posicion 2D en 3D usando la profundidad del jugador.</summary>
    public static Vector3 AtPlayerZ(Vector2 pos)
    {
        return new Vector3(pos.x, pos.y, PlayerDepth() + ExtraZ);
    }

    /// <summary>Pone un objeto ya creado a la profundidad del jugador, sin mover X ni Y.</summary>
    public static void MatchDepth(Transform t)
    {
        Vector3 p = t.position;
        p.z = PlayerDepth() + ExtraZ;
        t.position = p;
    }
}