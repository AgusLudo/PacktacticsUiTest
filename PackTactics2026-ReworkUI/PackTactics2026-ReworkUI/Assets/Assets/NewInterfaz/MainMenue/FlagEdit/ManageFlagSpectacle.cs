using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ManageFlagSpectacle : MonoBehaviour
{

    public Image colorChose;
    public Image sprite;
    public FlagSistem flag;
    public Sprite DefaultSprite;

    public void UpdateColor(Colorin newColor)
    {
        colorChose.color = newColor.myColor;
        flag.UpdateFlag(newColor.bandera, sprite.sprite);
    }

    public void UpdateIcon(Sprite newSprite)
    {
        if (newSprite) { sprite.sprite = newSprite; } else { sprite.sprite = DefaultSprite; }
        flag.UpdateFlag(flag.flag.sprite, newSprite);
    }
}
