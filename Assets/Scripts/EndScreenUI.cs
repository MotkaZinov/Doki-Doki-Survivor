using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pantalla de resultados (run completada o muerte). Guarda la partida en la nube.
/// Poner en un objeto siempre activo; 'panel' es un hijo desactivado.
/// </summary>
public class EndScreenUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] Button restartButton;
    [SerializeField] Button menuButton;    
    [Tooltip("Opcional: texto pequeno que dice 'Guardando...' / 'Guardado' / error")]
    [SerializeField] TMP_Text saveStatusText;

    void Awake() => panel.SetActive(false);

    void Start()
    {
        GameManager.Instance.OnRunFinished += s => Show("Fin del nivel", s);
        GameManager.Instance.OnGameOver += s => Show("Has caido...", s);
        restartButton.onClick.AddListener(Restart);
    }

    void Show(string title, RunStats s)
    {
        titleText.text = title;
        statsText.text =
            $"Puntuacion: {s.score}\n" +
            $"Enemigos eliminados: {s.enemiesKilled}\n" +
            $"Runas: {s.coins}\n" +
            $"Nivel: {s.level}\n" +
            $"Tiempo: {Mathf.FloorToInt(s.durationSeconds / 60)}:{Mathf.FloorToInt(s.durationSeconds % 60):00}";
        panel.SetActive(true);
        StartCoroutine(Save(s));
    }

    IEnumerator Save(RunStats s)
    {
        if (!PlayerSession.IsLoggedIn)
        {
            SetStatus("Sin sesion: la puntuacion no se guardo.");
            yield break;
        }

        restartButton.interactable = false;
        if (menuButton != null) menuButton.interactable = false;        
        SetStatus("Guardando puntuacion...");

        ApiResponse result = null;
        yield return ApiClient.SubmitRun(s, r => result = r);

        SetStatus(result != null && result.ok
            ? "Puntuacion guardada."
            : "No se pudo guardar: " + (result != null ? result.error : "error desconocido"));
        restartButton.interactable = true;
        if (menuButton != null) menuButton.interactable = true;        
    }

    void SetStatus(string text)
    {
        if (saveStatusText != null) saveStatusText.text = text;
        else Debug.Log(text);
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}