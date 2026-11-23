using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>Esc o boton de pausa. Poner en un objeto siempre activo (Canvas).</summary>
public class PauseUI : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] Button pauseButton;   // opcional (las dos barritas del HUD)
    [SerializeField] Button resumeButton;

    void Awake() => panel.SetActive(false);

    void Start()
    {
        if (pauseButton != null) pauseButton.onClick.AddListener(() => SetPaused(true));
        if (resumeButton != null) resumeButton.onClick.AddListener(() => SetPaused(false));
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetPaused(!panel.activeSelf);
    }

    void SetPaused(bool paused)
    {
        var gm = GameManager.Instance;
        if (gm.State != GameState.Playing && gm.State != GameState.Paused) return;
        panel.SetActive(paused);
        gm.SetPaused(paused);
    }
}