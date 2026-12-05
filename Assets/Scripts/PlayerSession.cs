/// <summary>
/// Sesion del jugador en memoria (sobrevive entre escenas, no entre recargas de pagina).
/// </summary>
public static class PlayerSession
{
    public static string Nombre { get; private set; }
    public static string Password { get; private set; }
    public static bool IsLoggedIn => !string.IsNullOrEmpty(Nombre) && !string.IsNullOrEmpty(Password);

    public static void Set(string nombre, string password)
    {
        Nombre = nombre;
        Password = password;
    }

    public static void Clear()
    {
        Nombre = null;
        Password = null;
    }
}
