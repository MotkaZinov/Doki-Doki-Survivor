using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

/// <summary>
/// Ponlo en la escena de CUALQUIER cinematica (por ejemplo la que hizo tu companera)
/// para que, al terminar, el juego pase a la siguiente escena. Sirve con:
///  - una Timeline        -> arrastra su PlayableDirector (su Wrap Mode debe ser None)
///  - algo de duracion fija -> pon 'Seconds To End'
///  - o solo con saltar    -> el jugador pulsa Espacio / Enter / clic / Esc
/// </summary>
public class CinematicEnd : MonoBehaviour
{
    [Header("A donde ir al terminar")]
    [SerializeField] CinematicDestination destination = CinematicDestination.Gameplay;
    [Tooltip("Solo si 'Destination' es CustomScene: nombre exacto de la escena")]
    [SerializeField] string customScene = "";

    [Header("Cuando termina la cinematica")]
    [Tooltip("Si la cinematica es una Timeline, arrastra aqui su PlayableDirector")]
    [SerializeField] PlayableDirector director;
    [Tooltip("Si es mayor que 0, cambia de escena pasados estos segundos")]
    [SerializeField] float secondsToEnd = 0f;

    [Header("Saltar")]
    [SerializeField] bool allowSkip = true;
    [Tooltip("Segundos antes de poder saltar (evita saltarla por error con el clic del boton Jugar)")]
    [SerializeField] float skipDelay = 0.6f;

    bool done;
    float elapsed;

    void Start()
    {
        Time.timeScale = 1f;
        if (director != null) director.stopped += OnDirectorStopped;
    }

    void OnDestroy()
    {
        if (director != null) director.stopped -= OnDirectorStopped;
    }

    void OnDirectorStopped(PlayableDirector d) => Finish();

    void Update()
    {
        if (done) return;
        elapsed += Time.unscaledDeltaTime;

        if (secondsToEnd > 0f && elapsed >= secondsToEnd) { Finish(); return; }
        if (allowSkip && elapsed >= skipDelay && SkipPressed()) Finish();
    }

    static bool SkipPressed()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        return (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
            || (mouse != null && mouse.leftButton.wasPressedThisFrame);
    }

    /// <summary>Tambien puedes llamarlo desde un boton "Saltar" o desde una senal de la Timeline.</summary>
    public void Finish()
    {
        if (done) return;
        done = true;
        GameFlow.GoTo(destination, customScene);
    }
}