using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnitMenuUI;

public sealed class BestiaryView : MonoBehaviour
{
    const float Step = 153;
    const float Window = 862;
    const float Row = 60;

    readonly List<TiposFichas> units = new List<TiposFichas>();
    readonly List<UnityEngine.UI.Outline> highlights = new List<UnityEngine.UI.Outline>();
    readonly List<TiposFichas> stages = new List<TiposFichas>();
    readonly List<Tecnica> skills = new List<Tecnica>();
    readonly List<Button> rows = new List<Button>();
    readonly TMP_Text[] values = new TMP_Text[4];
    ScrollRect carousel, list, details;
    Button previous, next, back, forward;
    TMP_Text heading, nameLabel, evolution, skillTitle, description;
    Image portrait;
    int selected, stage, skillIndex;
    bool ready;
    bool Spanish => (int)RecursosPersistentes.instancia.myLenguage == 0;

    public void Initialize(FillSlidersBeginingTeam picker)
    {
        foreach (var entry in GetComponentsInChildren<SeeUnitPreviev>(true))
            if (entry.unit && entry.previever && !units.Contains(entry.unit))
                units.Add(entry.unit);
        if (units.Count == 0) return;

        foreach (Transform child in transform) child.gameObject.SetActive(false);
        heading = Label(transform, "Bestiary", -160, 285, 680, 62);
        heading.fontStyle = FontStyles.Bold;
        heading.alignment = TextAlignmentOptions.MidlineLeft;
        BuildCarousel();
        Picture(transform, "Divider", null, 0, 98, 1000, 2).color = Gold;
        portrait = Picture(transform, "Portrait", null, -376, -9, 230, 194);
        portrait.preserveAspect = true;
        nameLabel = Label(transform, "Name", -45, 45, 390, 46);
        nameLabel.fontStyle = FontStyles.Bold;
        nameLabel.alignment = TextAlignmentOptions.MidlineLeft;
        evolution = Label(transform, "Stage", 357, 45, 202, 29);
        back = Arrow(229, 45, -1, () => ChangeStage(stage - 1));
        forward = Arrow(483, 45, 1, () => ChangeStage(stage + 1));

        var template = picker.unitPrefab;
        Stat(0, -218, -25, template.life);
        Stat(1, -218, -81, null, picker.EnergyGlyph);
        Stat(2, 164, -25, template.damage);
        Stat(3, 164, -81, template.heal);
        Picture(transform, "Divider", null, 0, -122, 1000, 2).color = Gold;
        list = Scroll("Skills", -321, -230, 358, 180, false);
        skillTitle = Label(transform, "Skill", 208, -161, 580, 38);
        skillTitle.alignment = TextAlignmentOptions.MidlineLeft;
        skillTitle.fontStyle = FontStyles.Bold;
        details = Scroll("Description", 208, -260, 580, 134, false);
        description = Label(details.content, "Text", 0, 0, 550, 27);
        description.enableWordWrapping = true;
        description.enableAutoSizing = false;
        description.alignment = TextAlignmentOptions.TopLeft;
        ready = true;
    }

    void Start()
    {
        if (ready) SelectUnit(0);
    }

    void OnEnable()
    {
        if (stages.Count > 0) Refresh();
    }

    static Button Clickable(Image image, UnityEngine.Events.UnityAction action)
    {
        image.raycastTarget = true;
        var button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        return button;
    }

    Button Arrow(float x, float y, int direction, UnityEngine.Events.UnityAction action)
    {
        var area = Picture(transform, "Arrow", null, x, y, 52, 62);
        area.color = Color.clear;
        for (int i = -1; i <= 1; i += 2)
        {
            var arm = Picture(area.transform, "Arm", null, 0, i * 8, 26, 5);
            arm.color = Gold;
            arm.transform.localRotation = Quaternion.Euler(0, 0, -direction * i * 45);
        }
        return Clickable(area, action);
    }

