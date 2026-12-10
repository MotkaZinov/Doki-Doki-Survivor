using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>Un jefe y el minuto de la run en que aparece.</summary>
[Serializable]
public class BossSpawn
{
    public EnemyData boss;
    [Tooltip("Minuto de la run en que aparece (2.5 = 2 min 30 s)")]
    public float spawnMinute = 2f;
    [HideInInspector] public bool spawned;
}

/// <summary>
/// Spawner estilo Vampire Survivors: aparecen en un anillo fuera de camara,
/// con tasa y stats segun Difficulty. Usa object pooling.
/// Los JEFES salen segun el nivel que se esta jugando (asset RunPlan).
/// Si no existe el RunPlan, usa la lista manual 'Bosses' de abajo.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Difficulty difficulty;
    [SerializeField] List<EnemyData> enemyTypes = new List<EnemyData>();
    [SerializeField] Camera cam;
    [SerializeField] float spawnPadding = 2f;

    [Header("Jefes (modo manual: solo se usa si NO hay RunPlan)")]
    [SerializeField] List<BossSpawn> bosses = new List<BossSpawn>();

    /// <summary>Se lanza cuando aparece un jefe (por si quieres mostrar un aviso).</summary>
    public event Action<EnemyData> OnBossSpawned;

    readonly Dictionary<EnemyData, ObjectPool<EnemyController>> pools = new Dictionary<EnemyData, ObjectPool<EnemyController>>();
    readonly List<BossSpawn> activeBosses = new List<BossSpawn>();
    readonly HashSet<EnemyController> activeEnemies = new HashSet<EnemyController>();
    int activeCount;
    float accumulator;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Start()
    {
        string problem = null;
        if (difficulty == null) problem = "Falta asignar 'Difficulty' en el EnemySpawner.";
        else if (cam == null) problem = "No hay camara: asigna 'Cam' o ponle el tag MainCamera a la Main Camera.";
        else if (GameManager.Instance == null) problem = "No hay un GameManager en la escena.";
        else if (GameManager.Instance.Player == null) problem = "El GameManager no tiene asignado el Player.";
        else if (enemyTypes.Count == 0) problem = "La lista 'Enemy Types' esta vacia.";

        if (problem != null)
        {
            Debug.LogError("EnemySpawner desactivado. " + problem, this);
            enabled = false;
            return;
        }

        BuildBossList();
        GameManager.Instance.OnRunStarted += OnNewRun;
    }

    // Al empezar la siguiente run (sin recargar la escena): limpiar enemigos y reprogramar los jefes
    void OnNewRun(int run)
    {
        ClearAllEnemies();
        BuildBossList();
        accumulator = 0f;
    }

    void ClearAllEnemies()
    {
        var list = new List<EnemyController>(activeEnemies);
        foreach (var e in list) if (e != null) e.Despawn();
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnRunStarted -= OnNewRun;
    }

    // Copia los jefes del nivel actual a una lista de trabajo (para no modificar el asset RunPlan)
    void BuildBossList()
    {
        activeBosses.Clear();
        var gm = GameManager.Instance;
        var plan = RunPlan.Instance;

        IEnumerable<BossSpawn> source = bosses;
        if (plan != null)
        {
            var def = plan.Get(gm.RunNumber);
            source = def != null ? def.bosses : new List<BossSpawn>();
        }

        foreach (var b in source)
            if (b != null && b.boss != null)
                activeBosses.Add(new BossSpawn { boss = b.boss, spawnMinute = b.spawnMinute });

        Debug.Log($"[Spawner] Nivel {gm.RunNumber}: {activeBosses.Count} jefe(s) programado(s).");
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        CheckBosses(gm.ElapsedMinutes);

        accumulator += difficulty.SpawnRate * Time.deltaTime;
        while (accumulator >= 1f)
        {
            accumulator -= 1f;
            if (activeCount < difficulty.MaxActive) SpawnOne();
        }
    }

    void CheckBosses(float minute)
    {
        foreach (var b in activeBosses)
        {
            if (b.spawned || minute < b.spawnMinute) continue;
            b.spawned = true;
            SpawnEnemy(b.boss);
            OnBossSpawned?.Invoke(b.boss);
        }
    }

    void SpawnOne()
    {
        EnemyData data = PickEnemy();
        if (data != null) SpawnEnemy(data);
    }

    void SpawnEnemy(EnemyData data)
    {
        if (data == null || data.prefab == null)
        {
            Debug.LogWarning("EnemySpawner: un EnemyData no tiene prefab asignado.", this);
            return;
        }

        // Calculamos la posicion ANTES de sacar al enemigo del pool,
        // asi nunca queda un enemigo activo sin inicializar.
        Vector2 pos = GetSpawnPosition();
        EnemyController e = GetPool(data).Get();
        e.transform.position = pos;
        e.Initialize(data, GameManager.Instance.Player.transform, difficulty.HealthMult, difficulty.DamageMult);
    }

    EnemyData PickEnemy()
    {
        // Tiempo de TODA la partida: los tipos de enemigo ya desbloqueados no desaparecen al cambiar de run
        float minute = GameManager.Instance.TotalMinutes;
        float total = 0f;
        foreach (var d in enemyTypes)
            if (IsAvailable(d, minute)) total += d.spawnWeight;
        if (total <= 0f) return null;

        float roll = UnityEngine.Random.value * total;
        foreach (var d in enemyTypes)
        {
            if (!IsAvailable(d, minute)) continue;
            roll -= d.spawnWeight;
            if (roll <= 0f) return d;
        }
        return null;
    }

    static bool IsAvailable(EnemyData d, float minute)
    {
        if (d == null || d.spawnWeight <= 0f) return false;
        if (minute < d.unlockMinute) return false;
        if (d.lastMinute >= 0f && minute > d.lastMinute) return false;
        return true;
    }

    Vector2 GetSpawnPosition()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        float radius = Mathf.Sqrt(halfW * halfW + halfH * halfH) + spawnPadding;
        Vector2 center = GameManager.Instance.Player.transform.position;
        return center + UnityEngine.Random.insideUnitCircle.normalized * radius;
    }

    ObjectPool<EnemyController> GetPool(EnemyData data)
    {
        if (pools.TryGetValue(data, out var pool)) return pool;

        ObjectPool<EnemyController> newPool = null;
        newPool = new ObjectPool<EnemyController>(
            createFunc: () =>
            {
                var e = Instantiate(data.prefab, transform);
                e.OnReleased = x => newPool.Release(x);
                return e;
            },
            actionOnGet: e => { e.gameObject.SetActive(true); activeCount++; activeEnemies.Add(e); },
            actionOnRelease: e => { e.gameObject.SetActive(false); activeCount--; activeEnemies.Remove(e); },
            actionOnDestroy: e => Destroy(e.gameObject),
            collectionCheck: false, defaultCapacity: 50, maxSize: 500);

        pools[data] = newPool;
        return newPool;
    }
}