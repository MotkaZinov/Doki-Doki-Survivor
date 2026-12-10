using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de resultados al terminar un nivel (por tiempo o por muerte).
///  - Guarda la partida y el PROGRESO en la nube.
///  - Si era el ultimo nivel jugable y lo superaste: lanza la animacion final.
///  - El boton principal lleva al siguiente nivel (o reintenta si moriste).
/// Poner en un objeto siempre activo; 'panel' es un hijo desactivado.
/// </summary>
public class EndScreenUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] Button restartButton;
    [Tooltip("OPCIONAL. Texto del boton: 'Siguiente nivel' si ganaste, 'Reintentar' si moriste")]
    [SerializeField] TMP_Text restartButtonText;
    [Tooltip("OPCIONAL. Texto pequeno que dice 'Guardando...' / 'Guardado' / error")]
    [SerializeField] TMP_Text saveStatusText;

    bool lastRunSurvived;
    bool finishedWithoutEnding;   // supero el ultimo nivel y aun no hay animacion final

    void Awake() => panel.SetActive(false);

    void Start()
    {
        GameManager.Instance.OnRunFinished += s => Show("Fin del nivel", s);
        GameManager.Instance.OnGameOver += s => Show("Has caido...", s);
        restartButton.onClick.AddListener(NextOrRetry);
    }

    void Show(string title, RunStats s)
    {
        lastRunSurvived = s.survived;
        var plan = RunPlan.Instance;
        finishedWithoutEnding = s.survived && plan != null
                                && plan.IsLastPlayable(s.runNumber) && string.IsNullOrEmpty(plan.endingScene);
        titleText.text = title;
        statsText.text =
            $"Nivel del juego: {s.runNumber}\n" +
            $"Puntuacion: {s.score}\n" +
            $"Enemigos eliminados: {s.enemiesKilled}\n" +
            $"Runas: {s.coins}\n" +
            $"Nivel de Usagi: {s.level}\n" +
            $"Tiempo: {Mathf.FloorToInt(s.durationSeconds / 60)}:{Mathf.FloorToInt(s.durationSeconds % 60):00}";

        if (restartButtonText != null)
            restartButtonText.text = finishedWithoutEnding ? "Volver al menu"
                                   : (s.survived ? "Siguiente nivel" : "Reintentar");

        panel.SetActive(true);
        StartCoroutine(SaveAndContinue(s));
    }

    IEnumerator SaveAndContinue(RunStats s)
    {
        var plan = RunPlan.Instance;
        bool isLast = plan != null && plan.IsLastPlayable(s.runNumber);

        restartButton.interactable = false;

        if (PlayerSession.IsLoggedIn)
        {
            SetStatus("Guardando progreso...");
            ApiResponse result = null;
            yield return ApiClient.SubmitRun(s, isLast, r => result = r);

            if (result != null && result.ok)
            {
                PlayerSession.SetProgress(result.run_actual, result.completado);
                SetStatus(s.survived && isLast
                    ? "Progreso guardado. Juego completado!"
                    : $"Progreso guardado. Proximo nivel: {PlayerSession.RunActual}");
            }
            else
            {
                SetStatus("No se pudo guardar: " + (result != null ? result.error : "error desconocido"));
            }
        }
        else
        {
            SetStatus("Sin sesion: la puntuacion y el progreso no se guardaron.");
        }

        // Ultimo nivel superado -> animacion final (el "nivel 4")
        if (s.survived && isLast && plan != null && !string.IsNullOrEmpty(plan.endingScene))
        {
            yield return new WaitForSecondsRealtime(1.5f);
            GameFlow.Load(plan.endingScene);
            yield break;
        }

        restartButton.interactable = true;
    }

    // Si gano -> "Siguiente nivel": se sigue en la MISMA escena con el mismo personaje (nueva run).
    // Si murio -> "Reintentar": partida nueva desde la run 1.
    // Si supero el ultimo nivel sin animacion final -> vuelve al menu.
    void NextOrRetry()
    {
        if (finishedWithoutEnding)
        {
            GameFlow.Load(RunPlan.Instance.afterEndingScene);
            return;
        }

        if (lastRunSurvived)
        {
            panel.SetActive(false);
            GameManager.Instance.StartNextRun();
            return;
        }

        GameFlow.StartPlaying(skipIntro: true);
    }

    void SetStatus(string text)
    {
        if (saveStatusText != null) saveStatusText.text = text;
        else Debug.Log(text);
    }
}