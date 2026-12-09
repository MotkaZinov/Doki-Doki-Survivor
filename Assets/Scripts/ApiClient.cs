using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[Serializable]
public class ApiResponse
{
    public bool ok;
    public string error;
    public int idjugadores;
    public string nombre;
    public int idpartida;
    public int run_actual;     // nivel que le toca jugar
    public bool completado;    // ya termino el juego
}

[Serializable]
public class ScoreRow
{
    public string nombre;
    public int puntuacion;
    public int nivel;
    public int enemigos;
    public int run;
    public int runas;
    public string fecha;
}

[Serializable]
public class TopResponse
{
    public bool ok;
    public string error;
    public ScoreRow[] scores;
}

[Serializable]
public class RankRow
{
    public string nombre;
    public int total_puntos;   // suma de todas sus partidas
    public int partidas;
    public int mejor_partida;
}

[Serializable]
public class Top5Response
{
    public bool ok;
    public string error;
    public RankRow[] ranking;
}

/// <summary>
/// Comunicacion con la API. Todos los metodos son corrutinas:
///   StartCoroutine(ApiClient.Login(nombre, pass, r => { ... }));
/// </summary>
public static class ApiClient
{
    // Se usa en el Editor y en builds que no estan en un servidor web.
    const string DefaultBaseUrl = "http://172.237.131.169/api";

    public static string BaseUrl
    {
        get
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // En el navegador usamos el mismo servidor desde el que se cargo el juego.
            string page = Application.absoluteURL;
            if (!string.IsNullOrEmpty(page) && !page.Contains("localhost") && !page.Contains("127.0.0.1"))
                return new Uri(page).GetLeftPart(UriPartial.Authority) + "/api";
#endif
            return DefaultBaseUrl;
        }
    }

    [Serializable] class Credentials { public string nombre; public string password; }

    [Serializable]
    class RunPayload
    {
        public string nombre;
        public string password;
        public int puntuacion;
        public int nivel;
        public int enemigos;
        public int run;
        public int runas;
        public bool superada;
        public bool ultima;
    }

    // ---------- Metodos publicos ----------
    public static IEnumerator Register(string nombre, string password, Action<ApiResponse> done)
    {
        string json = JsonUtility.ToJson(new Credentials { nombre = nombre, password = password });
        yield return Request("POST", "/register", json, (reached, body) => done(ParseResponse(reached, body)));
    }

    public static IEnumerator Login(string nombre, string password, Action<ApiResponse> done)
    {
        string json = JsonUtility.ToJson(new Credentials { nombre = nombre, password = password });
        yield return Request("POST", "/login", json, (reached, body) => done(ParseResponse(reached, body)));
    }

    public static IEnumerator SubmitRun(RunStats s, bool ultima, Action<ApiResponse> done)
    {
        string json = JsonUtility.ToJson(new RunPayload
        {
            nombre = PlayerSession.Nombre,
            password = PlayerSession.Password,
            puntuacion = s.score,
            nivel = s.level,
            enemigos = s.enemiesKilled,
            run = s.runNumber,
            runas = s.coins,
            superada = s.survived,
            ultima = ultima
        });
        yield return Request("POST", "/scores", json, (reached, body) => done(ParseResponse(reached, body)));
    }

    public static IEnumerator GetTop(Action<TopResponse> done)
    {
        yield return Request("GET", "/scores/top", null, (reached, body) =>
        {
            TopResponse r = null;
            if (reached)
            {
                try { r = JsonUtility.FromJson<TopResponse>(body); } catch { }
            }
            if (r == null)
                r = new TopResponse { ok = false, error = reached ? "El servidor no respondio correctamente" : "No se pudo conectar con el servidor" };
            done(r);
        });
    }

    public static IEnumerator GetTop5(Action<Top5Response> done)
    {
        yield return Request("GET", "/ranking/top5", null, (reached, body) =>
        {
            Top5Response r = null;
            if (reached)
            {
                try { r = JsonUtility.FromJson<Top5Response>(body); } catch { }
            }
            if (r == null)
                r = new Top5Response { ok = false, error = reached ? "El servidor no respondio correctamente" : "No se pudo conectar con el servidor" };
            if (r.ranking == null) r.ranking = new RankRow[0];
            done(r);
        });
    }

    public static IEnumerator ResetProgress(Action<ApiResponse> done)
    {
        string json = JsonUtility.ToJson(new Credentials { nombre = PlayerSession.Nombre, password = PlayerSession.Password });
        yield return Request("POST", "/progress/reset", json, (reached, body) => done(ParseResponse(reached, body)));
    }

    // ---------- Internos ----------
    static IEnumerator Request(string method, string path, string json, Action<bool, string> done)
    {
        using (var req = new UnityWebRequest(BaseUrl + path, method))
        {
            if (json != null)
            {
                req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
                req.SetRequestHeader("Content-Type", "application/json");
            }
            req.downloadHandler = new DownloadHandlerBuffer();
            req.timeout = 10;

            yield return req.SendWebRequest();

            // ProtocolError (400, 401, 500...) si llego al servidor: el cuerpo trae el mensaje.
            bool reached = req.result != UnityWebRequest.Result.ConnectionError;
            done(reached, req.downloadHandler != null ? req.downloadHandler.text : "");
        }
    }

    static ApiResponse ParseResponse(bool reached, string body)
    {
        if (!reached)
            return new ApiResponse { ok = false, error = "No se pudo conectar con el servidor" };
        try
        {
            var r = JsonUtility.FromJson<ApiResponse>(body);
            if (r != null) return r;
        }
        catch { }
        return new ApiResponse { ok = false, error = "El servidor no respondio correctamente" };
    }
}