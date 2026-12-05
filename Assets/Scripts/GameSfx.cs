using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Reproductor de efectos de sonido. No necesita estar en la escena: se crea solo.
///   GameSfx.Play(clip, volumen, variacionDeTono, tiempoMinimoEntreRepeticiones);
/// - Si 'clip' es null no hace nada (asi los sonidos son opcionales).
/// - Evita que el mismo sonido se dispare decenas de veces por segundo (muchos enemigos golpeados a la vez).
/// - Funciona aunque el juego este en pausa (Time.timeScale = 0), como en el menu de nivel.
/// </summary>
public class GameSfx : MonoBehaviour
{
    /// <summary>Volumen general de efectos (0 a 1). Conectalo a tu slider de "Efectos".</summary>
    public static float Volume = 1f;

    const int VoiceCount = 12;

    static GameSfx instance;
    static readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

    AudioSource[] voices;
    int next;

    static GameSfx Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("GameSfx");
                instance = go.AddComponent<GameSfx>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    void Awake()
    {
        voices = new AudioSource[VoiceCount];
        for (int i = 0; i < VoiceCount; i++)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f; // sonido 2D
            voices[i] = s;
        }
    }

    public static void Play(AudioClip clip, float volume = 1f, float pitchVariation = 0f, float minInterval = 0.05f)
    {
        if (clip == null) return;

        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(clip, out float last) && now - last < minInterval) return;
        lastPlayed[clip] = now;

        var inst = Instance;
        var v = inst.voices[inst.next];
        inst.next = (inst.next + 1) % VoiceCount;

        v.clip = clip;
        v.volume = Mathf.Clamp01(volume * Volume);
        v.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        v.Play();
    }
}