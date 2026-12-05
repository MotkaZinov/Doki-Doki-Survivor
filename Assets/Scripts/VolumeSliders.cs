using UnityEngine;
using UnityEngine.UI;


public class VolumeSliders : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [Tooltip("OPCIONAL. Sonido corto al mover una barra (tu 'BajarSubirVolumen')")]
    [SerializeField] AudioClip changeSound;
    [Range(0f, 1f)] [SerializeField] float changeSoundVolume = 0.6f;

    void Awake()
    {
        if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    void OnEnable()
    {
        // Mostrar los valores actuales sin disparar sonidos
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(MusicManager.MusicVolume);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(MusicManager.SfxVolume);
    }

    void OnDisable() => MusicManager.SaveSettings();

    void OnMusicChanged(float value)
    {
        MusicManager.SetMusicVolume(value);
        GameSfx.Play(changeSound, changeSoundVolume, 0f, 0.12f);
    }

    void OnSfxChanged(float value)
    {
        MusicManager.SetSfxVolume(value);
        GameSfx.Play(changeSound, changeSoundVolume, 0f, 0.12f);
    }
}