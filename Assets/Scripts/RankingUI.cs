using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de ranking: Top 5 jugadores por puntos ACUMULADOS de todas sus partidas.
/// Poner en un objeto siempre activo; 'panel' es un hijo desactivado.
/// Conecta el boton "Ranking" del menu a 'openButton' (o llama a Open() desde su OnClick).
/// </summary>
public class RankingUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text[] rowTexts;      // 5 textos, uno por puesto
    [SerializeField] TMP_Text statusText;
    [SerializeField] Button openButton;        // opcional
    [SerializeField] Button closeButton;

    void Awake() => panel.SetActive(false);

    void Start()
    {
        if (openButton != null) openButton.onClick.AddListener(Open);
        if (closeButton != null) closeButton.onClick.AddListener(() => panel.SetActive(false));
    }

    public void Open()
    {
        panel.SetActive(true);
        StartCoroutine(Load());
    }

    IEnumerator Load()
    {
        foreach (var t in rowTexts) t.text = "";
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
                rowTexts[i].text = $"{i + 1}. {r.nombre}  -  {r.total_puntos}";
            }
        }
    }

    void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }
}
