using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class FillSlidersBeginingTeam : MonoBehaviour
{
    public TiposFichas[] begineUnits;
    public List<ShowUnitDataMenue> unitChoseList = new List<ShowUnitDataMenue>();
    public Transform containerUnits;
    public GameObject sliderUnits;
    public ShowUnitDataMenue unitPrefab;

    [SerializeField] private Sprite energyGlyph;
    public Sprite EnergyGlyph => energyGlyph;
    public Sprite[] begineSprites;
    public List<ShowSpritesMenue> spritetChoseList = new List<ShowSpritesMenue>();
    public Transform containerIcons;
    public GameObject sliderIcons;
    public ShowSpritesMenue spritePrefab;


    public Colorin[] beginingColors;
    public List<ShowColorsMenue> colorChoseList = new List<ShowColorsMenue>();
    public Transform containerColors;
    public GameObject sliderColors;
    public ShowColorsMenue colorPrefab;

    public Kingdoms[] begineFactions;
    public List<ShowFactionMenue> factionChoseList = new List<ShowFactionMenue>();
    public Transform containerfactions;
    public GameObject sliderFaction;
    public ShowFactionMenue FactionPrefab;

    public ShowUnitDataMenue[] SeeUnits;
    public ManageFlagSpectacle flagSpectacle;
    public Image butonFaction;

    public TeamCompositionData data;

    public TMP_InputField names;
    // Start is called before the first frame update


    public void ClearWindows(Transform container)
    {
        if (!container) return;
        // Obtiene todos los hijos del GameObject
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
    public void FillUnitsMenue()
    {
        unitChoseList.Clear();
        ClearWindows(containerUnits);
        if (containerUnits && sliderUnits && unitPrefab) foreach (TiposFichas f in begineUnits)
            {
                if (f)
                {
                    for (int i = 0; i < RecursosPersistentes.instancia.generalDex.unitDex.Length; i++)
                    {
                        if (RecursosPersistentes.instancia.generalDex.unitDex[i].unit)
                        {
                            if (f == RecursosPersistentes.instancia.generalDex.unitDex[i].unit)
                            {
                                if (RecursosPersistentes.instancia.playerGeneralResourses.GetUnitCheck(i))
                                {
                                    ShowUnitDataMenue asist = Instantiate(unitPrefab, containerUnits);
                                    asist.ArrangeTeamSlot(0, 1);
                                    asist.LoadUnit(-1, f, this);
                                    unitChoseList.Add(asist);
                                }
                            }
                        }
                    }
                }
            }
    }

    private TeamSetupView setup;

    private void SetPicking(bool open)
    {
        foreach (var slot in SeeUnits)
            if (slot) slot.GetComponentInChildren<TeamSlotHover>(true)?.SetPicker(open);
    }

    void Start()
    {
        for (int i = 0; i < SeeUnits.Length; i++)
        {
            if (SeeUnits[i]) SeeUnits[i].ArrangeTeamSlot(i, SeeUnits.Length);
        }
        data.Call();

        //LoadUnitsMenueBegine(0);
        
        names.textComponent.color = new Color32(255, 239, 209, 255);
        names.customCaretColor = true;
        names.caretColor = names.textComponent.color;
        names.selectionColor = new Color(0.2f, 0.75f, 0.65f, 0.48f);
        ConfigureChoicePanel(sliderColors, "Color", "Color");
        ConfigureChoicePanel(sliderIcons, "Emblema", "Emblem");
        ConfigureChoicePanel(sliderFaction, "Facción", "Faction");
        ConfigureUnitPicker();
        FillUnitsMenue();
        setup = gameObject.AddComponent<TeamSetupView>();
        setup.Build(this);
        if (spritePrefab && sliderIcons && containerIcons) foreach (Sprite f in begineSprites)
            {
                ShowSpritesMenue asist = Instantiate(spritePrefab, containerUnits);
                asist.transform.SetParent(containerIcons);
                asist.LoadSprite(f, this);
                /*if (f)
                {
                }*/
            }
        if (colorPrefab && sliderColors && containerColors) foreach (Colorin f in beginingColors)
            {
                    ShowColorsMenue asist = Instantiate(colorPrefab, containerUnits);
                    asist.transform.SetParent(containerColors);
                    asist.LoadColor(f, this);
            }
        if (FactionPrefab && sliderFaction && containerfactions) foreach (Kingdoms f in begineFactions)
            {
                if (f)
                {
                    for (int i = 0; i < RecursosPersistentes.instancia.generalDex.factionsDex.Length; i++)
                    {
                        if (RecursosPersistentes.instancia.generalDex.factionsDex[i])
                        {
                            if (f == RecursosPersistentes.instancia.generalDex.factionsDex[i])
                            {
                                if (RecursosPersistentes.instancia.playerGeneralResourses.GetFactionCheck(i))
                                {
                                    ShowFactionMenue asist = Instantiate(FactionPrefab, containerfactions);
                                    asist.transform.SetParent(containerfactions);
                                    asist.LoadFaction(f, this);
                                }
                            }
                        }
                    }
                }
            }
        LoadMenue(data.IntChosen);
        CloseAll();
    }

    public void LoadUnitsMenueBegine(int number)
    {
        if (RecursosPersistentes.instancia)
        {
            for (int i = 0; i < RecursosPersistentes.instancia.equiposTraspaso[number].unidades.Length; i++)
            {
                if (i < SeeUnits.Length) if (SeeUnits[i])
                    {
                        SeeUnits[i].LoadUnit(i, RecursosPersistentes.instancia.equiposTraspaso[number].unidades[i], this);
                    }
            }
        }
    }

    public void LoadMenue(int number)
    {
        CloseAll();
        for (int i = 0; i < data.teams[number].currentUnits.Length; i++)
            {
                if (i < SeeUnits.Length) if (SeeUnits[i])
                    {
                        SeeUnits[i].LoadUnit(i, RecursosPersistentes.instancia.generalDex.unitDex[ReturnUnitFromList(number, i)].unit, this);
                    }
            }
        ChoseColorForSlot(data.teams[number].myColor);
        ChoseSpriteForSlot(data.teams[number].myColor.factionIcon);
        ChoseFactionForSlot(data.teams[number].myKingdom);
        names.text = data.teams[number].teamName;
        data.UpdatePlayerShow(number);
        if (setup) setup.Refresh();
        
    }

    public int ReturnUnitFromList(int user, int slot)
    {
        return RecursosPersistentes.instancia.playerGeneralResourses.ReturnUnit(user, slot);

    }

    public void LoadFlag(Colorin loadFlag)
    {
        
    }


    private int editingSlot = -1;
    private int editingTeam;
    private RectTransform formation;
    private Vector2 restingPosition;
    private int restingOrder;
    private TMP_Text pickerTitle;
    private TMP_Text preview;
    private ShowUnitDataMenue previewUnit;
    private ScrollRect unitScroll;
    private Outline selectionOutline;

    private static void Position(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * 0.5f;
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    private TMP_Text PickerLabel(string label, float x, float y, float width, float size, Transform parent = null)
    {
        var obj = new GameObject(label, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent ? parent : sliderUnits.transform, false);
        var text = obj.GetComponent<TextMeshProUGUI>();
        Position(text.rectTransform, x, y, width, 52);
        PackTypography.ApplyFont(text);
        text.fontSize = size;
        text.color = new Color32(255, 236, 201, 255);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.raycastTarget = false;
        text.text = "";
        return text;
    }

    private TMP_Text healthValue, damageValue, healingValue, actionValue, moreUnits;

    private TMP_Text StatValue(TextMeshProUGUI source, float x)
    {
        // The icon and number are siblings in the existing UnitDataDisplay prefab.
        foreach (Transform sibling in source.transform.parent)
        {
            var original = sibling.GetComponent<Image>();
            if (!original || !original.sprite) continue;
            PlaceStatIcon(original.sprite, original.color, x);
            break;
        }
        return PickerLabel("Stat value", x + 63, -215, 88, 23);
    }

    private void PlaceStatIcon(Sprite sprite, Color tint, float x)
    {
        var obj = new GameObject(sprite.name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(sliderUnits.transform, false);
        var icon = obj.GetComponent<Image>();
        icon.sprite = sprite;
        icon.color = tint;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        Position(icon.rectTransform, x, -215, 27, 27);
    }

    private void ConfigureChoicePanel(GameObject picker, string spanish, string english)
    {
        var scroll = picker.GetComponent<ScrollRect>();
        var panel = (RectTransform)picker.transform;
        Position(panel, 0, -230, 1040, 222);
        foreach (Transform child in panel)
            if (child != scroll.viewport) child.gameObject.SetActive(false);

        var border = picker.GetComponent<Image>();
        border.enabled = true;
        border.sprite = null;
        border.color = new Color32(177, 139, 70, 255);
        var fill = new GameObject("Panel", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        fill.transform.SetParent(panel, false);
        fill.transform.SetAsFirstSibling();
        Position(fill.rectTransform, 0, 0, 1036, 218);
        fill.color = new Color32(4, 36, 31, 255);
        fill.raycastTarget = false;

        Position(scroll.viewport, 0, -20, 980, 145);
        var grid = scroll.content.GetComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 12;
        grid.cellSize = new Vector2(64, 64);
        grid.spacing = new Vector2(14, 10);
        grid.childAlignment = TextAnchor.UpperLeft;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.scrollSensitivity = 42;
        var title = PickerLabel("Choices", -40, 77, 900, 28, panel);
        title.text = (int)RecursosPersistentes.instancia.myLenguage == 0 ? spanish : english;
        var close = PickerLabel("Close", 478, 77, 52, 32, panel);
        close.text = "×";
        close.alignment = TextAlignmentOptions.Center;
        close.raycastTarget = true;
        var button = close.gameObject.AddComponent<Button>();
        button.targetGraphic = close;
        button.onClick.AddListener(CloseAll);
    }

    private void UpdateScrollHint(Vector2 position)
    {
        moreUnits.enabled = unitScroll.content.rect.height > unitScroll.viewport.rect.height + 1
            && position.y > 0.005f;
    }

    private void ConfigureUnitPicker()
    {
        unitScroll = sliderUnits.GetComponent<ScrollRect>();
        var panel = (RectTransform)sliderUnits.transform;
        Position(panel, 0, -90, 1094, 524);
        var surface = sliderUnits.GetComponent<Image>();
        surface.enabled = true;
        surface.sprite = null;
        surface.color = new Color32(3, 28, 23, 255);
        surface.raycastTarget = true;
        foreach (Transform child in panel)
            if (child != unitScroll.viewport) child.gameObject.SetActive(false);

        Position(unitScroll.viewport, 0, -75, 1020, 194);
        unitScroll.horizontal = false;
        unitScroll.vertical = true;
        unitScroll.scrollSensitivity = 42;
        unitScroll.movementType = ScrollRect.MovementType.Clamped;
        var grid = containerUnits.GetComponent<GridLayoutGroup>();
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 5;
        grid.cellSize = new Vector2(188, 180);
        grid.spacing = new Vector2(14, 12);
        grid.childAlignment = TextAnchor.UpperCenter;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        var content = (RectTransform)containerUnits;
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        containerUnits.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        pickerTitle = PickerLabel("Replacement", -35, 50, 930, 32);
        preview = PickerLabel("Unit name", -407, -215, 186, 24);
        healthValue = StatValue(unitPrefab.life, -290);
        PlaceStatIcon(energyGlyph, Color.white, -168);
        actionValue = PickerLabel("Action points", -105, -215, 88, 23);
        damageValue = StatValue(unitPrefab.damage, -40);
        healingValue = StatValue(unitPrefab.heal, 95);
        moreUnits = PickerLabel("More units", 364, -215, 258, 21);
        moreUnits.alignment = TextAlignmentOptions.MidlineRight;
        unitScroll.onValueChanged.AddListener(UpdateScrollHint);
        var close = PickerLabel("Close picker", 480, 50, 58, 36);
        close.text = "×";
        close.alignment = TextAlignmentOptions.Center;
        close.raycastTarget = true;
        var closeButton = close.gameObject.AddComponent<Button>();
        closeButton.targetGraphic = close;
        closeButton.onClick.AddListener(CloseAll);
    }

    public void ChosedSlotUnit(int i)
    {
        if (i < 0 || i >= SeeUnits.Length || !SeeUnits[i] || !SeeUnits[i].SavedUnit) return;
        CloseAll();
        SetPicking(true);
        editingSlot = i;
        editingTeam = data.IntChosen;
        formation = (RectTransform)SeeUnits[i].transform.parent;
        restingPosition = formation.anchoredPosition;
        restingOrder = formation.GetSiblingIndex();
        sliderUnits.SetActive(true);
        sliderUnits.transform.SetAsLastSibling();
        formation.SetAsLastSibling();
        formation.anchoredPosition = new Vector2(restingPosition.x, 76);
        selectionOutline = SeeUnits[i].icon.GetComponent<Outline>();
        if (!selectionOutline) selectionOutline = SeeUnits[i].icon.gameObject.AddComponent<Outline>();
        selectionOutline.effectColor = new Color32(255, 199, 80, 255);
        selectionOutline.effectDistance = new Vector2(2, -2);
        selectionOutline.enabled = true;
        string prefix = (int)RecursosPersistentes.instancia.myLenguage == 0 ? "Reemplazar a " : "Replace ";
        pickerTitle.text = prefix + SeeUnits[i].race.targetText.text;
        foreach (var unit in unitChoseList) if (unit) unit.UpdateID(i);
        Canvas.ForceUpdateCanvases();
        unitScroll.verticalNormalizedPosition = 1;
        moreUnits.text = (int)RecursosPersistentes.instancia.myLenguage == 0 ? "Más unidades abajo ↓" : "More units below ↓";
        UpdateScrollHint(unitScroll.normalizedPosition);
        SetPreview(SeeUnits[i]);
    }

    private void SetPreview(ShowUnitDataMenue unit)
    {
        if (previewUnit == unit) return;
        if (previewUnit) previewUnit.icon.color = Color.white;
        previewUnit = unit;
        if (unit != SeeUnits[editingSlot]) unit.icon.color = new Color32(206, 255, 224, 255);
        var stats = unit.SavedUnit.estadisticaslvl0;
        preview.text = unit.race.targetText.text;
        healthValue.text = stats.HPbase.ToString();
        actionValue.text = $"<color=#48D7EF>{stats.puntosDeAccion}</color>";
        damageValue.text = $"<color=#F47871>{stats.fuerzaBasica}</color>";
        healingValue.text = stats.magiaBasica.ToString();
    }

    private void Update()
    {
        if (editingSlot < 0) return;
        if (Input.GetKeyDown(KeyCode.Escape)) { CloseAll(); return; }
        var camera = unitScroll.GetComponentInParent<Canvas>().worldCamera;
        var pointer = Input.mousePosition;
        var candidate = SeeUnits[editingSlot];
        var selected = EventSystem.current ? EventSystem.current.currentSelectedGameObject : null;
        bool inside = RectTransformUtility.RectangleContainsScreenPoint(unitScroll.viewport, pointer, camera);
        foreach (var unit in unitChoseList)
        {
            if (!unit || !unit.SavedUnit) continue;
            if (inside && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)unit.transform, pointer, camera))
            {
                candidate = unit;
                break;
            }
            if (selected && selected.transform.IsChildOf(unit.transform)) candidate = unit;
        }
        SetPreview(candidate);
    }

    private void OnDisable()
    {
        if (editingSlot >= 0) CloseAll();
    }

    public void ChosedSlotColor()
    {
        if (sliderColors)
        {
            CloseAll();
            sliderColors.transform.SetAsLastSibling();
            sliderColors.SetActive(true);
        }

    }

    public void ChosedSlotSprite()
    {
        if (sliderIcons)
        {
            CloseAll();
            sliderIcons.transform.SetAsLastSibling();
            sliderIcons.SetActive(true);
        }

    }

    public void ChosedSlotFaction()
    {
        if (sliderFaction)
        {
            CloseAll();
            sliderFaction.transform.SetAsLastSibling();
            sliderFaction.SetActive(true);
        }

    }

    public void ChoseUnitForSlot(int slotm, TiposFichas newUnit)
    {
        if (editingSlot < 0 || slotm != editingSlot || editingTeam != data.IntChosen || !newUnit) return;
        SeeUnits[slotm].LoadUnit(slotm, newUnit, this);
        data.UpdateUnit(slotm, data.IntChosen, newUnit);
        CloseAll();
    }

    public void ChoseColorForSlot(Colorin newColor)
    {
        if (sliderColors.activeSelf) sliderColors.SetActive(false);
        flagSpectacle.UpdateColor(newColor);
        data.CheckAnothersColors(data.IntChosen, newColor);
        if (setup) setup.Refresh();
        
    }

    public void ChoseSpriteForSlot(Sprite newSprite)
    {
        if (sliderIcons.activeSelf) sliderIcons.SetActive(false);
        flagSpectacle.UpdateIcon(newSprite);
        data.teams[data.IntChosen].myColor.factionIcon = newSprite;
        if (setup) setup.Refresh();
    }


    public void ChoseFactionForSlot(Kingdoms newKingdom)
    {
        if (sliderFaction.activeSelf) sliderFaction.SetActive(false);
        data.teams[data.IntChosen].myKingdom = newKingdom;

        if(newKingdom) butonFaction.sprite = newKingdom.factionIcon;
        if (setup) setup.Refresh();
    }
    public void CloseAll()
    {
        if (editingSlot >= 0)
        {
            formation.anchoredPosition = restingPosition;
            formation.SetSiblingIndex(restingOrder);
            selectionOutline.enabled = false;
            if (previewUnit) previewUnit.icon.color = Color.white;
            previewUnit = null;
            editingSlot = -1;
            SetPicking(false);
        }
        if (sliderUnits) sliderUnits.SetActive(false);
        if (sliderIcons) sliderIcons.SetActive(false);
        if (sliderColors) sliderColors.SetActive(false);
        if (sliderFaction) sliderFaction.SetActive(false);
        for (int a = 0; a < SeeUnits.Length; a++)
        {
            if (SeeUnits[a]) if (SeeUnits[a].show) SeeUnits[a].show.gameObject.SetActive(false);
        }
    }

    
}
