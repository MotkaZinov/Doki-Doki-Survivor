using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
    public class ParallaxLayer
    {
        public RawImage image;
        [Tooltip("Velocidad horizontal. Capas lejanas: valores bajos (0.02). Capas cercanas: valores altos (0.15).")]
        public float speedX = 0.05f;
        public float speedY = 0f;
    }

public class ParallaxMovement : MonoBehaviour
{
    [SerializeField] private ParallaxLayer[] layers;

    void Update()
    {
        foreach (var layer in layers)
        {
            if (layer.image == null) continue;

            Rect uv = layer.image.uvRect;
            uv.x += layer.speedX * Time.unscaledDeltaTime;
            uv.y += layer.speedY * Time.unscaledDeltaTime;
                
            // Evita que el valor crezca indefinidamente tras muchos minutos en el menú
            uv.x %= 1f;
            uv.y %= 1f;

            layer.image.uvRect = uv;
        }
    }
}
