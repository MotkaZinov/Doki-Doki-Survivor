using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.UI;

public class IntroDialogue : MonoBehaviour
{
    [System.Serializable]
    public class Line
    {
        public Sprite portrait;
        [TextArea(2, 5)] public string text;   // texto del dialogo
    }

    [Header("UI")]
    [SerializeField] GameObject dialoguePanel;   // el cuadro completo (empieza oculto)
    [SerializeField] TMP_Text dialogueText;      // texto del dialogo
    [SerializeField] Image portraitImage;        // imagen donde se muestra la cara

    [Header("Dialogos")]
    [SerializeField] Line[] lines;

    [Header("Tiempos")]
    [SerializeField] float delayAfterAnimation = 1f;   // espera antes de mostrar el cuadro
    [SerializeField] float charactersPerSecond = 40f;  // velocidad de escritura

    [Header("Opcional: si la intro es un Timeline")]
    [SerializeField] PlayableDirector introDirector;

    [Header("Al terminar todos los dialogos")]
    public UnityEvent onDialogueFinished;

    bool started;

    void Awake()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (portraitImage != null) portraitImage.preserveAspect = true;
    }

    void OnEnable()
    {
        if (introDirector != null) introDirector.stopped += OnDirectorStopped;
    }

    void OnDisable()
    {
        if (introDirector != null) introDirector.stopped -= OnDirectorStopped;
    }

    void OnDirectorStopped(PlayableDirector director) => OnIntroAnimationFinished();

    /// <summary>
    /// Llamar cuando termina la animacion inicial
    /// (Animation Event en el ultimo cuadro, o automaticamente si usas Timeline).
    /// </summary>
    public void OnIntroAnimationFinished()
    {
        if (started) return;   // evita iniciar dos veces
        started = true;
        StartCoroutine(RunDialogue());
    }

    IEnumerator RunDialogue()
    {
        // Tiempo real: funciona aunque el juego este en pausa (timeScale = 0)
        yield return new WaitForSecondsRealtime(delayAfterAnimation);

        dialoguePanel.SetActive(true);
        yield return null;   // evita que un clic anterior cuente como avance

        foreach (Line line in lines)
        {
            ShowPortrait(line.portrait);

            // 1) Escribe el texto (un clic lo completa de golpe)
            yield return TypeLine(line.text);

            // 2) Espera un frame para que el clic que completo el texto no avance tambien
            yield return null;

            // 3) Espera un clic en cualquier parte para pasar al siguiente dialogo
            while (!ClickedThisFrame()) yield return null;

            // 4) Espera un frame para que ESTE clic no complete el texto siguiente
            yield return null;   // <-- CORRECCION
        }

        dialoguePanel.SetActive(false);
        onDialogueFinished?.Invoke();
    }

    void ShowPortrait(Sprite sprite)
    {
        if (portraitImage == null) return;
        portraitImage.sprite = sprite;
        portraitImage.enabled = sprite != null;   // sin sprite, se oculta la imagen
    }

    IEnumerator TypeLine(string text)
    {
        dialogueText.text = text;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();
        int total = dialogueText.textInfo.characterCount;

        float visible = 0f;
        while (dialogueText.maxVisibleCharacters < total)
        {
            // Clic durante la escritura: mostrar todo el texto de golpe
            if (ClickedThisFrame())
            {
                dialogueText.maxVisibleCharacters = total;
                yield break;
            }

            visible += charactersPerSecond * Time.unscaledDeltaTime;
            dialogueText.maxVisibleCharacters = Mathf.Min(total, Mathf.FloorToInt(visible));
            yield return null;
        }
    }

    static bool ClickedThisFrame()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) return true;
        return false;
    }
}