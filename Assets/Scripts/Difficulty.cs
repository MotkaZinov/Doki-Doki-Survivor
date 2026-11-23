using UnityEngine;

public class Difficulty : MonoBehaviour
{
    [Tooltip("Enemigos que aparecen por segundo")]
    public AnimationCurve spawnsPerSecond = new AnimationCurve(
        new Keyframe(0f, 0.6f), new Keyframe(0.5f, 2f), new Keyframe(1f, 5f));

    [Tooltip("Maximo de enemigos vivos a la vez (rendimiento)")]
    public AnimationCurve maxActiveEnemies = new AnimationCurve(
        new Keyframe(0f, 30f), new Keyframe(1f, 250f));

    public AnimationCurve healthMultiplier = new AnimationCurve(
        new Keyframe(0f, 1f), new Keyframe(1f, 4f));

    public AnimationCurve damageMultiplier = new AnimationCurve(
        new Keyframe(0f, 1f), new Keyframe(1f, 2.5f));

    float T => GameManager.Instance != null ? GameManager.Instance.NormalizedTime : 0f;

    public float SpawnRate => spawnsPerSecond.Evaluate(T);
    public int MaxActive => Mathf.RoundToInt(maxActiveEnemies.Evaluate(T));
    public float HealthMult => healthMultiplier.Evaluate(T);
    public float DamageMult => damageMultiplier.Evaluate(T);
}