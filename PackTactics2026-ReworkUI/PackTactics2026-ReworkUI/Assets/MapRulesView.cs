using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnitMenuUI;

public sealed class MapRulesView : MonoBehaviour
{
    static readonly Color Track = new Color32(38, 82, 73, 255);
    static readonly Color Teal = new Color32(21, 211, 175, 255);
    MainMenue menu;
    RectTransform page;
    int tab, offset, itemCount;
    bool Spanish => (int)RecursosPersistentes.instancia.myLenguage == 0;
    string T(string es, string en) => Spanish ? es : en;

    public void Initialize(MainMenue source)
    {
        menu = source;
        // Keep the serialized controls as the source of truth for match setup.
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        if (isActiveAndEnabled) Draw();
    }

    void OnEnable()
    {
        if (menu) Draw();
    }

    TMP_Text TextAt(string value, float x, float y, float width, int size)
    {
        var label = Label(page, value, x, y, width, size);
        label.text = value;
        return label;
    }

    Button Hit(float x, float y, float w, float h, Action click)
    {
        var target = Picture(page, "Button", null, x, y, w, h);
        target.color = Color.clear;
        target.raycastTarget = true;
        var button = target.gameObject.AddComponent<Button>();
        button.targetGraphic = target;
        button.onClick.AddListener(() => click());
        return button;
    }

