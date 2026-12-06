using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventMesage : MonoBehaviour
{
    public GenelarTextTranslader eventName;
    public GenelarTextTranslader eventDescription;
    public Image[] eventImage;
    [SerializeField] Sprite panel;
    [SerializeField] Sprite closeSprite;

    static readonly Color Ivory = new Color32(255, 239, 202, 255);
    static readonly Color Gold = new Color32(240, 188, 90, 255);
    TextMeshProUGUI heading;
    TextMeshProUGUI closeLabel;

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    static void Style(TextMeshProUGUI label, float size, FontStyles style)
    {
        PackTypography.ApplyFont(label);
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = style;
        label.margin = Vector4.zero;
        label.enableAutoSizing = true;
        label.fontSizeMin = 20;
        label.fontSizeMax = size;
        label.color = Ivory;
        label.raycastTarget = false;
    }

    Image Layer(string label, Sprite sprite, Color color)
    {
        var image = new GameObject(label, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(transform, false);
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    void Awake()
    {
        Place((RectTransform)transform, 0, 0, 720, 900);
        GetComponent<Image>().enabled = false;
        transform.localScale *= 0.9f;
        var shade = Layer("Shade", null, new Color(0, 0, 0, .62f));
        shade.raycastTarget = true;
        Place(shade.rectTransform, 0, 0, 8000, 8000);
        shade.transform.SetAsFirstSibling();
        var frame = Layer("Event panel", panel, Color.white);
        Place(frame.rectTransform, 0, 0, 720, 900);
        frame.transform.SetSiblingIndex(1);

        heading = new GameObject("Event heading", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        heading.transform.SetParent(transform, false);
        Place(heading.rectTransform, 0, 384, 285, 60);
        Style(heading, 37, FontStyles.Bold);
        heading.color = Gold;
        heading.characterSpacing = 18;
        Place(Layer("Left rule", null, Gold).rectTransform, -212, 384, 116, 3);
        Place(Layer("Right rule", null, Gold).rectTransform, 212, 384, 116, 3);

        Place(eventName.targetText.rectTransform, 0, 302, 650, 100);
        Style(eventName.targetText, 66, FontStyles.Bold);
        eventName.targetText.enableWordWrapping = false;
        Place(eventDescription.targetText.rectTransform, 0, -192, 614, 192);
        Style(eventDescription.targetText, 36, FontStyles.Normal);
        eventDescription.targetText.enableWordWrapping = true;

        eventImage[1].gameObject.SetActive(false);
        var icon = eventImage[0];
        Place(icon.rectTransform, 0, 78, 224, 224);
        icon.color = Ivory;
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        var close = GetComponentInChildren<Button>(true);
        Place((RectTransform)close.transform, 0, -352, 350, 80);
        close.image.sprite = closeSprite;
        close.image.type = Image.Type.Simple;
        closeLabel = close.GetComponentInChildren<TextMeshProUGUI>(true);
        Style(closeLabel, 40, FontStyles.Normal);
    }

    public void LoadMesage(GameEvents newEvent)
    {
        if (!newEvent)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        bool spanish = (int)RecursosPersistentes.instancia.myLenguage == 0;
        heading.text = spanish ? "EVENTO" : "EVENT";
        closeLabel.text = spanish ? "Cerrar" : "Close";
        eventImage[0].sprite = newEvent.eventIcon;
        eventImage[0].gameObject.SetActive(newEvent.eventIcon != null);
        eventName.LoadOptions(newEvent.eventNames, newEvent.eventName);
        eventDescription.LoadOptions(newEvent.eventDescritopns, newEvent.eventDescription);
    }
}
