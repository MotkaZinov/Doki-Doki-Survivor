using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Telarana pegada al suelo: mientras el jugador esta encima, va mas lento.
/// Se desvanece sola despues de unos segundos. La crea WebProjectile.
/// </summary>
public class WebPatch : MonoBehaviour
{
    const float PlayerRadius = 0.2f;
    const float FadeSeconds = 1f;

    static readonly List<WebPatch> active = new List<WebPatch>();

    WebSettings cfg;
    SpriteRenderer sr;
    Color baseColor;
    float age;

    /// <summary>Borra todas las telaranas que quedaron pegadas al suelo.</summary>
    public static void ClearAll()
    {
        var copy = new List<WebPatch>(active);
        foreach (var p in copy) if (p != null) Destroy(p.gameObject);
        active.Clear();
    }

    public static WebPatch Spawn(Vector2 pos, WebSettings cfg)
    {
        // Limite de telaranas: las mas viejas desaparecen
        while (active.Count > 0 && active.Count >= Mathf.Max(1, cfg.maxPatches))
        {
            var old = active[0];
            active.RemoveAt(0);
            if (old != null) Destroy(old.gameObject);
        }

        GameObject go;
        if (cfg.groundPrefab != null)
        {
            go = Instantiate(cfg.groundPrefab, SortingUtil.AtPlayerZ(pos), Quaternion.identity);
        }
        else
        {
            go = new GameObject("WebPatch");
            go.transform.position = SortingUtil.AtPlayerZ(pos);
            var s = go.AddComponent<SpriteRenderer>();
            s.sprite = cfg.groundSprite != null ? cfg.groundSprite : RuntimeSprites.Web;
            s.color = new Color(cfg.webColor.r, cfg.webColor.g, cfg.webColor.b, cfg.groundSprite != null ? 1f : 0.8f);
            go.transform.localScale = Vector3.one * (cfg.groundRadius * 2f / Mathf.Max(0.0001f, s.sprite.bounds.size.x));
        }
        SortingUtil.Apply(go, cfg.groundSortingOffset);

        var p = go.AddComponent<WebPatch>();
        p.cfg = cfg;
        p.sr = go.GetComponentInChildren<SpriteRenderer>();
        if (p.sr != null) p.baseColor = p.sr.color;
        active.Add(p);
        return p;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        age += Time.deltaTime;

        var player = gm.Player;
        if (player != null && !player.IsDead &&
            Vector2.Distance(transform.position, player.transform.position) <= cfg.groundRadius + PlayerRadius)
        {
            player.ApplySlow(cfg.slowFactor, 0.3f);   // se renueva mientras siga encima
        }

        // Desvanecerse al final
        float left = cfg.groundSeconds - age;
        if (sr != null && left < FadeSeconds)
        {
            Color c = baseColor;
            c.a = baseColor.a * Mathf.Clamp01(left / FadeSeconds);
            sr.color = c;
        }
        if (age >= cfg.groundSeconds) Destroy(gameObject);
    }

    void OnDestroy() => active.Remove(this);
}