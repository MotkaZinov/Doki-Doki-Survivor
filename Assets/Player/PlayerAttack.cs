using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(PlayerController))]
public class PlayerAttack : MonoBehaviour
{
    [Header("Stats del ataque")]
    public float damage = 5f;
    public float cooldown = 0.9f;
    public float reach = 0.9f;
    public float hitRadius = 0.7f;
    [Range(1, 8)] public int directions = 1;
    [Min(1)] public int attacksPerCycle = 1;
    [Tooltip("Segundos entre cada golpe de la rafaga")]
    public float burstDelay = 0.12f;

    [Header("Config")]
    [SerializeField] LayerMask enemyLayer;
    [SerializeField] GameObject slashVfxPrefab;
    [SerializeField] float vfxLifetime = 0.2f;

    PlayerController player;
    ContactFilter2D filter;
    readonly Collider2D[] buffer = new Collider2D[64];
    readonly HashSet<IDamageable> alreadyHit = new HashSet<IDamageable>();
    float timer;
    bool attacking;

    void Awake()
    {
        player = GetComponent<PlayerController>();
        filter = new ContactFilter2D();
        filter.SetLayerMask(enemyLayer);
        filter.useTriggers = true;
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (player.IsDead || attacking || (gm != null && gm.State != GameState.Playing)) return;

        timer -= Time.deltaTime;
        if (timer <= 0f) StartCoroutine(AttackCycle());
    }

    IEnumerator AttackCycle()
    {
        attacking = true;
        for (int i = 0; i < attacksPerCycle; i++)
        {
            Swing();
            if (i < attacksPerCycle - 1) yield return new WaitForSeconds(burstDelay);
        }
        timer = cooldown;
        attacking = false;
    }

    void Swing()
    {
        alreadyHit.Clear();
        float baseAngle = Mathf.Atan2(player.LastMoveDir.y, player.LastMoveDir.x) * Mathf.Rad2Deg;
        float step = 360f / Mathf.Clamp(directions, 1, 8);

        for (int i = 0; i < directions; i++)
        {
            float angle = baseAngle + step * i;
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            Vector2 center = (Vector2)transform.position + dir * reach;

            int count = Physics2D.OverlapCircle(center, hitRadius, filter, buffer);
            for (int c = 0; c < count; c++)
            {
                var dmg = buffer[c].GetComponentInParent<IDamageable>();
                if (dmg != null && alreadyHit.Add(dmg)) dmg.TakeDamage(damage);
            }

            if (slashVfxPrefab != null)
            {
                var vfx = Instantiate(slashVfxPrefab, center, Quaternion.Euler(0, 0, angle));
                Destroy(vfx, vfxLifetime);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        var pc = GetComponent<PlayerController>();
        Vector2 facing = (pc != null && Application.isPlaying) ? pc.LastMoveDir : Vector2.right;
        float baseAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
        float step = 360f / Mathf.Clamp(directions, 1, 8);
        for (int i = 0; i < directions; i++)
        {
            float rad = (baseAngle + step * i) * Mathf.Deg2Rad;
            Vector2 c = (Vector2)transform.position + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * reach;
            Gizmos.DrawWireSphere(c, hitRadius);
        }
    }
}