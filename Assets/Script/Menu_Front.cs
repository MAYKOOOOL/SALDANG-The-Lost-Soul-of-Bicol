using UnityEngine;

public class Menu_Front : MonoBehaviour
{
    public RectTransform button;

    public void BringToFront()
    {
        button.SetAsLastSibling();
    }
}
