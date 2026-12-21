using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[Serializable]
public struct Displayer
{
    public Image displayBack;
    public TextMeshProUGUI displayText;
}

public class SkillBoton : MonoBehaviour
{
    [SerializeField] private Sprite actionFrame;
    [SerializeField] private Sprite energyGlyph;
    [SerializeField] private Sprite damageGlyph;
    [SerializeField] private Sprite healingGlyph;
    public Image thisImagen;
    public Button thisButton;
    public GenelarTextTranslader skillName;
    public Displayer showBasicCost;
    public Displayer showSpecialCost;
    public Displayer showEfectValue;
    public int slotID;
    public Color[] colors;
    public GameObject chosenFeedBack;

    private void Awake()
    {
        if (!thisButton) return;
        foreach (var graphic in GetComponentsInChildren<Graphic>(true))
            graphic.raycastTarget = graphic == thisButton.targetGraphic;
    }

    public void UpdateColor(bool canUse)
    {
        if (canUse)
        {
            if (colors.Length >= 2)
            { thisButton.image.color = colors[1]; }
        }else
        {
            if (colors.Length >= 1)
                { thisButton.image.color = colors[0]; }
        }
        
    }

    public void Displayer(FichaEnMapa usar)
    {
        (bool basicCostBool, bool specialCostBool, bool showtBool) = usar.myStats.misHabilidades[slotID].ReturnDisplayers();
        if (basicCostBool)
        {
            if (showBasicCost.displayBack != null && showBasicCost.displayText != null)
            {
                (showBasicCost.displayBack.sprite, showBasicCost.displayText.text) = usar.myStats.misHabilidades[slotID].ReturnBasiCost(usar);
                showBasicCost.displayBack.gameObject.SetActive(true);
                showBasicCost.displayText.gameObject.SetActive(true);
            }
            else
            {
                if (showBasicCost.displayBack != null) showBasicCost.displayBack.gameObject.SetActive(false);
                if (showBasicCost.displayText != null) showBasicCost.displayText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (showBasicCost.displayBack != null) showBasicCost.displayBack.gameObject.SetActive(false);
            if (showBasicCost.displayText != null) showBasicCost.displayText.gameObject.SetActive(false);
        }

        if (specialCostBool)
        {
            if (showSpecialCost.displayBack != null && showSpecialCost.displayText != null)
            {
                (showSpecialCost.displayBack.sprite, showSpecialCost.displayText.text) = usar.myStats.misHabilidades[slotID].ReturnSpecialCost(usar);
                showSpecialCost.displayBack.gameObject.SetActive(true);
                showSpecialCost.displayText.gameObject.SetActive(true);
            }
            else
            {
                if (showSpecialCost.displayBack != null) showSpecialCost.displayBack.gameObject.SetActive(false);
                if (showSpecialCost.displayText != null) showSpecialCost.displayText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (showSpecialCost.displayBack != null) showSpecialCost.displayBack.gameObject.SetActive(false);
            if (showSpecialCost.displayText != null) showSpecialCost.displayText.gameObject.SetActive(false);
        }

        if (showtBool)
        {
            if (showEfectValue.displayBack != null && showEfectValue.displayText != null)
            {
                (showEfectValue.displayBack.sprite, showEfectValue.displayText.text, showEfectValue.displayBack.color) = usar.myStats.misHabilidades[slotID].ReturnshowEfectValue(usar);
                showEfectValue.displayBack.gameObject.SetActive(true);
                showEfectValue.displayText.gameObject.SetActive(true);
            }
            else
            {
                if (showEfectValue.displayBack != null) showEfectValue.displayBack.gameObject.SetActive(false);
                if (showEfectValue.displayText != null) showEfectValue.displayText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (showEfectValue.displayBack != null) showEfectValue.displayBack.gameObject.SetActive(false);
            if (showEfectValue.displayText != null) showEfectValue.displayText.gameObject.SetActive(false);
        }

        if (skillName != null)
        {
            skillName.LoadOptions(usar.myStats.misHabilidades[slotID].DevolverNombre(usar), "");
        }

        if (thisButton != null)
        {
            thisButton.image.sprite = actionFrame ? actionFrame : usar.myStats.misHabilidades[slotID].ReturnButtonSprite();
            thisButton.image.type = Image.Type.Simple;
        }

        if (thisImagen != null)
        {
            thisImagen.sprite = usar.myStats.misHabilidades[slotID].DevolverImagen();
        }

        ArrangeCard();
    }

    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }

    private void ArrangeCard()
    {
        if (!thisButton || !thisImagen || !skillName || !skillName.targetText) return;
        Place((RectTransform)thisButton.transform, 0, 0, 136, 182);
        thisButton.transform.SetAsFirstSibling();
        Place(thisImagen.rectTransform, 0, 42, 66, 66);
        thisImagen.preserveAspect = true;
        thisImagen.raycastTarget = false;
        var title = skillName.targetText;
        Place(title.rectTransform, 0, -6, 124, 42);
        title.alignment = TextAlignmentOptions.Center;
        title.enableAutoSizing = true;
        title.fontSizeMin = 14;
        title.fontSizeMax = 24;
        title.fontStyle = FontStyles.Bold;
        title.raycastTarget = false;
        if (chosenFeedBack && chosenFeedBack.transform is RectTransform frame)
        {
            Place(frame, 0, 0, 136, 182);
            frame.SetAsLastSibling();
            var image = frame.GetComponent<Image>();
            if (image) image.raycastTarget = false;
        }
        int count = Visible(showEfectValue) + Visible(showSpecialCost) + Visible(showBasicCost);
        float width = 120f / Mathf.Max(1, count);
        float x = -(count - 1) * width / 2f;
        var effect = showEfectValue.displayBack;
        Sprite effectGlyph = null;
        if (effect && effect.color == Color.red) effectGlyph = damageGlyph;
        else if (effect && effect.color == Color.green) effectGlyph = healingGlyph;
        PlaceValue(showEfectValue, ref x, width, effectGlyph);
        PlaceValue(showSpecialCost, ref x, width);
        PlaceValue(showBasicCost, ref x, width, energyGlyph);
    }

    private static int Visible(Displayer value)
    {
        return value.displayBack && value.displayText && value.displayBack.gameObject.activeSelf ? 1 : 0;
    }

    private void PlaceValue(Displayer value, ref float x, float width, Sprite glyph = null)
    {
        if (Visible(value) == 0) return;
        var badge = value.displayBack.rectTransform;
        badge.SetParent(transform, false);
        Place(badge, x, -56, Mathf.Min(width - 4, 51), 32);
        value.displayBack.raycastTarget = false;
        var label = value.displayText;
        label.rectTransform.SetParent(badge, false);
        Place(label.rectTransform, 0, 0, badge.sizeDelta.x, 30);
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 11;
        label.fontSizeMax = 19;
        if (glyph)
        {
            value.displayBack.sprite = glyph;
            value.displayBack.color = Color.white;
            Place(badge, x - 12, -56, glyph == energyGlyph ? 18 : 22, 24);
            Place(label.rectTransform, 24, 0, 31, 29);
            label.color = new Color32(249, 232, 193, 255);
        }
        else label.color = Color.black;
        label.raycastTarget = false;
        x += width;
    }

    public void SelectSkill(bool chosed)
    {
        if (chosenFeedBack) chosenFeedBack.SetActive(chosed);
    }
}