    void Draw()
    {
        if (page)
        {
            page.gameObject.SetActive(false);
            Destroy(page.gameObject);
        }
        page = new GameObject("Map rules", typeof(RectTransform)).GetComponent<RectTransform>();
        Place(page, transform, 0, 0, 1100, 720);
        var title = TextAt(T("Mapa y reglas", "Map and rules"), -150, 289, 700, 58);
        title.alignment = TextAlignmentOptions.MidlineLeft;
        title.fontStyle = FontStyles.Bold;
        string[] tabs = { T("Juego","Game"), T("Eventos","Events"), T("Terrenos","Terrain"), T("Decoraciones","Decorations") };
        Picture(page, "Divider", null, 0, 173, 1000, 2).color = Track;
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;
            float x = -375 + 250 * i;
            var label = TextAt(tabs[i], x, 211, 242, 31);
            if (tab == i)
            {
                label.color = Gold;
                Picture(page, "Active", null, x, 173, 232, 4).color = Gold;
            }
            else Hit(x, 211, 244, 65, () => { tab = index; offset = 0; Draw(); }).targetGraphic = label;
        }
        if (tab == 0)
        {
            Rule(menu.mercados, T("Cartas máximas","Maximum cards"), -270, 92);
            Rule(menu.probs, T("Probabilidad de aparición","Spawn chance"), -270, -42, "%");
            Rule(menu.puntos, T("Capacidad de monedas","Coin capacity"), -270, -176);
            Rule(menu.specialPoints, T("Minas","Mines"), 270, 92, level:true);
            Rule(menu.guardiansAmount, T("Guardianes","Guardians"), 270, -42, level:true);
            return;
        }
        if (tab == 2)
        {
            Dimension(menu.X, T("Ancho","Width"), -243);
            Dimension(menu.Y, T("Alto","Height"), 242);
        }
        else if (tab == 1)
            Rule(menu.probsEvent, T("Frecuencia de eventos","Event frequency"), 0, 128, "%", 980);
        else
            Rule(menu.probsDecoration, T("Densidad de decoraciones","Decoration density"), 0, 128, "%", 980);
        Grid();
    }

    void Dimension(Slider source, string name, float x)
    {
        TextAt(name, x - 95, 112, 145, 30);
        TextAt(source.value.ToString("0"), x + 57, 112, 70, 30);
        foreach (int delta in new[] {-1, 1})
        {
            float pos = x + 57 + delta * 69;
            var sign = TextAt(delta < 0 ? "−" : "+", pos, 112, 55, 38);
            float next = source.value + delta;
            if (!CanEdit(source) || next < source.minValue || next > source.maxValue) sign.color = Track;
            else
            {
                sign.color = Gold;
                Hit(pos, 112, 55, 56, () => { source.value = next; Draw(); }).targetGraphic = sign;
            }
        }
    }

    // The original panels are hidden, so activeInHierarchy would block every rule.
    static bool CanEdit(Slider source) => source.enabled && source.interactable;

    void Rule(Slider source, string caption, float x, float y, string suffix = "", float width = 450, bool level = false)
    {
        float space = level ? 135 : 98;
        TextAt(caption, x - space/2, y, width - space, 29).alignment = TextAlignmentOptions.MidlineLeft;
        var number = TextAt(caption + " value", x + (width-space)/2, y, space, 28);
        number.alignment = TextAlignmentOptions.MidlineRight;
        void Display(float value)
        {
            string[] levels = { "0", T("Bajo","Low"), T("Medio","Medium"), T("Alto","High") };
            number.text = level && value >= 0 && value < levels.Length ? levels[(int)value] : value.ToString("0") + suffix;
        }
        Display(source.value);
        var bar = Bar(source, source.value, x, y-43, width);
        if (!CanEdit(source))
        {
            bar.gameObject.AddComponent<CanvasGroup>().alpha = .45f;
            number.color = new Color32(153,168,158,255);
            return;
        }
        bar.onValueChanged.AddListener(v => { source.value = v; Display(source.value); });
    }

    Slider Bar(Slider model, float value, float x, float y, float width)
    {
        var area = Picture(page, "Rate", null, x, y, width, 42);
        area.color = Color.clear;
        area.raycastTarget = true;
        var bar = area.gameObject.AddComponent<Slider>();
        bar.interactable = CanEdit(model);
        bar.minValue = model.minValue;
        bar.maxValue = model.maxValue;
        bar.wholeNumbers = model.wholeNumbers;
        var track = Picture(area.transform, "Track", null, 0, 0, width-20, 7);
        track.color = Track;
        var fill = Picture(track.transform, "Fill", null, 0, 0, 0, 0);
        fill.color = Teal;
        var thumb = Picture(track.transform, "Handle", null, 0, 0, 20, 14);
        thumb.color = Ivory;
        bar.targetGraphic = thumb;
        bar.fillRect = fill.rectTransform;
        bar.handleRect = thumb.rectTransform;
        bar.SetValueWithoutNotify(value);
        return bar;
    }

    string Local(LenguageTexts[] names, string fallback)
    {
        if (names != null)
            foreach (var item in names)
                if (item.lenguage == RecursosPersistentes.instancia.myLenguage &&
                    !string.IsNullOrWhiteSpace(item.description)) return item.description;
        return fallback;
    }

    void Grid()
    {
        var manager = menu.MapMenue;
        var dex = RecursosPersistentes.instancia.generalDex;
        var data = RecursosPersistentes.instancia.playerGeneralResourses;
        var cells = new List<Action<int>>();
        if (tab == 1)
        {
            var options = manager.containerPosibleEvents.GetComponentsInChildren<EventSlot>(true);
            for (int i = 0; i < dex.eventsDex.Length; i++)
            {
                int id = i;
                var e = dex.eventsDex[id];
                if (!e || !data.GetEventCheck(id)) continue;
                cells.Add(n => Cell<EventSlot>(n, Local(e.eventNames, e.eventName), e.eventIcon,
                    manager.prefabSelectedEvent.ingreso, data.ReturnEventCountain(id).amounts,
                    () => manager.currentListEvents.Find(s => s.myEvent == e),
                    () => Array.Find(options, option => option.myEvent == e)?.AddMe(),
                    s => s.ingreso, s => s.RemoveMe()));
            }
        }
        else if (tab == 2)
        {
            var options = manager.containerPosibleTiles.GetComponentsInChildren<CasillaDeOpciones>(true);
            for (int i = 0; i < dex.tileDex.Length; i++)
            {
                int id = i;
                var tile = dex.tileDex[id];
                if (!tile || !data.GetTileCheck(id)) continue;
                cells.Add(n => Cell<CasillaDeOpciones>(n, Local(tile.ReturnName(), tile.tileName), tile.myIcon,
                    manager.prefabSelectedTile.rate, data.ReturnTileCountain(id).amounts,
                    () => manager.currentList.Find(s => s.mytileTipe == tile),
                    () => Array.Find(options, option => option.mytileTipe == tile)?.AddMe(),
                    s => s.rate, s => s.RemoveMe()));
            }
        }
        else
        {
            var options = manager.containerPosibleSlots.GetComponentsInChildren<CasillaDecoraciones>(true);
            for (int i = 0; i < dex.decorationsDex.Length; i++)
            {
                int id = i;
                var deco = dex.decorationsDex[id];
                if (!data.GetDecorationCheck(id) || !deco.token) continue;
                var stats = deco.token.estadisticaslvl0;
                cells.Add(n => Cell<CasillaDecoraciones>(n, Local(stats.ReturnRace(), stats.razaCriatura), stats.icono,
                    manager.prefabSelectedObstacles.ingreso, data.ReturnDecorationCountain(id).amounts,
                    () => manager.currentListObstacle.Find(s => s.myObstacle.token == deco.token),
                    () => Array.Find(options, option => option.myObstacle.token == deco.token)?.AddMe(),
                    s => s.ingreso, s => s.RemoveMe()));
            }
        }
        itemCount = cells.Count;
        if (cells.Count == 0)
        {
            TextAt(T("Sin elementos disponibles","No items available"), 0, -90, 900, 30);
            return;
        }
        if (offset >= cells.Count) offset = 0;
        for (int i = offset; i < Mathf.Min(offset + 6, cells.Count); i++) cells[i](i-offset);
        if (cells.Count <= 6) return;
        TextAt($"{offset/6+1} / {(cells.Count+5)/6}", 0, -325, 100, 23);
        if (offset > 0) Pager(-1);
        if (offset + 6 < cells.Count) Pager(1);
    }

    void Pager(int direction)
    {
        int x = direction * 95;
        var arrow = TextAt(direction < 0 ? "‹" : "›", x, -325, 58, 38);
        arrow.color = Gold;
        Hit(x, -325, 60, 50, () => { offset += direction * 6; Draw(); }).targetGraphic = arrow;
    }

    void Cell<S>(int index, string caption, Sprite sprite, Slider model, int saved,
        Func<S> find, Action add, Func<S,Slider> rate, Action<S> remove)
        where S : Component
    {
        float x = (index % 3 - 1) * 330;
        float y = (tab == 3 && itemCount <= 3)
            ? -112 : -17 - (index/3)*197;
        var current = find();
        var icon = Picture(page, caption, sprite, x, y + 44, 122, 99);
        icon.enabled = sprite != null;
        var label = TextAt(caption, x-32, y-25, 221, 27);
        var slider = Bar(model, current ? rate(current).value : saved, x, y-65, 256);
        var background = Picture(page, "Enabled", null, x+112, y-25, 48, 23);
        var knob = Picture(background.transform, "Switch", null, 0, 0, 19, 19);
        knob.color = Ivory;
        void Refresh()
        {
            bool on = current != null;
            slider.interactable = on && CanEdit(rate(current));
            background.color = on ? new Color32(0,147,120,255) : Track;
            knob.rectTransform.anchoredPosition = new Vector2(on ? 12 : -12, 0);
            icon.color = (tab == 2 ? Color.white : Ivory) * new Color(1,1,1,on ? 1 : .32f);
            label.color = on ? Ivory : new Color32(153,168,158,255);
            slider.fillRect.GetComponent<Image>().color = on ? Teal : Track;
        }
        slider.onValueChanged.AddListener(v =>
        {
            if (!current) return;
            rate(current).value = v;
        });
        Hit(x, y+24, 290, 132, () =>
        {
            if (current) remove(current);
            else add(); // Original AddMe chooses the initial weight and updates the save.
            current = find();
            if (current) slider.SetValueWithoutNotify(rate(current).value);
            Refresh();
        });
        Refresh();
    }
}
