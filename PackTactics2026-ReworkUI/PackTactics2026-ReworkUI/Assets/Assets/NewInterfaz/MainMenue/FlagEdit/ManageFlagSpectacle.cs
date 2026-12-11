using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ManageFlagSpectacle : MonoBehaviour
{

    [SerializeField] private Sprite banner;
    [SerializeField] private Sprite cloth;
    private Image fabric;
    public Image colorChose;
    public Image sprite;
    public FlagSistem flag;
    public Sprite DefaultSprite;

    public void UpdateColor(Colorin newColor)
    {
        colorChose.color = newColor.myColor;
        flag.UpdateFlag(banner ? banner : newColor.bandera, flag.icon && flag.icon.gameObject.activeSelf ? flag.icon.sprite : null);
        flag.flag.preserveAspect = true;
        if (cloth && !fabric)
        {
            fabric = new GameObject("Tela", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            fabric.transform.SetParent(flag.flag.transform, false);
            fabric.transform.SetAsFirstSibling();
            fabric.rectTransform.anchorMin = Vector2.zero;
            fabric.rectTransform.anchorMax = Vector2.one;
            fabric.rectTransform.offsetMin = fabric.rectTransform.offsetMax = Vector2.zero;
            fabric.sprite = cloth;
            fabric.preserveAspect = true;
            fabric.raycastTarget = false;
        }
        if (fabric) fabric.color = newColor.myColor;
    }

    public void UpdateIcon(Sprite newSprite)
    {
        if (newSprite) { sprite.sprite = newSprite; } else { sprite.sprite = DefaultSprite; }
        flag.UpdateFlag(flag.flag.sprite, newSprite);
    }
}
