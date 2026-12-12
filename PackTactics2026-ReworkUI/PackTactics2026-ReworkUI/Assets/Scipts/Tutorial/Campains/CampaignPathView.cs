using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(DisplayerManagement))]
public sealed class CampaignPathView : MonoBehaviour
{
    const int PageSize = 5;
    static readonly Color Gold = new Color32(246, 188, 75, 255);
    static readonly Color Ivory = new Color32(255, 239, 202, 255);
    static readonly Color Inactive = new Color(.4f, .48f, .5f, .55f);

    TutorialJoinButton[] levels;
    TutorialJoinButton art;
    RectTransform path;
    TMP_Text pageLabel, testLabel;
    Button previous, next;
    int page;
    int PageCount => (levels.Length + PageSize - 1) / PageSize;
    bool Spanish => (int)RecursosPersistentes.instancia.myLenguage == 0;

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.localRotation = Quaternion.identity;
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
        rect.anchoredPosition3D = new Vector3(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    static Image Icon(Transform parent, string name, Sprite sprite, float x, float y,
        float width, float height, Color color)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        Place(image.rectTransform, x, y, width, height);
        image.sprite = sprite;
        image.preserveAspect = sprite != null;
        image.raycastTarget = false;
        image.color = color;
        return image;
    }

    static void Style(TMP_Text text, int size, Color color)
    {
        PackTypography.ApplyFont(text);
        text.enableAutoSizing = true;
        text.fontSize = text.fontSizeMax = size;
        text.fontSizeMin = size * .65f;
        text.margin = Vector4.zero;
        text.enableWordWrapping = false;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.raycastTarget = false;
    }

