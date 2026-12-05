using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


[Serializable]
public class SceneTrack
{
    [Tooltip("Nombre EXACTO de la escena")]
    public string sceneName;
    public AudioClip clip;
}


public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    /// <summary>Volumen de la musica (0 a 1).</summary>
    public static float MusicVolume { get; private set; } = 0.7f;
    /// <summary>Volumen de los efectos (0 a 1). Lo usa GameSfx.</summary>
    public static float SfxVolume { get; private set; } = 1f;

    const string MusicKey = "musicVolume";
    const string SfxKey = "sfxVolume";

    [SerializeField] AudioClip defaultMusic;
    [Tooltip("OPCIONAL. Cambia de cancion en escenas concretas. Las escenas que no aparezcan aqui siguen con la cancion actual")]
    [SerializeField] List<SceneTrack> sceneTracks = new List<SceneTrack>();
    [SerializeField] float fadeSeconds = 0.5f;

    AudioSource source;
    float fade = 1f;
    Coroutine switching;

    // Carga los volumenes guardados antes de que cargue la primera escena
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void LoadSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat(MusicKey, 0.7f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 1f);
        GameSfx.Volume = SfxVolume;
    }

    public static void SetMusicVolume(float v)
    {
        MusicVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(MusicKey, MusicVolume);
        if (Instance != null) Instance.ApplyVolume();
    }

    public static void SetSfxVolume(float v)
    {
        SfxVolume = Mathf.Clamp01(v);
        GameSfx.Volume = SfxVolume;
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
    }

    /// <summary>Guarda los volumenes en disco (en WebGL, en el almacenamiento del navegador).</summary>
    public static void SaveSettings() => PlayerPrefs.Save();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        ApplyVolume();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        if (Instance == this && source.clip == null) ChooseFor(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) SaveSettings();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) => ChooseFor(scene.name);

    void ChooseFor(string sceneName)
    {
        AudioClip target = null;
        foreach (var t in sceneTracks)
            if (t.clip != null && t.sceneName == sceneName) { target = t.clip; break; }

        // Sin cancion propia en esta escena: sigue la que suena (o la de por defecto si no suena nada)
        if (target == null) target = source.clip != null ? source.clip : defaultMusic;
        if (target == null) return;
        if (target == source.clip && source.isPlaying) return;

        if (switching != null) StopCoroutine(switching);
        switching = StartCoroutine(SwitchTo(target));
    }

    IEnumerator SwitchTo(AudioClip clip)
    {
        float dur = Mathf.Max(0.01f, fadeSeconds);
        float t = 0f;

        if (source.isPlaying)
        {
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                fade = 1f - Mathf.Clamp01(t / dur);
                ApplyVolume();
                yield return null;
            }
        }

        source.clip = clip;
        source.loop = true;
        source.Play();

        t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            fade = Mathf.Clamp01(t / dur);
            ApplyVolume();
            yield return null;
        }
        fade = 1f;
        ApplyVolume();
        switching = null;
    }

    void ApplyVolume()
    {
        if (source != null) source.volume = MusicVolume * fade;
    }
}