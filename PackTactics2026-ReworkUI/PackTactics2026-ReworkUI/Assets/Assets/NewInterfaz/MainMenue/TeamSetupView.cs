using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnitMenuUI;

public sealed class TeamSetupView : MonoBehaviour
{
    FillSlidersBeginingTeam picker;
    TeamCompositionData data;
    TMP_Text heading, players, count, control, faction, empty, units;
    TMP_Text[] fields, tabs;
    Image[] dots;
    Image line, swatch, emblem;
    Button less, more;
    bool Spanish => (int)RecursosPersistentes.instancia.myLenguage == 0;

    TMP_Text TextAt(string key, float x, float y, float width, int size, bool left = false)
    {
        var t = Label(transform, key, x, y, width, size);
        if (left) t.alignment = TextAlignmentOptions.MidlineLeft;
        return t;
    }

    Button Hit(float x, float y, float width, UnityEngine.Events.UnityAction action)
    {
        var area = Picture(transform, "Select", null, x, y, width, 54);
        area.color = Color.clear;
        area.raycastTarget = true;
        var b = area.gameObject.AddComponent<Button>();
        b.targetGraphic = area;
        b.onClick.AddListener(action);
        return b;
    }

    Button Step(int delta, int x)
    {
        var symbol = TextAt("Step", x, 289, 50, 36);
        symbol.text = delta < 0 ? "−" : "+";
        var button = Hit(x, 289, 54, () => {
            data.teamNumber.value += delta;
            Refresh();
        });
        button.targetGraphic = symbol;
        return button;
    }

