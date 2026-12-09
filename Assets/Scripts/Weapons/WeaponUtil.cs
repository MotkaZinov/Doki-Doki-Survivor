using System.Collections.Generic;
using UnityEngine;

/// <summary>Utilidades compartidas por todas las armas.</summary>
public static class WeaponUtil
{
    static readonly Collider2D[] buffer = new Collider2D[96];
    static ContactFilter2D filter;

    /// <summary>Llena 'results' con los enemigos vivos dentro del circulo.</summary>
    public static void OverlapEnemies(Vector2 pos, float radius, LayerMask mask, List<EnemyController> results)
    {
        results.Clear();
        filter.SetLayerMask(mask);
        filter.useTriggers = true;
        int n = Physics2D.OverlapCircle(pos, radius, filter, buffer);
        for (int i = 0; i < n; i++)
        {
            var e = buffer[i].GetComponentInParent<EnemyController>();
            if (e != null && !e.IsDead && !results.Contains(e)) results.Add(e);
        }
    }

    public static void SortByDistance(List<EnemyController> list, Vector2 from)
    {
        list.Sort((a, b) =>
            ((Vector2)a.transform.position - from).sqrMagnitude
                .CompareTo(((Vector2)b.transform.position - from).sqrMagnitude));
    }

    public static Vector2 Rotate(Vector2 v, float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        float c = Mathf.Cos(r), s = Mathf.Sin(r);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    /// <summary>0, +step, -step, +2step, -2step... para repartir disparos en abanico.</summary>
    public static float SpreadOffset(int index, float step)
    {
        if (index <= 0) return 0f;
        int k = (index + 1) / 2;
        return (index % 2 == 1 ? 1f : -1f) * k * step;
    }
}

/// <summary>Sprites generados por codigo, para que las armas se vean sin necesitar arte.</summary>
public static class RuntimeSprites
{
    static Sprite circle;
    static Sprite square;
    static Sprite web;

    public static Sprite Circle
    {
        get
        {
            if (circle == null)
            {
                int s = 64;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Bilinear;
                float c = (s - 1) / 2f, r = s / 2f - 1f;
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                        tex.SetPixel(x, y, d <= r ? Color.white : new Color(1, 1, 1, 0));
                    }
                tex.Apply();
                circle = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
            }
            return circle;
        }
    }

    /// <summary>Telarana: anillos y lineas radiales (se tine con el color del SpriteRenderer).</summary>
    public static Sprite Web
    {
        get
        {
            if (web == null)
            {
                int s = 64;
                var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                float c = (s - 1) / 2f;
                float seg = Mathf.PI / 4f;                      // 8 lineas radiales
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        float dx = x - c, dy = y - c;
                        float r = Mathf.Sqrt(dx * dx + dy * dy);
                        bool on = false;
                        if (r <= 31f)
                        {
                            if (Mathf.Abs(r - 10f) < 0.9f || Mathf.Abs(r - 20f) < 0.9f || Mathf.Abs(r - 30f) < 0.9f) on = true;
                            float ang = Mathf.Atan2(dy, dx);
                            float m = Mathf.Abs(Mathf.Repeat(ang + seg / 2f, seg) - seg / 2f);  // distancia a la linea mas cercana
                            if (m * r < 0.9f) on = true;
                        }
                        tex.SetPixel(x, y, on ? Color.white : new Color(1, 1, 1, 0));
                    }
                tex.Apply();
                web = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), s);
            }
            return web;
        }
    }

    public static Sprite Square
    {
        get
        {
            if (square == null)
            {
                var tex = Texture2D.whiteTexture;
                square = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
            }
            return square;
        }
    }
}