    ScrollRect Scroll(string title, float x, float y, float width, float height, bool horizontal)
    {
        var area = Picture(transform, title, null, x, y, width, height);
        area.color = Color.clear;
        area.raycastTarget = true;
        var scroll = area.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal = horizontal;
        scroll.vertical = !horizontal;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = horizontal ? Step : Row;
        float visibleWidth = horizontal ? width : width - 24;
        var viewport = Picture(area.transform, "Viewport", null, (visibleWidth - width) / 2, 0,
            visibleWidth, height);
        viewport.color = Color.clear;
        viewport.gameObject.AddComponent<RectMask2D>();
        scroll.viewport = viewport.rectTransform;
        var content = new GameObject("Content", typeof(RectTransform)).GetComponent<RectTransform>();
        content.SetParent(viewport.transform, false);
        content.anchorMin = content.anchorMax = content.pivot = Vector2.up;
        content.sizeDelta = new Vector2(visibleWidth, height);
        content.anchoredPosition = Vector2.zero;
        scroll.content = content;
        if (horizontal) return scroll;

        var track = Picture(area.transform, "Track", null, width / 2 - 9, 0, 9, height);
        track.color = new Color32(47, 80, 69, 255);
        track.raycastTarget = true;
        var handle = Picture(track.transform, "Handle", null, 0, 0, 0, 0);
        handle.color = Gold;
        handle.raycastTarget = true;
        var bar = track.gameObject.AddComponent<Scrollbar>();
        bar.handleRect = handle.rectTransform;
        bar.targetGraphic = handle;
        bar.direction = Scrollbar.Direction.BottomToTop;
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        return scroll;
    }

    void BuildCarousel()
    {
        carousel = Scroll("Animals", 0, 179, Window, 150, true);
        carousel.content.sizeDelta = new Vector2(Mathf.Max(Window, units.Count * Step), 150);
        for (int i = 0; i < units.Count; i++)
        {
            int index = i;
            var stats = units[i].estadisticaslvl0;
            var image = Picture(carousel.content, units[i].name,
                stats.retratoTarjeta ? stats.retratoTarjeta : stats.icono,
                (i + .5f) * Step, -75, 134, 116);
            image.rectTransform.anchorMin = image.rectTransform.anchorMax = Vector2.up;
            Clickable(image, () => SelectUnit(index));
            var glow = image.gameObject.AddComponent<UnityEngine.UI.Outline>();
            glow.effectColor = Gold;
            glow.effectDistance = new Vector2(3, 3);
            highlights.Add(glow);
        }
        previous = Arrow(-473, 179, -1, () => Move(-Step));
        next = Arrow(473, 179, 1, () => Move(Step));
        carousel.onValueChanged.AddListener(_ => UpdateArrows());
        UpdateArrows();
    }

    void Move(float delta)
    {
        float limit = carousel.content.sizeDelta.x - Window;
        carousel.StopMovement();
        carousel.content.anchoredPosition = new Vector2(
            Mathf.Clamp(carousel.content.anchoredPosition.x - delta, -limit, 0), 0);
        UpdateArrows();
    }

    void UpdateArrows()
    {
        float offset = -carousel.content.anchoredPosition.x;
        previous.gameObject.SetActive(offset > 1);
        next.gameObject.SetActive(offset + Window < carousel.content.sizeDelta.x - 1);
    }

    void SelectUnit(int index)
    {
        selected = index;
        float left = index * Step + carousel.content.anchoredPosition.x;
        Move(left - Mathf.Clamp(left, 0, Window - Step));
        for (int i = 0; i < highlights.Count; i++)
        {
            highlights[i].enabled = i == selected;
            highlights[i].transform.localScale = Vector3.one * (i == selected ? 1.06f : 1f);
        }
        stages.Clear();
        var unit = units[selected];
        while (unit && !stages.Contains(unit))
        {
            stages.Add(unit);
            unit = unit.estadisticaslvl0.MyEvo.evolution;
        }
        ChangeStage(0);
    }

    void ChangeStage(int index)
    {
        stage = Mathf.Clamp(index, 0, stages.Count - 1);
        skillIndex = 0;
        Refresh();
    }

    void Stat(int index, float x, float y, TMP_Text source, Sprite sprite = null)
    {
        Color tint = Color.white;
        if (source)
        {
            foreach (Transform sibling in source.transform.parent)
            {
                if (!sibling.TryGetComponent<Image>(out var icon) || !icon.sprite) continue;
                sprite = icon.sprite;
                tint = icon.color;
                break;
            }
        }
        Picture(transform, "Stat", sprite, x, y, 37, 37).color = tint;
        values[index] = Label(transform, "Value", x + 179, y, 292, 32);
        values[index].alignment = TextAlignmentOptions.MidlineLeft;
    }

