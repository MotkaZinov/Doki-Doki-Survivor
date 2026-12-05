using UnityEngine;

/// <summary>Efecto simple: un circulo que crece y se desvanece (ondas, golpes).</summary>
public class SimpleVfx : MonoBehaviour
{
    SpriteRenderer sr;
    Color color;
    float life, t, startScale, endScale;

    public static SimpleVfx Spawn(Vector2 pos, float startScale, float endScale, Color color, float life, int sortingOrder = 10)
    {
        var go = new GameObject("Vfx");
        go.transform.position = SortingUtil.AtPlayerZ(pos);
        var vfx = go.AddComponent<SimpleVfx>();
        vfx.sr = go.AddComponent<SpriteRenderer>();
        vfx.sr.sprite = RuntimeSprites.Circle;
        vfx.sr.sortingOrder = sortingOrder;
        SortingUtil.Apply(go, 1);
        vfx.color = color;
        vfx.life = Mathf.Max(0.05f, life);
        vfx.startScale = startScale;
        vfx.endScale = endScale;
        vfx.Apply(0f);
        return vfx;
    }

    void Update()
    {
        t += Time.deltaTime;
        Apply(t / life);
        if (t >= life) Destroy(gameObject);
    }

    void Apply(float k)
    {
        k = Mathf.Clamp01(k);
        transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, k);
        Color c = color;
        c.a = Mathf.Lerp(color.a, 0f, k);
        sr.color = c;
    }
}