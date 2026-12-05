using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

///<summary>
/// Componente para efectos de sonido, hace sonido pues xd al pasar por el y al hacer clic xd
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] AudioClip clickSound;
    [Tooltip("OPCIONAL. Suena al pasar el raton sobre el boton")]
    [SerializeField] AudioClip hoverSound;
    [Range(0f, 1f)] [SerializeField] float volume = 0.8f;

    Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => GameSfx.Play(clickSound, volume));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && button.interactable)
            GameSfx.Play(hoverSound, volume * 0.6f);
    }
}
