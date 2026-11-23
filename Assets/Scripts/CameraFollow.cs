using UnityEngine;

/// <summary>Camara que sigue al jugador (vista top-down centrada en Usagi).</summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;

    void LateUpdate()
    {
        if (target == null)
        {
            if (GameManager.Instance == null) return;
            target = GameManager.Instance.Player.transform;
        }
        Vector3 pos = target.position;
        pos.z = transform.position.z;
        transform.position = pos;
    }
}