using UnityEngine;
using UnityEngine.Playables;

/// <summary>
/// Pausa el Timeline para mostrar el dialogo y lo reanuda cuando termina.
/// </summary>
public class CinematicController : MonoBehaviour
{
    [SerializeField] PlayableDirector director;   // el Timeline de la cinematica
    [SerializeField] IntroDialogue dialogue;      // el sistema de dialogos

    /// <summary>Conectar al Signal Receiver (la senal del punto de pausa).</summary>
    public void PauseAndStartDialogue()
    {
        SetTimelineSpeed(0.0);
        dialogue.OnIntroAnimationFinished();
    }

    /// <summary>Conectar al evento "On Dialogue Finished" del IntroDialogue.</summary>
    public void ResumeCinematic()
    {
        SetTimelineSpeed(1.0);
    }

    void SetTimelineSpeed(double speed)
    {
        if (director != null && director.playableGraph.IsValid())
            director.playableGraph.GetRootPlayable(0).SetSpeed(speed);
    }
}