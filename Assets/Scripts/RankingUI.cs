using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Pantalla de ranking tipo clasificatoria: Top 1 al 5 por puntos ACUMULADOS de todas sus partidas.
///
/// Uso recomendado: el ranking es su PROPIA ESCENA. Pon este script en un objeto de esa escena,
/// deja 'Load On Start' activado y escribe en 'Back Scene' el nombre de la escena a la que
/// debe volver el boton Volver. 'Panel' se deja vacio.
///
/// Cada texto de fila debe tener alineacion IZQUIERDA y sin ajuste de linea.
/// </summary>
public class RankingUI : MonoBehaviour
{
    [Tooltip("OPCIONAL. Solo si el ranking es un panel dentro de otra escena")]
    [SerializeField] GameObject panel;
    [Tooltip("5 textos, uno por puesto (de arriba hacia abajo)")]
    [SerializeField] TMP_Text[] rowTexts;
    [SerializeField] TMP_Text statusText;

    [Header("Navegacion")]
    [Tooltip("Boton Volver")]
    [FormerlySerializedAs("closeButton"), SerializeField] Button backButton;
    [Tooltip("Escena a la que vuelve el boton Volver (nombre EXACTO, y debe estar en Build Profiles). Vacio = solo cierra el panel")]
    [SerializeField] string backScene = "";
    [Tooltip("Cargar el ranking apenas se abre la escena. Desactivalo solo si usas 'Panel' con un boton para abrirlo")]
    [SerializeField] bool loadOnStart = true;
    [Tooltip("OPCIONAL. Boton que abre el panel (solo si usas 'Panel')")]
    [SerializeField] Button openButton;

    [Header("Estilo de las filas")]
    [Tooltip("Donde empieza la columna de puntos, en % del ancho del texto")]
    [Range(30f, 90f)] [SerializeField] float scoreColumnPercent = 65f;
    [SerializeField] Color goldColor = new Color32(201, 151, 0, 255);
    [SerializeField] Color silverColor = new Color32(124, 138, 153, 255);
    [SerializeField] Color bronzeColor = new Color32(160, 97, 43, 255);
    [SerializeField] Color otherColor = new Color32(90, 61, 58, 255);
    [SerializeField] Color emptyColor = new Color32(150, 130, 120, 255);

    void Awake()
    {
        if (panel != null && !loadOnStart) panel.SetActive(false);
    }

    void Start()
    {
        Time.timeScale = 1f; // por si se llega desde una pantalla que dejo el juego en pausa

        if (openButton != null) openButton.onClick.AddListener(Open);
        if (backButton != null) backButton.onClick.AddListener(Back);

        if (loadOnStart)
        {
            if (panel != null) panel.SetActive(true);
            StartCoroutine(Load());
        }
    }

    public void Open()
    {
        if (panel != null) panel.SetActive(true);
        StartCoroutine(Load());
    }

    public void Back()
    {
        if (!string.IsNullOrEmpty(backScene))
        {
            if (!Application.CanStreamedLevelBeLoaded(backScene))
            {
                Debug.LogError($"RankingUI: la escena '{backScene}' no existe o no esta en Build Profiles > Scene List.", this);
                SetStatus($"No se encontro la escena '{backScene}'.");
                return;
            }
            SceneManager.LoadScene(backScene);
        }
        else if (panel != null)
        {
            panel.SetActive(false);
        }
    }

    IEnumerator Load()
    {
        for (int i = 0; i < rowTexts.Length; i++) rowTexts[i].text = "";
        SetStatus("Cargando...");

        Top5Response result = null;
        yield return ApiClient.GetTop5(r => result = r);

        if (result == null || !result.ok)
        {
            SetStatus(result != null ? result.error : "Error desconocido");
            yield break;
        }

        SetStatus(result.ranking.Length == 0 ? "Aun no hay partidas guardadas." : "");

        for (int i = 0; i < rowTexts.Length; i++)
        {
            if (i < result.ranking.Length)
            {
                var r = result.ranking[i];
                bool me = PlayerSession.IsLoggedIn &&
                          string.Equals(r.nombre, PlayerSession.Nombre, StringComparison.OrdinalIgnoreCase);
                string hex = ColorUtility.ToHtmlStringRGB(RankColor(i));
                rowTexts[i].text =
                    $"<color=#{hex}>{i + 1}.  {r.nombre}{(me ? " (tu)" : "")}<pos={scoreColumnPercent}%>{r.total_puntos}</color>";
            }
            else
            {
                // Puestos vacios: el tablero siempre muestra los 5 lugares
                string hex = ColorUtility.ToHtmlStringRGB(emptyColor);
                rowTexts[i].text = $"<color=#{hex}>{i + 1}.  ---</color>";
            }
        }
    }

    Color RankColor(int index)
    {
        switch (index)
        {
            case 0: return goldColor;
            case 1: return silverColor;
            case 2: return bronzeColor;
            default: return otherColor;
        }
    }

    void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }
}