using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pantalla de resultados (run completada o muerte).
/// Aqui es donde luego se envian los datos a la nube.
/// Poner en un objeto siempre activo; 'panel' es un hijo desactivado.
/// </summary>
public class EndScreenUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] Button restartButton;
    [SerializeField] string playerAlias = "Jugador"; // luego vendra del login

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

        // TODO: enviar a la nube con UnityWebRequest. Por ahora solo lo vemos en consola.
        Debug.Log("JSON para la API: " + s.ToCloudJson(playerAlias));
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}