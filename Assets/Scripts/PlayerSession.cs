using UnityEngine;

/// <summary>
/// Sesion del jugador en memoria (sobrevive entre escenas, no entre recargas de pagina).
/// Incluye su progreso: el nivel que le toca jugar.
/// </summary>
public static class PlayerSession
{
    public static string Nombre { get; private set; }
    public static string Password { get; private set; }

    /// <summary>Nivel que le toca jugar. Si es mayor que los niveles jugables, toca la animacion final.</summary>
    public static int RunActual { get; private set; } = 1;
    public static bool Completado { get; private set; }

    public static bool IsLoggedIn => !string.IsNullOrEmpty(Nombre) && !string.IsNullOrEmpty(Password);

    public static void Set(string nombre, string password)
    {
        Nombre = nombre;
        Password = password;
        RunActual = 1;
        Completado = false;
    }

    public static void SetProgress(int runActual, bool completado)
    {
        RunActual = Mathf.Max(1, runActual);
        Completado = completado;
    }

    public static void Clear()
    {
        Nombre = null;
        Password = null;
        RunActual = 1;
        Completado = false;
    }
}