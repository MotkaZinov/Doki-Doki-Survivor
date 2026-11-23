using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Spawner estilo Vampire Survivors: aparecen en un anillo fuera de camara,
/// con tasa y stats segun Difficulty. Usa object pooling.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Difficulty difficulty;
    [SerializeField] List<EnemyData> enemyTypes = new List<EnemyData>();
    [SerializeField] Camera cam;
    [SerializeField] float spawnPadding = 2f;

    readonly Dictionary<EnemyData, ObjectPool<EnemyController>> pools = new Dictionary<EnemyData, ObjectPool<EnemyController>>();
    int activeCount;
    float accumulator;

    void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.State != GameState.Playing) return;

        accumulator += difficulty.SpawnRate * Time.deltaTime;
        while (accumulator >= 1f)
        {
            accumulator -= 1f;
            if (activeCount < difficulty.MaxActive) SpawnOne();
        }
    }

    void SpawnOne()
    {
        EnemyData data = PickEnemy();
        if (data == null || data.prefab == null) return;

        EnemyController e = GetPool(data).Get();
        e.transform.position = GetSpawnPosition();
        e.Initialize(data, GameManager.Instance.Player.transform, difficulty.HealthMult, difficulty.DamageMult);
    }

    EnemyData PickEnemy()
    {
        float minute = GameManager.Instance.ElapsedMinutes;
        float total = 0f;
        foreach (var d in enemyTypes)
            if (IsAvailable(d, minute)) total += d.spawnWeight;
        if (total <= 0f) return null;

        float roll = Random.value * total;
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
        return center + Random.insideUnitCircle.normalized * radius;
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
            actionOnGet: e => { e.gameObject.SetActive(true); activeCount++; },
            actionOnRelease: e => { e.gameObject.SetActive(false); activeCount--; },
            actionOnDestroy: e => Destroy(e.gameObject),
            collectionCheck: false, defaultCapacity: 50, maxSize: 500);

        pools[data] = newPool;
        return newPool;
    }
}