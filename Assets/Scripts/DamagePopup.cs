using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Numero flotante de dano (sube, se desvanece y desaparece). Se crea por codigo y usa pooling,
/// no necesita prefab ni configuracion. Ajustes opcionales: DamagePopupConfig.
/// </summary>
public class DamagePopup : MonoBehaviour
{
    // Ajustes (los puede cambiar DamagePopupConfig)
    public static TMP_FontAsset Font;
    public static float FontSize = 13f;
    public static Color TextColor = new Color(1f, 0.96f, 0.62f, 1f);
    public static float RiseDistance = 1f;
    public static float Duration = 0.6f;
    public static int MaxActive = 80;

    static readonly Stack<DamagePopup> pool = new Stack<DamagePopup>();
    static int active;

    TextMeshPro tmp;
    float t;
    bool inUse;
    Vector3 start;
    float drift;

    public static void Spawn(Vector2 worldPos, float amount)
    {
        if (active >= MaxActive) return;

        DamagePopup p = null;
        while (pool.Count > 0 && p == null) p = pool.Pop();
        if (p == null) p = Create();

        p.gameObject.SetActive(true);
        p.inUse = true;
        active++;

        p.t = 0f;
        p.start = SortingUtil.AtPlayerZ(worldPos + Vector2.up * 0.5f);
        p.drift = Random.Range(-0.35f, 0.35f);
        p.transform.position = p.start;

        if (Font != null) p.tmp.font = Font;
        p.tmp.fontSize = FontSize;
        p.tmp.color = TextColor;
        p.tmp.text = Mathf.Max(1, Mathf.RoundToInt(amount)).ToString();
        SortingUtil.ApplyToRenderer(p.tmp.GetComponent<MeshRenderer>(), 5);
    }

    static DamagePopup Create()
    {
        var go = new GameObject("DamagePopup");
        var p = go.AddComponent<DamagePopup>();
        p.tmp = go.AddComponent<TextMeshPro>();
        p.tmp.alignment = TextAlignmentOptions.Center;
        p.tmp.fontStyle = FontStyles.Bold;
        p.tmp.rectTransform.sizeDelta = new Vector2(6f, 2f);
        p.tmp.outlineWidth = 0.25f;
        p.tmp.outlineColor = new Color32(0, 0, 0, 255);
        return p;
    }

    void Update()
    {
        if (!inUse) return;

        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / Duration);

        float rise = 1f - (1f - k) * (1f - k);   // sube rapido y frena
        transform.position = start + new Vector3(drift * k, RiseDistance * rise, 0f);
        transform.localScale = Vector3.one * Mathf.Lerp(1.5f, 1f, Mathf.Clamp01(k * 5f)); // "pop" inicial

        Color c = TextColor;
        c.a = 1f - Mathf.Clamp01((k - 0.5f) * 2f);   // empieza a desvanecerse a la mitad
        tmp.color = c;

        if (t >= Duration) Release();
    }

    void Release()
    {
        inUse = false;
        active--;
        gameObject.SetActive(false);
        pool.Push(this);
    }

    void OnDestroy()
    {
        if (inUse) { inUse = false; active--; }
    }
}