    static TMP_Text Label(Transform parent, float x, float y, float width, int size)
    {
        var text = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI))
            .GetComponent<TextMeshProUGUI>();
        text.transform.SetParent(parent, false);
        Place(text.rectTransform, x, y, width, size * 1.5f);
        Style(text, size, Ivory);
        return text;
    }

    void Start()
    {
        var campaigns = GetComponent<DisplayerManagement>();
        var route = campaigns.campanas[0];
        levels = route.GetComponentsInChildren<TutorialJoinButton>(true);
        if (levels.Length == 0) return;
        art = levels[0];

        // Keep the scene's ordered mission references, including the extra test maps.
        route.GetComponent<ScrollRect>().enabled = false;
        route.GetComponent<Image>().enabled = false;
        foreach (Transform child in route.transform) child.gameObject.SetActive(false);
        Place((RectTransform)route.transform, 0, 0, 1100, 720);
        path = new GameObject("Level path", typeof(RectTransform)).GetComponent<RectTransform>();
        path.SetParent(route.transform, false);
        Place(path, 0, 0, 1100, 720);

        var heading = transform.Find("Campañas").GetComponent<TMP_Text>();
        Place(heading.rectTransform, -160, 285, 680, 88);
        Style(heading, 62, Ivory);
        heading.fontStyle = FontStyles.Bold;
        heading.alignment = TextAlignmentOptions.MidlineLeft;

        var tab = transform.Find("Button").GetComponent<Button>();
        Place((RectTransform)tab.transform, -355, 215, 290, 55);
        tab.image.sprite = null;
        tab.image.color = Color.clear;
        var chapter = tab.GetComponentInChildren<TMP_Text>(true);
        Place(chapter.rectTransform, 0, 0, 290, 52);
        Style(chapter, 36, Gold);
        chapter.alignment = TextAlignmentOptions.MidlineLeft;
        Icon(tab.transform, "Active", null, 0, -31, 290, 3, Gold);

        var test = transform.Find("SeeAnimals").GetComponent<Button>();
        Place((RectTransform)test.transform, 370, -283, 265, 65);
        foreach (Transform child in test.transform) child.gameObject.SetActive(false);
        test.image.sprite = art.secondary;
        test.image.type = Image.Type.Simple;
        test.image.color = Color.white;
        test.image.preserveAspect = true;
        testLabel = Label(test.transform, 0, 0, 230, 30);

        previous = PageButton(-470, -1);
        next = PageButton(-295, 1);
        pageLabel = Label(transform, -382, -283, 104, 27);
        campaigns.Chose(0);
        Refresh();
    }

    Button PageButton(float x, int direction)
    {
        var area = Icon(transform, "Page", null, x, -283, 60, 60, Color.clear);
        area.raycastTarget = true;
        var button = area.gameObject.AddComponent<Button>();
        button.targetGraphic = area;
        for (int i = -1; i <= 1; i += 2)
        {
            var arm = Icon(area.transform, "Arrow", null, 0, i * 7, 23, 4, Gold);
            arm.transform.localRotation = Quaternion.Euler(0, 0, -direction * i * 45);
        }
        button.onClick.AddListener(() => { page += direction; Refresh(); });
        return button;
    }

    void OnEnable()
    {
        if (path) Refresh();
    }

    void Refresh()
    {
        foreach (Transform child in path)
        {
            if (!child.gameObject.activeSelf) continue;
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
        page = Mathf.Clamp(page, 0, PageCount - 1);
        pageLabel.text = $"{page + 1} / {PageCount}";
        previous.gameObject.SetActive(page > 0);
        next.gameObject.SetActive(page + 1 < PageCount);
        testLabel.text = Spanish ? "Ver unidades" : "View units";

        var progress = RecursosPersistentes.instancia.playerGeneralResourses;
        int total = progress.ReturnAllStars();
        int start = page * PageSize;
        int count = Mathf.Min(PageSize, levels.Length - start);
        var currentLevel = System.Array.Find(levels, item => item.wolfPortrait &&
            total >= item.neededStars && progress.ReturnStars(item.chapterName.x, item.chapterName.y) == 0);
        Vector2 last = Vector2.zero;
        for (int i = 0; i < count; i++)
        {
            var level = levels[start + i];
            var position = new Vector2((i - (count - 1) * .5f) * 213, i % 2 == 0 ? 64 : -28);
            bool locked = total < level.neededStars;
            bool numbered = level.wolfPortrait != null;
            int earned = progress.ReturnStars(level.chapterName.x, level.chapterName.y);
            bool current = level == currentLevel;
            if (i > 0 && numbered) Trail(last, position);
            DrawLevel(level, position, locked, current, earned);
            last = position;
        }
    }

    void Trail(Vector2 from, Vector2 to)
    {
        float angle = Vector2.SignedAngle(Vector2.up, to - from);
        for (int i = -1; i <= 1; i++)
        {
            var point = Vector2.Lerp(from, to, .5f + i * .085f);
            var paw = Icon(path, "Paw", art.paw, point.x, point.y + (i == 0 ? 4 : -4), 17, 17, Gold);
            paw.transform.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }

    void DrawLevel(TutorialJoinButton level, Vector2 point, bool locked, bool current, int earned)
    {
        var slot = Icon(path, level.name, null, point.x, point.y - 42, 178, 238, Color.clear);
        slot.raycastTarget = true;
        var button = slot.gameObject.AddComponent<Button>();
        button.targetGraphic = slot;
        button.interactable = !locked;
        button.onClick.AddListener(level.Send);
        var portrait = Icon(slot.transform, "Wolf", art.wolfPortrait, 0, 42, 158, 137,
            locked ? new Color(.44f, .44f, .44f) : Color.white);
        if (current)
        {
            portrait.color = new Color(.82f, 1f, .88f);
            var outline = portrait.gameObject.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = Gold;
            outline.effectDistance = new Vector2(4, 4);
        }
        if (locked) DrawLock(portrait.transform);
        var label = Label(slot.transform, 0, -62, 185, 30);
        if (!level.wolfPortrait)
        {
            label.text = level.GetComponentInChildren<TMP_Text>(true).text;
            return;
        }
        label.text = (Spanish ? "Nivel " : "Level ") + (level.chapterName.y + 1);
        int max = Mathf.Max(1, level.Campain.chalenge.MaxStars);
        float spacing = Mathf.Min(36f, 164f / max);
        for (int i = 0; i < max; i++)
        {
            Icon(slot.transform, "Star", art.star, (i - (max - 1) * .5f) * spacing,
                -102, spacing - 5, spacing - 5, i < earned ? Color.white : Inactive);
        }
    }

    static void DrawLock(Transform parent)
    {
        Icon(parent, "Shackle", null, 0, 18, 24, 5, Gold);
        Icon(parent, "Left", null, -10, 10, 5, 16, Gold);
        Icon(parent, "Right", null, 10, 10, 5, 16, Gold);
        Icon(parent, "Lock", null, 0, -8, 36, 26, Gold);
        Icon(parent, "Keyhole", null, 0, -8, 5, 12, Color.black);
    }
}
