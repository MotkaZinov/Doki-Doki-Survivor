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
    public int level = 1;      // nivel alcanzado dentro de la run (por XP)
    public int runNumber = 1;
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
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Referencias")]
    [SerializeField] PlayerController player;

    [Header("Run")]
    [SerializeField] float runDurationSeconds = 300f; // 5 min
    [SerializeField] int runNumber = 1;

    [Header("Nivel dentro de la run")]
    [SerializeField] int baseXpToLevel = 5;
    [SerializeField] float xpGrowth = 1.3f;

    public GameState State { get; private set; } = GameState.Playing;
    public PlayerController Player => player;
    public RunStats Stats { get; } = new RunStats();
    public float Elapsed { get; private set; }
    public float Remaining => Mathf.Max(0f, runDurationSeconds - Elapsed);
    public float NormalizedTime => Mathf.Clamp01(Elapsed / runDurationSeconds);
    public float ElapsedMinutes => Elapsed / 60f;
    public int Xp { get; private set; }
    public int XpToNext { get; private set; }
    public int CoinBalance { get; private set; }

    public event Action<int, int> OnXpChanged;   // (xp, necesaria)
    public event Action<int> OnCoinsChanged;     // saldo disponible
    public event Action<int> OnScoreChanged;
    public event Action<int> OnLevelUp;          // abre la tienda y luego el panel de mejoras
    public event Action<RunStats> OnRunFinished;
    public event Action<RunStats> OnGameOver;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        XpToNext = baseXpToLevel;
        Stats.runNumber = runNumber;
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

    /// <summary>Se llama cuando el jugador termina con la tienda y el panel de mejoras.</summary>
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

    void FinishRun()
    {
        State = GameState.Finished;
        Stats.durationSeconds = Elapsed;
        Time.timeScale = 0f;
        OnRunFinished?.Invoke(Stats);
    }

    void HandlePlayerDied()
    {
        State = GameState.GameOver;
        Stats.durationSeconds = Elapsed;
        Time.timeScale = 0f;
        OnGameOver?.Invoke(Stats);
    }
}