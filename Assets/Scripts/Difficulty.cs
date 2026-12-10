using UnityEngine;

/// <summary>
/// Escalado de dificultad. Es CONTINUO entre runs:
///  - Durante la run 1 se usan las curvas de abajo (X = avance de la run, de 0 a 1), igual que siempre.
///  - Al pasar a la run 2 la dificultad NO se reinicia: arranca donde termino la run 1
///    y sigue subiendo hasta el final de la ultima run, donde llega a los multiplicadores "Final ..." de abajo.
/// </summary>
public class Difficulty : MonoBehaviour
{
    [Header("Curvas de la run 1 (X = avance de 0 a 1)")]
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

    [Header("Al final de la ULTIMA run, respecto al final de la run 1")]
    [Tooltip("Cuantas veces mas enemigos por segundo. 1.45 en spawn, vida y dano a la vez = unas 3 veces mas dificil")]
    public float finalSpawnMultiplier = 1.45f;
    [Tooltip("Mas enemigos en pantalla a la vez. Cuidado: demasiados bajan los FPS en el navegador")]
    public float finalMaxActiveMultiplier = 1.3f;
    public float finalHealthMultiplier = 1.45f;
    public float finalDamageMultiplier = 1.45f;

    /// <summary>Avance medido en runs: 0 a 1 = run 1, 1 a 2 = run 2...</summary>
    float Progress => GameManager.Instance != null ? GameManager.Instance.RunProgress : 0f;

    // Dentro de la run 1 vale 1. Despues sube en linea recta hasta 'finalMult' al terminar la ultima run.
    float Ramp(float finalMult)
    {
        int total = RunPlan.Instance != null ? RunPlan.Instance.playableRuns : 3;
        float p = Progress;
        if (p <= 1f || total <= 1) return 1f;
        float k = Mathf.Clamp01((p - 1f) / (total - 1f));
        return Mathf.Lerp(1f, finalMult, k);
    }

    // La curva original cubre la run 1: de la run 2 en adelante se queda en su valor final y se aplica la rampa
    float Base(AnimationCurve curve) => curve.Evaluate(Mathf.Clamp01(Progress));

    public float SpawnRate => Base(spawnsPerSecond) * Ramp(finalSpawnMultiplier);
    public int MaxActive => Mathf.RoundToInt(Base(maxActiveEnemies) * Ramp(finalMaxActiveMultiplier));
    public float HealthMult => Base(healthMultiplier) * Ramp(finalHealthMultiplier);
    public float DamageMult => Base(damageMultiplier) * Ramp(finalDamageMultiplier);
}