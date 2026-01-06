using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
public class AreaMenu : MonoBehaviour
{
    public List<Button> areaButtons;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UnlockAll()
    {
        foreach (Button btn in areaButtons)
        {
            btn.interactable = true;
        }
    }
}
