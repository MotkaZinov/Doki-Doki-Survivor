using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Reglas de navegacion entre escenas: Jugar -> cinematica -> gameplay -> ... -> animacion final.</summary>
public static class GameFlow
{
    /// <summary>Nivel que le toca jugar al jugador (1 si no hay sesion).</summary>
    public static int CurrentRun => PlayerSession.IsLoggedIn ? Mathf.Max(1, PlayerSession.RunActual) : 1;

    /// <summary>
    /// Boton "Jugar" / "Siguiente nivel". Decide solo:
    ///  - si ya completo todo      -> animacion final
    ///  - si toca cinematica       -> cinematica (que despues lleva al gameplay)
    ///  - en cualquier otro caso   -> gameplay directo
    /// </summary>
    public static void StartPlaying(bool skipIntro = false)
    {
        var plan = RunPlan.Instance;
        if (plan == null)
        {
            Debug.LogError("GameFlow: falta el asset RunPlan. Crealo en Assets/Resources/RunPlan (Create > DokiDoki > Run Plan).");
            return;
        }

        // Siempre empieza una partida NUEVA desde la run 1: el progreso guardado en el servidor
        // se ignora (solo se continua de una run a la siguiente DENTRO de la misma partida).
        bool showIntro = !skipIntro && !string.IsNullOrEmpty(plan.introScene);
        Load(showIntro ? plan.introScene : plan.gameplayScene);
    }

    /// <summary>Lo usan las cinematicas al terminar.</summary>
    public static void GoTo(CinematicDestination destination, string customScene)
    {
        var plan = RunPlan.Instance;
        switch (destination)
        {
            case CinematicDestination.Gameplay: Load(plan != null ? plan.gameplayScene : customScene); break;
            case CinematicDestination.AfterEnding: Load(plan != null ? plan.afterEndingScene : customScene); break;
            default: Load(customScene); break;
        }
    }

    public static void Load(string scene)
    {
        if (string.IsNullOrEmpty(scene))
        {
            Debug.LogError("GameFlow: el nombre de la escena esta vacio. Revisa el asset RunPlan.");
            return;
        }
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"GameFlow: la escena '{scene}' no existe o no esta en Build Profiles > Scene List.");
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}