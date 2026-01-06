using UnityEngine;
using UnityEngine.InputSystem; 
using TMPro;

public class Hover : MonoBehaviour
{
    public static Hover _instance;
    public GameObject panel;
    public TextMeshProUGUI taram;

    private void Awake()
    {
        if (_instance != null && _instance != this)
            Destroy(panel);
        else
            _instance = this;
    }

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            Vector3 mousePos = Mouse.current.position.ReadValue(); 
            Vector3 offset = new Vector3(15f, -15f, 0f);
            panel.transform.position = mousePos + offset;
        }
    }

    public void Show(string message)
    {
        panel.SetActive(true);
        taram.text = message;
    }

    public void Hide()
    {
        panel.SetActive(false);
        taram.text = string.Empty;
    }
}
