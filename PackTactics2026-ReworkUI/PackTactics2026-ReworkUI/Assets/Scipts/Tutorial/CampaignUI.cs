using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnitMenuUI;

internal static class CampaignUI
{
    static string Local(string es, string en) =>
        (int)RecursosPersistentes.instancia.myLenguage == 0 ? es : en;

    static void Box(Component item, float x, float y, float width, float height)
    {
        var rect = (RectTransform)item.transform;
        Place(rect, rect.parent, x, y, width, height);
        rect.localRotation = Quaternion.identity;
    }

    static void Frame(Image image)
    {
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.color = Color.white;
        if (!image.GetComponent<MenuSectionFrame>())
            image.gameObject.AddComponent<MenuSectionFrame>();
    }

    static void Format(TMP_Text text, float x, float y, float w, float h, int size,
        bool left = false)
    {
        Box(text, x, y, w, h);
        PackTypography.ApplyFont(text);
        text.color = Ivory;
        text.margin = Vector4.zero;
        text.enableAutoSizing = true;
        text.fontSize = text.fontSizeMax = size;
        text.fontSizeMin = 16;
        text.enableWordWrapping = true;
        text.alignment = left ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
        text.raycastTarget = false;
    }

    static void Action(Button button, float x, float y, string caption = null, bool tab = false)
    {
        float width = tab ? 138 : 222;
        Box(button, x, y, width, tab ? 44 : 56);
        if (tab)
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, 1);
            rect.anchoredPosition = new Vector2(x, y);
        }
        Frame(button.image);
        var text = button.GetComponentInChildren<TMP_Text>(true);
        if (!text) text = Label(button.transform, "Caption", 0, 0, width, 24);
        Format(text, 0, 0, width - 16, tab ? 38 : 48, tab ? 23 : 28);
        if (caption != null) text.text = caption;
        var colors = button.colors;
        colors.highlightedColor = new Color(1, 1.65f, 1.5f);
        colors.colorMultiplier = 1;
        button.colors = colors;
    }

    internal static TMP_Text Counter(Transform parent)
    {
        var plate = Picture(parent, "Campaign turn", null, 0, -55, 158, 38);
        Frame(plate);
        return Label(plate.transform, "Turn", 0, 0, 140, 22);
    }

    internal static void Apply(TutorialScriptManage manager)
    {
        var guide = manager.tutorialDisplay;
        if (guide && guide.checkIneed())
        {
            foreach (var image in guide.close.GetComponentsInChildren<Image>(true))
                if (image != guide.close.image) image.enabled = false;
            Action(guide.close, -216, -127, Local("Guía", "Guide"), true);
            Box(guide, 0, 0, 1140, 560);
            var background = guide.transform.GetChild(0).GetComponent<Image>();
            Box(background, 0, 0, 1140, 560);
            Frame(background);
            Format(guide.title.targetText, 0, 209, 1020, 64, 44);
            Box(guide.image, 224, 0, 580, 336);
            guide.image.preserveAspect = true;
            var body = guide.texto.targetText;
            body.transform.parent.GetComponent<Image>().enabled = false;
            guide.pageIndicator = Label(guide.transform, "Page", 0, -214, 160, 24);
            Action(guide.before, -398, -214, Local("Anterior", "Previous"));
            Action(guide.next, 398, -214, Local("Siguiente", "Next"));
        }

        var quest = manager.ChalengeInformer;
        if (quest && quest.myButon && quest.display)
        {
            string title = Local("Objetivos", "Objectives");
            Action(quest.myButon, 216, -127, title, true);
            if (quest.alarmSignal)
            {
                Box(quest.alarmSignal, 62, 17, 12, 12);
                quest.alarmSignal.transform.localRotation = Quaternion.Euler(0, 0, 45);
                quest.alarmSignal.color = Gold;
                quest.alarmSignal.raycastTarget = false;
            }
            var panel = quest.display.targetText.transform.parent.GetComponent<Image>();
            Box(panel, 0, 0, 704, 416);
            Frame(panel);
            Label(panel.transform, "Title", 0, 146, 600, 38).text = title;
            Format(quest.display.targetText, 0, -32, 604, 264, 27, true);
            quest.display.targetText.lineSpacing = 16;
        }

        var dialog = manager.tutorialMesageBox;
        if (!dialog) return;
        Box(dialog, 0, -90, 1120, 352);
        Frame(dialog.GetComponent<Image>());
        Format(dialog.speakerName, 0, 102, 676, 48, 36, true);
        dialog.speakerName.color = Gold;
        Format(dialog.sentence.targetText, 0, 0, 676, 146, 27, true);
        Portrait(dialog.speakerImageCountainer, dialog.speakerImage, -438);
        Portrait(dialog.listenerImageCountainer, dialog.listenerImage, 438);
        Action(dialog.GetComponentInChildren<Button>(true), 386, -119, Local("Siguiente", "Next"));
    }

    internal static void GuidePage(ShowImageScreen guide)
    {
        bool illustrated = guide.image.gameObject.activeSelf;
        var body = guide.texto.targetText;
        float width = illustrated ? 392 : 910;
        Box(body.transform.parent, illustrated ? -310 : 0, 0, width, 340);
        Format(body, 0, 0, width, 340, 28, illustrated);
        guide.pageIndicator.text = $"{guide.Page + 1} / {guide.savedTutorial.Length}";
        guide.next.GetComponentInChildren<TMP_Text>(true).text = guide.Page + 1 == guide.savedTutorial.Length
            ? Local("Cerrar", "Close") : Local("Siguiente", "Next");
    }

    static void Portrait(Image panel, Image portrait, float x)
    {
        Box(panel, x, 24, 148, 148);
        Frame(panel);
        Box(portrait, 0, 0, 112, 112);
        portrait.preserveAspect = true;
        portrait.color = Ivory;
    }

    internal static void Results(ScreenCover cover, bool won, bool hasNext, GameObject progress)
    {
        var shade = cover.GetComponent<Image>();
        shade.color = new Color(0, 0, 0, .72f);
        shade.raycastTarget = true;
        var panel = won ? cover.victory : cover.lose;
        // The old title belongs to the full-screen artwork. Use a plain HUD label.
        var heading = panel.transform.Find("ResultHeading");
        if (!heading)
        {
            foreach (var old in panel.GetComponentsInChildren<TMP_Text>(true))
                old.gameObject.SetActive(false);
            heading = Label(panel.transform, "ResultHeading", 0, 0, 740, 68).transform;
        }
        var title = heading.GetComponent<TMP_Text>();
        title.text = won ? Local("Victoria", "Victory") : Local("Derrota", "Defeat");
        var pass = cover.manager.turnCount
            ? cover.manager.turnCount.GetComponentInParent<Button>() : null;
        int rows = 0;
        foreach (var star in cover.Stars)
            if (won && star.descripcion && !string.IsNullOrWhiteSpace(star.descripcion.targetText.text))
                rows++;

        float half = (won ? 199 : 136) + rows * 30;
        Box(panel.transform, 0, 0, 860, half * 2);
        Frame(panel.GetComponent<Image>());
        Format(title, 0, half - 84, 740, 94, 68);
        title.color = won ? Gold : new Color32(235, 141, 109, 255);
        title.fontStyle = FontStyles.Bold;
        if (won)
        {
            float y = half - 194;
            foreach (var star in cover.Stars)
            {
                if (!star.descripcion)
                {
                    if (star.imagen) Box(star.imagen, 0, y, 82, 82);
                    continue;
                }
                var description = star.descripcion.targetText;
                if (string.IsNullOrWhiteSpace(description.text)) continue;
                y -= 60;
                if (star.imagen) Box(star.imagen, -326, y, 42, 42);
                Format(description, 24, y, 624, 56, 25, true);
            }
        }

        foreach (var button in cover.GetComponentsInChildren<Button>(true))
        {
            bool main = button == cover.nextButton || button == cover.resetButton;
            string caption = !main ? Local("Cerrar", "Close") :
                won ? Local("Siguiente", "Next") : Local("Reintentar", "Retry");
            Action(button, main ? 142 : hasNext ? -142 : 0, 76 - half, caption);
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.fontStyle = FontStyles.Bold;
            if (main && pass && pass.image && pass.image.sprite)
            {
                button.image.GetComponent<MenuSectionFrame>().enabled = false;
                button.image.sprite = pass.image.sprite;
                button.image.preserveAspect = true;
                Box(button, 142, 76 - half, 236, 62);
            }
        }
        if (progress)
        {
            Box(progress.transform, 0, 22 - half, 620, 16);
            var track = progress.GetComponent<Image>();
            track.sprite = null;
            track.color = new Color32(38, 78, 65, 255);
        }
    }
}
