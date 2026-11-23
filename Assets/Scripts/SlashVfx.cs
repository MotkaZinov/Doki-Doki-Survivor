using UnityEngine;

public class SlashVfx : MonoBehaviour
{
    [SerializeField] float lifetime = 0.2f;   
    [SerializeField] float startScale = 0.6f;
    [SerializeField] float endScale = 1.1f;

    SpriteRenderer sr;
    float t;

    void Awake() => sr = GetComponentInChildren<SpriteRenderer>();

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / lifetime);
        transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, k);
        Color c = sr.color; c.a = 1f - k; sr.color = c;
    }
}