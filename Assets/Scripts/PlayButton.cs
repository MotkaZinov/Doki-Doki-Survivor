using UnityEngine;

/// <summary>
/// Pon este componente en un objeto del menu principal y conecta el boton "Jugar" a PlayButton > Play ().
/// Reemplaza al SceneLoader.Load("Level_1") que tenia ese boton.
/// </summary>
public class PlayButton : MonoBehaviour
{
    [SerializeField] AudioClip clickSound;
    [Range(0f, 1f)] [SerializeField] float volume = 0.8f;

    public void Play()
    {
        GameSfx.Play(clickSound, volume);
        GameFlow.StartPlaying(false);
    }
}