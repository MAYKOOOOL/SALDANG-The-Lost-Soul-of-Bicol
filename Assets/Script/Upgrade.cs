using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Upgrade : MonoBehaviour
{
    [Header("UI Images to Upgrade")]
    public List<Image> upgradeImages = new List<Image>();
    public int count;

    [Header("Sprite to use for all upgrades")]
    public Sprite upgradeSprite;

    private Image myImage;

    private void Update()
    {
        if (count >= 0 && count < upgradeImages.Count)
        {
            myImage = upgradeImages[count];
        }
    }

    public void ADD()
    {
        if (myImage != null)
        {
            ChangeColor(myImage, upgradeSprite);
            count++;
        }
        else
        {
            Debug.LogWarning("Upgrade.ADD: myImage was null for count = " + count);
        }
    }

    public void ChangeColor(Image img, Sprite newSprite)
    {
        if (img != null && newSprite != null)
        {
            img.sprite = newSprite;
        }
    }
}
