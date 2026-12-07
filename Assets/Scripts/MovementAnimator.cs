using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovementAnimator : MonoBehaviour
{
    static readonly int DirId = Animator.StringToHash("Dir");
    static readonly int MovingId = Animator.StringToHash("Moving");

    Animator animator;
    Rigidbody2D rb;
    int dir; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        enabled = animator != null && animator.runtimeAnimatorController != null;
    }

    void Update()
    {
        Vector2 v = rb.linearVelocity;
        bool moving = v.sqrMagnitude > 0.01f;
        if (moving) dir = Mathf.Abs(v.x) > Mathf.Abs(v.y) ? 2 : (v.y > 0f ? 1 : 0);
        animator.SetBool(MovingId, moving);
        animator.SetInteger(DirId, dir);
    }
}