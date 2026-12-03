using TMPro;
using UnityEngine;

/// <summary>
/// OPCIONAL. Ponlo en cualquier objeto de la escena para personalizar los numeros de dano
/// (fuente pixel, tamano, color, duracion). Sin esto usan valores por defecto.
/// </summary>
public class DamagePopupConfig : MonoBehaviour
{
    [Tooltip("Fuente TextMeshPro (Font Asset). Vacio = fuente por defecto")]
    [SerializeField] TMP_FontAsset font;
    [SerializeField] float fontSize = 13f;
    [SerializeField] Color color = new Color(1f, 0.96f, 0.62f, 1f);
    [SerializeField] float riseDistance = 1f;
    [SerializeField] float duration = 0.8f;
    [SerializeField] int maxActive = 80;

    void Awake()
    {
        DamagePopup.Font = font;
        DamagePopup.FontSize = fontSize;
        DamagePopup.TextColor = color;
        DamagePopup.RiseDistance = riseDistance;
        DamagePopup.Duration = Mathf.Max(0.1f, duration);
        DamagePopup.MaxActive = maxActive;
    }
}