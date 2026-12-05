using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [Header("Sonido (opcional)")]
    [SerializeField] AudioClip clickSound;
    [Range(0f, 1f)] [SerializeField] float clickVolume = 0.8f;

    public void Load(string sceneName)
    {
        GameSfx.Play(clickSound, clickVolume);  
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        GameSfx.Play(clickSound, clickVolume);   
        Application.Quit();
    }
}