    string Growth(int basis, float gain)
    {
        string suffix = Spanish ? "por nivel" : "per level";
        return $"<b>{basis}</b>  <size=82%>{gain:+0.##;-0.##;0} {suffix}</size>";
    }

    static string Localized(LenguageTexts[] entries, string fallback)
    {
        if (entries != null)
            foreach (var entry in entries)
                if (entry.lenguage == RecursosPersistentes.instancia.myLenguage &&
                    !string.IsNullOrWhiteSpace(entry.description)) return entry.description;
        return fallback ?? "";
    }

    void Refresh()
    {
        var stats = stages[stage].estadisticaslvl0;
        heading.text = Spanish ? "Bestiario" : "Bestiary";
        portrait.sprite = stats.retratoTarjeta ? stats.retratoTarjeta : stats.icono;
        nameLabel.text = Localized(stats.ReturnRace(), stats.razaCriatura);
        evolution.text = (Spanish ? "Evolución " : "Evolution ") + (stage + 1);
        back.gameObject.SetActive(stage > 0);
        forward.gameObject.SetActive(stage + 1 < stages.Count);
        values[0].text = Growth(stats.HPbase, stats.HPPorNivel);
        values[1].text = Growth(stats.puntosDeAccion, stats.puntosDeAccionPorNivel);
        values[2].text = Growth(stats.fuerzaBasica, stats.fuerzaPorNivel);
        values[3].text = Growth(stats.magiaBasica, stats.magiaPorNivel);
        skills.Clear();
        if (stats.movimientosGenerales != null)
            foreach (var skill in stats.movimientosGenerales)
                if (skill) skills.Add(skill);

        while (rows.Count < skills.Count) AddRow(rows.Count);
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].gameObject.SetActive(i < skills.Count);
            if (i >= skills.Count) continue;
            var icon = rows[i].transform.GetChild(0).GetComponent<Image>();
            icon.sprite = skills[i].DevolverImagen();
            icon.enabled = icon.sprite != null;
            rows[i].GetComponentInChildren<TMP_Text>().text = Localized(skills[i].ReturnName(), skills[i].skillName);
        }
        list.StopMovement();
        list.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(Row * 3, Row * skills.Count));
        list.content.anchoredPosition = Vector2.zero;
        SelectSkill(Mathf.Min(skillIndex, skills.Count - 1));
    }

    void AddRow(int index)
    {
        var row = Picture(list.content, "Skill", null, 166, -(index + .5f) * Row, 332, Row - 4);
        row.rectTransform.anchorMin = row.rectTransform.anchorMax = Vector2.up;
        rows.Add(Clickable(row, () => SelectSkill(index)));
        var icon = Picture(row.transform, "Icon", null, -130, 0, 42, 42);
        icon.preserveAspect = true;
        var label = Label(row.transform, "Action", 30, 0, 240, 29);
        label.alignment = TextAlignmentOptions.MidlineLeft;
    }

    void SelectSkill(int index)
    {
        skillIndex = index;
        for (int i = 0; i < skills.Count; i++)
        {
            rows[i].image.color = i == index ? (Color)new Color32(6, 77, 54, 255) : Color.clear;
            var label = rows[i].GetComponentInChildren<TMP_Text>();
            label.color = i == index ? Gold : Ivory;
            label.fontStyle = i == index ? FontStyles.Bold : FontStyles.Normal;
        }

        string body = "";
        skillTitle.text = "";
        if (index >= 0)
        {
            var skill = skills[index];
            skillTitle.text = rows[index].GetComponentInChildren<TMP_Text>().text;
            body = Localized(skill.GeneralDescription(), skill.Descripcion);
            body = body.Replace("<color=blue>", "<color=#39DBEC>").Replace("<color=red>", "<color=#FF6666>")
                .Replace("<u>", "").Replace("</u>", "");
        }
        description.text = EfectDescription.FormatPoints(body);
        float height = Mathf.Max(134, description.GetPreferredValues(description.text, 550, Mathf.Infinity).y + 6);
        details.StopMovement();
        details.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        details.content.anchoredPosition = Vector2.zero;
        description.rectTransform.sizeDelta = new Vector2(550, height);
    }
}
