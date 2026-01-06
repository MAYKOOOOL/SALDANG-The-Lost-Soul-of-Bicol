using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AddMinus : MonoBehaviour
{
    public Slider slider;
    public TextMeshProUGUI kwarta;
    public kwarta pera;
    public int gold1;

    private void Start()
    {
        kwarta.text = pera.gold.ToString();
        
    }
    private void Update()
    {
       
       
    }
    public void Add10()
    {
        if ( slider.value < slider.maxValue && pera.gold > 0)
        {
            slider.value = Mathf.Min(slider.maxValue, slider.value + 10f);
            pera.gold -= 2;
            kwarta.text = pera.gold.ToString();
        }
    }

    public void Subtract10()
    {
        if  (slider.value > slider.minValue && pera.gold > 0)
        {
            slider.value = Mathf.Max(slider.minValue, slider.value - 10f);
            pera.gold -= 2;
            kwarta.text = pera.gold.ToString();
        }
    }
}
