using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pantalla de registro / inicio de sesion.
/// Poner en un objeto siempre activo (el Canvas de la escena de login o menu).
/// </summary>
public class LoginUI : MonoBehaviour
{
    [SerializeField] TMP_InputField nombreInput;
    [SerializeField] TMP_InputField passwordInput;
    [SerializeField] Button loginButton;
    [SerializeField] Button registerButton;
    [SerializeField] TMP_Text statusText;

    [Header("Despues de entrar")]
    [Tooltip("Escena a cargar al iniciar sesion (dejar vacio para solo lanzar el evento)")]
    [SerializeField] string sceneToLoad = "";
    [SerializeField] UnityEvent onLoggedIn;

    bool busy;

    void Start()
    {
        passwordInput.contentType = TMP_InputField.ContentType.Password;
        passwordInput.ForceLabelUpdate();
        loginButton.onClick.AddListener(() => { if (!busy) StartCoroutine(DoLogin(false)); });
        registerButton.onClick.AddListener(() => { if (!busy) StartCoroutine(DoLogin(true)); });
        SetStatus("");
    }

    IEnumerator DoLogin(bool register)
    {
        string nombre = nombreInput.text.Trim();
        string password = passwordInput.text;

        if (nombre.Length < 3 || nombre.Length > 24) { SetStatus("El nombre debe tener de 3 a 24 caracteres."); yield break; }
        if (password.Length < 4) { SetStatus("La contrasena debe tener al menos 4 caracteres."); yield break; }

        SetBusy(true);
        SetStatus(register ? "Creando cuenta..." : "Entrando...");

        ApiResponse result = null;
        var call = register ? ApiClient.Register(nombre, password, r => result = r)
                            : ApiClient.Login(nombre, password, r => result = r);
        yield return call;

        SetBusy(false);

        if (result != null && result.ok)
        {
            PlayerSession.Set(nombre, password);
            PlayerSession.SetProgress(result.run_actual, result.completado);
            SetStatus("Bienvenido, " + nombre + "!");
            onLoggedIn?.Invoke();
            if (!string.IsNullOrEmpty(sceneToLoad))
            {
                if (Application.CanStreamedLevelBeLoaded(sceneToLoad))
                {
                    SceneManager.LoadScene(sceneToLoad);
                }
                else
                {
                    Debug.LogError($"LoginUI: la escena '{sceneToLoad}' no existe o no esta en Build Profiles > Scene List.", this);
                    SetStatus($"No se encontro la escena '{sceneToLoad}'.");
                }
            }
        }
        else
        {
            SetStatus(result != null ? result.error : "Error desconocido.");
        }
    }

    void SetBusy(bool value)
    {
        busy = value;
        loginButton.interactable = !value;
        registerButton.interactable = !value;
    }

    void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }
}