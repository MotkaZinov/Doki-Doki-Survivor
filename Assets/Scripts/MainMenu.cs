using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Menu principal: muestra el nombre y el progreso del jugador, permite cerrar sesion
/// y reiniciar el progreso. Ponlo en el Canvas de la escena del menu.
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Tooltip("OPCIONAL. Texto donde se muestra 'Hola, nombre'")]
    [SerializeField] TMP_Text welcomeText;
    [Tooltip("OPCIONAL. Texto donde se muestra 'Nivel 2' o 'Juego completado'")]
    [SerializeField] TMP_Text progressText;
    [Tooltip("Nombre exacto de la escena de login")]
    [SerializeField] string loginScene = "Login";

    void Start()
    {
        Time.timeScale = 1f;
        if (welcomeText != null)
            welcomeText.text = PlayerSession.IsLoggedIn ? "Hola, " + PlayerSession.Nombre + "!" : "Jugando sin sesion";
        RefreshProgress();
    }

    void RefreshProgress()
    {
        if (progressText == null) return;
        if (!PlayerSession.IsLoggedIn) { progressText.text = ""; return; }

        // Cada partida nueva empieza en la run 1, asi que solo se muestra si ya completo el juego
        progressText.text = PlayerSession.Completado ? "Juego completado" : "";
    }

    /// <summary>Conectalo al boton "Cerrar sesion".</summary>
    public void Logout()
    {
        PlayerSession.Clear();
        if (!Application.CanStreamedLevelBeLoaded(loginScene))
        {
            Debug.LogError($"MainMenuUI: la escena '{loginScene}' no existe o no esta en Build Profiles.", this);
            return;
        }
        SceneManager.LoadScene(loginScene);
    }

    /// <summary>Conectalo a un boton "Reiniciar progreso": vuelve al nivel 1.</summary>
    public void ResetProgress()
    {
        if (PlayerSession.IsLoggedIn) StartCoroutine(DoReset());
    }

    IEnumerator DoReset()
    {
        ApiResponse res = null;
        yield return ApiClient.ResetProgress(r => res = r);
        if (res != null && res.ok) PlayerSession.SetProgress(res.run_actual, res.completado);
        RefreshProgress();
    }
}