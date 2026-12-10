using System;
using UnityEngine;

public enum GameState { Playing, Paused, LevelUp, Finished, GameOver }

/// <summary>Datos de la run. Lo que se manda a la nube.</summary>
[Serializable]
public class RunStats
{
    public int score;          // puntuacion (ranking)
    public int coins;          // runas RECOLECTADAS en total (lo que se guarda en la nube)
    public int enemiesKilled;
    public int level = 1;      // nivel alcanzado por Usagi dentro de la run (por XP)
    public int runNumber = 1;  // nivel del juego (1, 2, 3...)
    public bool survived;      // true = sobrevivio hasta el final del tiempo
    public float durationSeconds;

    [Serializable]
    class CloudPayload
    {
        public string nombre;
        public int puntuacion;
        public int nivel;
        public int monedas;
        public int enemigos;
        public int run;
    }

    public string ToCloudJson(string alias)
    {
        return JsonUtility.ToJson(new CloudPayload
        {
            nombre = alias, puntuacion = score, nivel = level,
            monedas = coins, enemigos = enemiesKilled, run = runNumber
        });
    }
}

/// <summary>
/// Controla estado, timer de la run, puntuacion, runas y XP/nivel.
/// - Stats.coins = runas recolectadas en total (se envia a la nube).
/// - CoinBalance = runas disponibles para gastar en la tienda.
/// - RunNumber = nivel del juego que se esta jugando (sale del progreso guardado del jugador).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias")]
    [SerializeField] PlayerController player;

    [Header("Run")]
    [SerializeField] float runDurationSeconds = 300f; // 5 min
    [Tooltip("Run con la que EMPIEZA cada partida nueva (normalmente 1)")]
    [SerializeField] int runNumber = 1;
    [Tooltip("SOLO EN EL EDITOR, para pruebas: fuerza el nivel (1, 2, 3...). 0 = usar el progreso real del jugador")]
    [SerializeField] int forceRunNumber = 0;

    [Header("Nivel dentro de la run")]
    [SerializeField] int baseXpToLevel = 5;
    [SerializeField] float xpGrowth = 1.3f;

    public GameState State { get; private set; } = GameState.Playing;
    public PlayerController Player => player;
    public RunStats Stats { get; } = new RunStats();
    public int RunNumber { get; private set; } = 1;
    public float Elapsed { get; private set; }
    public float Remaining => Mathf.Max(0f, runDurationSeconds - Elapsed);
    public float NormalizedTime => Mathf.Clamp01(Elapsed / runDurationSeconds);
    public float ElapsedMinutes => Elapsed / 60f;   // minutos de la run actual (los jefes usan esto)

    // Tiempo acumulado de TODA la partida (suma de las runs anteriores + la actual).
    // La dificultad y la aparicion de tipos de enemigo usan este tiempo para no reiniciarse.
    float previousRunsSeconds;
    public float TotalElapsed => previousRunsSeconds + Elapsed;
    public float TotalMinutes => TotalElapsed / 60f;
    /// <summary>Avance medido en runs: 0 a 1 = run 1, 1 a 2 = run 2, etc.</summary>
    public float RunProgress => TotalElapsed / Mathf.Max(1f, runDurationSeconds);
    public int Xp { get; private set; }
    public int XpToNext { get; private set; }
    public int CoinBalance { get; private set; }

    public event Action<int, int> OnXpChanged;   // (xp, necesaria)
    public event Action<int> OnCoinsChanged;     // saldo disponible
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLevelUp;          // abre el menu de mejoras
    public event Action<RunStats> OnRunFinished;
    public event Action<RunStats> OnGameOver;
    public event Action<int> OnRunStarted;       // al pasar a la siguiente run (sin recargar la escena)

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        XpToNext = baseXpToLevel;
        RunNumber = ResolveRunNumber();
        Stats.runNumber = RunNumber;
    }

    int ResolveRunNumber()
    {
        // Toda partida nueva empieza en la run indicada aqui (1). El progreso guardado en el servidor se ignora.
        int run = runNumber;
#if UNITY_EDITOR
        if (forceRunNumber > 0) run = forceRunNumber;
#endif
        var plan = RunPlan.Instance;
        int max = plan != null ? plan.playableRuns : int.MaxValue;
        return Mathf.Clamp(run, 1, max);
    }

    void Start()
    {
        player.OnDied += HandlePlayerDied;
        OnXpChanged?.Invoke(Xp, XpToNext);
    }

    void Update()
    {
        if (State != GameState.Playing) return;
        Elapsed += Time.deltaTime;
        if (Elapsed >= runDurationSeconds) FinishRun();
    }

    public void RegisterKill(EnemyData data)
    {
        Stats.enemiesKilled++;
        Stats.score += data.scoreValue;
        OnScoreChanged?.Invoke(Stats.score);
    }

    public void AddCoins(int amount)
    {
        Stats.coins += amount;
        CoinBalance += amount;
        OnCoinsChanged?.Invoke(CoinBalance);
    }

    /// <summary>Gasta runas del saldo. Devuelve false si no alcanza.</summary>
    public bool TrySpendCoins(int amount)
    {
        if (amount < 0 || CoinBalance < amount) return false;
        CoinBalance -= amount;
        OnCoinsChanged?.Invoke(CoinBalance);
        return true;
    }

    public void AddXp(int amount)
    {
        Xp += amount;
        bool leveled = false;
        while (Xp >= XpToNext)
        {
            Xp -= XpToNext;
            XpToNext = Mathf.CeilToInt(XpToNext * xpGrowth);
            Stats.level++;
            leveled = true;
        }
        OnXpChanged?.Invoke(Xp, XpToNext);

        if (leveled)
        {
            State = GameState.LevelUp;
            Time.timeScale = 0f;
            OnLevelUp?.Invoke(Stats.level);
        }
    }

    /// <summary>Se llama cuando el jugador termina con el menu de mejoras.</summary>
    public void ResumeAfterLevelUp()
    {
        if (State != GameState.LevelUp) return;
        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void SetPaused(bool paused)
    {
        if (State != GameState.Playing && State != GameState.Paused) return;
        State = paused ? GameState.Paused : GameState.Playing;
        Time.timeScale = paused ? 0f : 1f;
    }

    /// <summary>
    /// Pasa a la siguiente run SIN recargar la escena: mismo personaje, armas, mejoras, nivel, XP,
    /// runas, puntos y vida. Reinicia el tiempo de la run y limpia lo que quedo en pantalla.
    /// La dificultad NO se reinicia: sigue subiendo desde donde iba.
    /// </summary>
    public void StartNextRun()
    {
        if (State != GameState.Finished) return;

        previousRunsSeconds += runDurationSeconds;
        Elapsed = 0f;
        RunNumber++;
        Stats.runNumber = RunNumber;
        Stats.survived = false;
        Stats.durationSeconds = 0f;

        RunCleanup.ClearAll();

        State = GameState.Playing;
        Time.timeScale = 1f;
        OnRunStarted?.Invoke(RunNumber);
    }

    void FinishRun()
    {
        State = GameState.Finished;
        Stats.survived = true;
        Stats.durationSeconds = Elapsed;
        Time.timeScale = 0f;
        OnRunFinished?.Invoke(Stats);
    }

    void HandlePlayerDied()
    {
        State = GameState.GameOver;
        Stats.survived = false;
        Stats.durationSeconds = Elapsed;
        Time.timeScale = 0f;
        OnGameOver?.Invoke(Stats);
    }
}