    public void Build(FillSlidersBeginingTeam source)
    {
        picker = source;
        data = picker.data;
        // Keep the original listeners and state alive, including the legacy tab labels.
        foreach (Transform child in transform)
        {
            if (child == picker.names.transform || child == picker.sliderUnits.transform ||
                child == picker.sliderColors.transform || child == picker.sliderIcons.transform ||
                child == picker.sliderFaction.transform) continue;
            var group = child.GetComponent<CanvasGroup>();
            if (!group) group = child.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0;
            group.interactable = group.blocksRaycasts = false;
        }
        heading = TextAt("Teams", -300, 289, 400, 58, true);
        heading.fontStyle = FontStyles.Bold;
        players = TextAt("Players", 198, 289, 185, 30);
        count = TextAt("Count", 391, 289, 66, 31);
        less = Step(-1, 319);
        more = Step(1, 463);
        tabs = new TMP_Text[data.slidersChosers.Length];
        dots = new Image[tabs.Length];
        Picture(transform, "Divider", null, 0, 176, 1000, 2).color = new Color32(67,100,88,255);
        line = Picture(transform, "Active tab", null, 0, 178, 208, 4);
        line.color = Gold;
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            float x = -375 + i * 250;
            tabs[i] = TextAt("Team", x+19, 216, 188, 29);
            dots[i] = Picture(transform, "Team color", null, x-92, 216, 15, 15);
            dots[i].rectTransform.localRotation = Quaternion.Euler(0,0,45);
            var button = Hit(x, 216, 232, () => {
                if (data.slidersChosers[index].interactable) data.UpdateSlides(index);
            });
            button.targetGraphic = tabs[i];
        }
        fields = new TMP_Text[5];
        for (int i = 0; i < 3; i++)
        {
            int x = (i-1)*334;
            fields[i] = TextAt("Field", x, 141, 270, 25, true);
            Picture(transform, "Baseline", null, x, 80, 270, 1).color = Ivory;
        }
        var input = picker.names;
        Place((RectTransform)input.transform, transform, -334, 109, 270, 51);
        if (input.targetGraphic) input.targetGraphic.color = Color.clear;
        input.textComponent.raycastTarget = true;
        input.textComponent.enableAutoSizing = false;
        input.textComponent.fontSize = 29;
        input.textComponent.alignment = TextAlignmentOptions.MidlineLeft;
        input.onValueChanged.AddListener(value => tabs[data.IntChosen].text = value);
        control = TextAt("Control", -20, 109, 230, 29, true);
        faction = TextAt("Faction", 314, 109, 230, 29, true);
        Hit(0,109,270, () => { data.UpdateIsPlayer(); Refresh(); }).targetGraphic = control;
        Hit(334,109,270,picker.ChosedSlotFaction).targetGraphic = faction;
        var flag = picker.flagSpectacle.flag.flag;
        Place(flag.rectTransform, transform, -363, -6, 113, 113);
        flag.raycastTarget = false;
        fields[3] = TextAt("Color", -68, 25, 160, 25, true);
        fields[4] = TextAt("Emblem", 254, 25, 270, 25, true);
        foreach (var field in fields) field.color = Gold;
        swatch = Picture(transform, "Color", null, -125, -17, 38, 38);
        emblem = Picture(transform, "Emblem", null, 147, -16, 46, 46);
        emblem.preserveAspect = true;
        empty = TextAt("None", 236, -17, 234, 28, true);
        Hit(-68,-17,160,picker.ChosedSlotColor);
        Hit(254,-17,270,picker.ChosedSlotSprite);
        Chevron(116, 109);
        Chevron(450, 109);
        Chevron(-9, -17);
        Chevron(372, -17);
        Picture(transform,"Line",null,-68,-44,160,1).color = Ivory;
        Picture(transform,"Line",null,254,-44,270,1).color = Ivory;
        Picture(transform,"Units divider",null,0,-78,1000,1).color = Ivory;
        units = TextAt("Units",-330,-107,340,29,true);
        var row = new GameObject("Formation",typeof(RectTransform)).GetComponent<RectTransform>();
        Place(row, transform, 0,-225,1000,216);
        foreach (var slot in picker.SeeUnits)
            if (slot) slot.transform.SetParent(row,false);
        Refresh();
    }

    void Chevron(float x, float y)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            var stroke = Picture(transform, "Chevron", null, x + side * 5, y, 15, 3);
            stroke.color = Ivory;
            stroke.rectTransform.localRotation = Quaternion.Euler(0,0,side * 42);
        }
    }

    void OnEnable() { if (picker) Refresh(); }

    public void Refresh()
    {
        bool es = Spanish;
        heading.text = es ? "Equipos" : "Teams";
        players.text = es ? "Jugadores" : "Players";
        units.text = es ? "Unidades" : "Units";
        fields[0].text = es ? "Nombre" : "Name";
        fields[1].text = "Control";
        fields[2].text = es ? "Facción" : "Faction";
        fields[3].text = "Color";
        fields[4].text = es ? "Emblema" : "Emblem";
        var slider = data.teamNumber;
        count.text = slider.value.ToString("0");
        less.interactable = slider.interactable && slider.value > slider.minValue;
        more.interactable = slider.interactable && slider.value < slider.maxValue;
        int selected = data.IntChosen;
        for (int i = 0; i < tabs.Length; i++)
        {
            bool available = data.slidersChosers[i].interactable;
            var muted = new Color32(139,159,148,255);
            tabs[i].text = data.teams[i].teamName;
            tabs[i].color = !available ? (Color)muted : i == selected ? Gold : Ivory;
            dots[i].color = available ? data.teams[i].myColor.myColor : (Color)muted;
        }
        line.rectTransform.anchoredPosition = new Vector2(-375+250*selected,178);
        var team = data.teams[selected];
        control.text = team.isPlayer ? (es ? "Jugador" : "Player") : (es ? "IA" : "AI");
        faction.text = team.myKingdom && !string.IsNullOrWhiteSpace(team.myKingdom.factionName)
            ? team.myKingdom.factionName : (es ? "Aleatoria" : "Random");
        swatch.color = team.myColor.myColor;
        emblem.sprite = team.myColor.factionIcon;
        emblem.enabled = emblem.sprite != null;
        empty.text = emblem.enabled ? "" : (es ? "Sin emblema" : "No emblem");
    }
}
