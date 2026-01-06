using UnityEngine;
using UnityEngine.EventSystems;

public class HoverUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public string message;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Hover._instance.Show(message);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Hover._instance.Hide();
    }
}
