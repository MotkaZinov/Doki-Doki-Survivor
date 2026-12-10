using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Ajustes de la telarana. Se editan en el Inspector del jefe (WebBossController).</summary>
[Serializable]
public class WebSettings
{
    [Header("Proyectil (en el aire)")]
    public float projectileSpeed = 6f;
    public float projectileRadius = 0.3f;
    [Tooltip("Dano que hace si le da directo al jugador (0 = solo ralentiza)")]
    public float directHitDamage = 3f;

    [Header("Ralentizacion")]
    [Tooltip("0.45 = el jugador se mueve al 45% de su velocidad")]
    [Range(0.1f, 1f)] public float slowFactor = 0.45f;
    [Tooltip("Segundos que dura la ralentizacion si la telarana le da directo")]
    public float slowSecondsOnHit = 2.5f;

    [Header("Telarana en el suelo")]
    public float groundRadius = 1.2f;
    [Tooltip("Cuanto tiempo se queda en el suelo")]
    public float groundSeconds = 6f;
    [Tooltip("Maximo de telaranas en el suelo a la vez (las mas viejas desaparecen)")]
    public int maxPatches = 10;
    [Tooltip("-1 si la telarana del suelo se dibuja encima del jugador")]
    public int groundSortingOffset = 0;

    [Header("Aspecto")]
    public Color webColor = new Color(0.93f, 0.96f, 1f, 1f);
    [Tooltip("OPCIONAL. Imagen (Sprite) de la telarana en el aire. Vacio = telarana dibujada por codigo")]
    public Sprite projectileSprite;
    [Tooltip("OPCIONAL. Imagen (Sprite) de la telarana en el suelo. Vacio = telarana dibujada por codigo")]
    public Sprite groundSprite;
    [Tooltip("OPCIONAL. Sprite propio del proyectil. Vacio = una telarana dibujada por codigo")]
    public GameObject projectilePrefab;
    [Tooltip("OPCIONAL. Sprite propio de la telarana del suelo (ajusta su tamano a Ground Radius x 2)")]
    public GameObject groundPrefab;
}

/// <summary>
/// Telarana lanzada por un enemigo. Vuela hacia un punto:
///  - si toca al jugador en el aire: lo ralentiza (y le hace un poco de dano);
///  - si llega al punto sin tocarlo: se queda en el suelo como WebPatch y ralentiza a quien la pise.
/// </summary>
public class WebProjectile : MonoBehaviour
{
    const float PlayerHitRadius = 0.35f;
    const float MaxLife = 6f;

    WebSettings cfg;
    static readonly List<WebProjectile> active = new List<WebProjectile>();

    Vector2 dir;
    float totalDistance, traveled, age;

    void Awake() => active.Add(this);
    void OnDestroy() => active.Remove(this);

    /// <summary>Borra todas las telaranas que van volando.</summary>
    public static void ClearAll()
    {
        var copy = new List<WebProjectile>(active);
        foreach (var p in copy) if (p != null) Destroy(p.gameObject);
        active.Clear();
    }

    public static WebProjectile Spawn(Vector2 from, Vector2 targetPoint, WebSettings cfg)
    {
        GameObject go;
        if (cfg.projectilePrefab != null)
        {
            go = Instantiate(cfg.projectilePrefab, SortingUtil.AtPlayerZ(from), Quaternion.identity);
        }
        else
        {
            go = new GameObject("WebShot");
            go.transform.position = SortingUtil.AtPlayerZ(from);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = cfg.projectileSprite != null ? cfg.projectileSprite : RuntimeSprites.Web;
            sr.color = cfg.webColor;
            // El tamano final es el mismo sin importar la resolucion de la imagen
            go.transform.localScale = Vector3.one * (cfg.projectileRadius * 2.4f / Mathf.Max(0.0001f, sr.sprite.bounds.size.x));
        }
        SortingUtil.Apply(go, 1);

        var p = go.AddComponent<WebProjectile>();
        p.cfg = cfg;
        Vector2 delta = targetPoint - from;
        p.totalDistance = delta.magnitude;
        p.dir = p.totalDistance > 0.001f ? delta / p.totalDistance : Vector2.down;
        return p;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        float dt = Time.deltaTime;
        age += dt;
        float step = cfg.projectileSpeed * dt;
        transform.position += (Vector3)(dir * step);
        transform.Rotate(0f, 0f, 360f * dt);   // gira mientras vuela
        traveled += step;

        var player = gm.Player;
        if (player != null && !player.IsDead &&
            Vector2.Distance(transform.position, player.transform.position) <= cfg.projectileRadius + PlayerHitRadius)
        {
            if (cfg.directHitDamage > 0f) player.TakeDamage(cfg.directHitDamage);
            player.ApplySlow(cfg.slowFactor, cfg.slowSecondsOnHit);
            Destroy(gameObject);
            return;
        }

        // Llego al punto sin tocar al jugador: se queda en el suelo
        if (traveled >= totalDistance || age >= MaxLife)
        {
            WebPatch.Spawn(transform.position, cfg);
            Destroy(gameObject);
        }
    }
}