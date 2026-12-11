using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PauseOptionsView : MonoBehaviour
{
    [SerializeField] RectTransform options;
    [SerializeField] RectTransform panel;
    [SerializeField] RectTransform title;
    [SerializeField] RectTransform resume;
    [SerializeField] RectTransform menu;
    [SerializeField] RectTransform backdrop;
    [SerializeField] Sprite panelSprite;
    [SerializeField] Sprite primary;
    [SerializeField] Sprite secondary;

    static readonly Color Ivory = new Color32(255, 239, 202, 255);
    static readonly Color Forest = new Color32(5, 39, 35, 255);

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = new Vector2(x, y);
    }

    static void Stretch(RectTransform rect)
    {
        rect.localScale = Vector3.one;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    static void Paint(Image image, Sprite sprite, Color color)
    {
        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = false;
        image.color = color;
    }

    static void Style(TMP_Text text, int size, TextAlignmentOptions alignment)
    {
        PackTypography.ApplyFont(text);
        text.enableAutoSizing = false;
        text.fontSize = size;
        text.fontStyle = FontStyles.Normal;
        text.margin = Vector4.zero;
        text.color = Ivory;
        text.alignment = alignment;
        text.raycastTarget = false;
    }

    static TextMeshProUGUI Label(RectTransform options, string name, float x, float y, float width, TextAlignmentOptions alignment)
    {
        var label = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        label.transform.SetParent(options, false);
        Place(label.rectTransform, x, y, width, 50);
        Style(label, 33, alignment);
        return label;
    }

    static void AudioRow(RectTransform options, string sliderName, string labelName, float y)
    {
        var label = options.Find(labelName).GetComponent<TextMeshProUGUI>();
        Place(label.rectTransform, -65, y, 450, 52);
        Style(label, 34, TextAlignmentOptions.MidlineLeft);
        var slider = options.Find(sliderName).GetComponent<Slider>();
        Place((RectTransform)slider.transform, 0, y - 43, 580, 42);
        if (!slider.GetComponent<Image>())
            slider.gameObject.AddComponent<Image>().color = Color.clear;
        var track = slider.transform.Find("Background").GetComponent<Image>();
        Place(track.rectTransform, 0, 0, 580, 6);
        Paint(track, null, new Color32(48, 83, 70, 255));

        var fill = slider.fillRect;
        Place((RectTransform)fill.parent, 0, 0, 580, 6);
        fill.sizeDelta = fill.anchoredPosition = Vector2.zero;
        Paint(fill.GetComponent<Image>(), null, new Color32(25, 217, 160, 255));
        var handle = slider.handleRect;
        Place((RectTransform)handle.parent, 0, 0, 580, 20);
        handle.sizeDelta = new Vector2(20, 0);
        handle.anchoredPosition = Vector2.zero;
        Paint(handle.GetComponent<Image>(), Resources.GetBuiltinResource<Sprite>("UI/Skin/Knob.psd"), Ivory);

        var value = Label(options, sliderName + " percentage", 230, y, 120, TextAlignmentOptions.MidlineRight);
        void Refresh(float volume) => value.text = Mathf.RoundToInt(volume * 100) + "%";
        slider.onValueChanged.AddListener(Refresh);
        Refresh(slider.value);
    }

    static void ButtonStyle(RectTransform button, float x, Sprite sprite)
    {
        Place(button, x, -306, 280, 72);
        Paint(button.GetComponent<Image>(), sprite, Color.white);
        var text = button.GetComponentInChildren<TextMeshProUGUI>(true);
        Stretch(text.rectTransform);
        Style(text, 35, TextAlignmentOptions.Center);
    }

    void Awake()
    {
        Stretch(backdrop);
        backdrop.GetComponent<Image>().color = new Color(0, 0, 0, .70f);
        Place(panel, 0, 0, 720, 800);
        Paint(panel.GetComponent<Image>(), panelSprite, Color.white);
        panel.Find("Image (1)").gameObject.SetActive(false);
        Place(title, 0, 315, 580, 95);
        Style(title.GetComponent<TextMeshProUGUI>(), 68, TextAlignmentOptions.Center);
        ButtonStyle(resume, -150, primary);
        ButtonStyle(menu, 150, secondary);
        Place(options, 0, 0, 580, 500);
        options.GetComponent<Image>().enabled = false;
        options.Find("Image (1)").gameObject.SetActive(false);
        StyleControls(options, title);
    }

    public static void StyleMainMenu(RectTransform options)
    {
        // The menu scene adds its localized heading to the shared audio prefab.
        var heading = System.Array.Find(options.GetComponentsInChildren<GenelarTextTranslader>(true),
            label => label.targetText && label.defaultText == "Opciones");
        if (!heading) return;

        Place(options, 170, 40, 760, 660);
        var border = options.GetComponent<Image>();
        border.enabled = true;
        Paint(border, null, new Color32(218, 165, 71, 255));
        var background = options.Find("Image (1)").GetComponent<Image>();
        background.gameObject.SetActive(true);
        background.enabled = true;
        Place(background.rectTransform, 0, 0, 756, 656);
        background.transform.SetAsFirstSibling();
        Paint(background, null, Forest);

        var headingText = heading.targetText;
        Place(headingText.rectTransform, 0, 255, 640, 84);
        Style(headingText, 62, TextAlignmentOptions.Center);
        headingText.fontStyle = FontStyles.Bold;
        StyleControls(options, headingText.rectTransform, -65);
    }

    static void StyleControls(RectTransform options, RectTransform title, float offset = 0)
    {
        AudioRow(options, "Slider (Master)", "Text (TMP)", 210 + offset);
        AudioRow(options, "Slider (SFX)", "Text (TMP) (1)", 93 + offset);
        AudioRow(options, "Slider (Music)", "Text (TMP) (2)", -24 + offset);

        var dropdown = options.GetComponentInChildren<TMP_Dropdown>(true);
        Place((RectTransform)dropdown.transform, 164, -163 + offset, 252, 60);
        Paint(dropdown.GetComponent<Image>(), null, Color.clear);
        Style(dropdown.captionText, 34, TextAlignmentOptions.MidlineRight);
        Place(dropdown.captionText.rectTransform, -20, 0, 212, 54);
        var arrow = dropdown.transform.Find("Arrow").GetComponent<Image>();
        Place(arrow.rectTransform, 108, 0, 20, 20);
        arrow.color = new Color32(255, 190, 82, 255);
        Paint(dropdown.template.GetComponent<Image>(), null, Forest);
        Style(dropdown.itemText, 22, TextAlignmentOptions.MidlineLeft);
        dropdown.template.GetComponentInChildren<Toggle>(true).targetGraphic.color = Forest;
        var language = Label(options, "Language", -170, -163 + offset, 240, TextAlignmentOptions.MidlineLeft);
        var translator = language.gameObject.AddComponent<GenelarTextTranslader>();
        translator.targetText = language;
        var translations = (LenguageTexts[])title.GetComponent<GenelarTextTranslader>().options.Clone();
        for (int i = 0; i < translations.Length; i++)
            translations[i].description = (int)translations[i].lenguage == 0 ? "Idioma" : "Language";
        translator.LoadOptions(translations, "Idioma");
        dropdown.onValueChanged.AddListener(_ => translator.UpdateText());
    }
}
