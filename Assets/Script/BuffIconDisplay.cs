using TMPro;
using UnityEngine;

public class BuffIconDisplay : MonoBehaviour
{
    public BuffData buffData;
    public TextMeshProUGUI countText;

    public void UpdateCount(int count)
    {
        if (countText)
            countText.text = "x" + count;
    }
}
