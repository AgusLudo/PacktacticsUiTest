using TMPro;
using UnityEngine;
using UnityEngine.UI;

internal static class UnitMenuUI
{
    internal static readonly Color Ivory = new Color32(255, 239, 202, 255);
    internal static readonly Color Gold = new Color32(244, 187, 74, 255);

    internal static void Place(RectTransform rect, Transform parent, float x, float y, float w, float h)
    {
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }

    internal static Image Picture(Transform parent, string name, Sprite sprite, float x, float y, float w, float h)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Place(image.rectTransform, parent, x, y, w, h);
        image.sprite = sprite;
        image.preserveAspect = sprite != null;
        image.raycastTarget = false;
        return image;
    }

    internal static TMP_Text Label(Transform parent, string name, float x, float y, float width, int size)
    {
        var text = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        Place(text.rectTransform, parent, x, y, width, size * 1.5f);
        PackTypography.ApplyFont(text);
        text.color = Ivory;
        text.fontSize = text.fontSizeMax = size;
        text.fontSizeMin = size * .65f;
        text.enableAutoSizing = true;
        text.enableWordWrapping = false;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }
}
