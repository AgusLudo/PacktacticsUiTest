using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UnitMarketView : MonoBehaviour
{
    static readonly Color Ivory = new Color32(255, 239, 202, 255);
    static readonly Color Gold = new Color32(244, 187, 74, 255);
    static readonly Color Red = new Color32(255, 110, 105, 255);

    sealed class Offer
    {
        public BuyButton source;
        public int id;
        public Image portrait;
        public UnityEngine.UI.Outline highlight;
        public TMP_Text name, price;
        public Image coin;
        public GameObject check;
    }

    readonly List<Offer> offers = new List<Offer>();
    Offer selected;
    TMP_Text title, health, energy, damage, healing, action, cost;
    Button buy;
    Image buyCoin;

    static void Place(RectTransform rect, Transform parent, float x, float y, float w, float h)
    {
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
    }

    static Image Picture(Transform parent, string name, Sprite sprite, float x, float y, float w, float h)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        Place(image.rectTransform, parent, x, y, w, h);
        image.sprite = sprite;
        image.preserveAspect = sprite != null;
        image.raycastTarget = false;
        return image;
    }

    static TMP_Text Label(Transform parent, string name, float x, float y, float width, int size)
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

    void Awake()
    {
        // Keep the original purchase handlers and their scene references.
        var scroll = GetComponentInChildren<ScrollRect>(true);
        scroll.gameObject.SetActive(false);
    }

    void Start()
    {
        var game = RecursosPersistentes.instancia;
        foreach (var source in GetComponentsInChildren<BuyButton>(true))
        {
            int id = game.generalDex.ReturnUnitID(source.unit);
            // The starter is included in the scene but already belongs to every team.
            if (id < 0 || (id == 0 && game.playerGeneralResourses.GetUnitCheck(id))) continue;
            offers.Add(new Offer { source = source, id = id });
        }

        var heading = transform.Find("Text (TMP)").GetComponent<TMP_Text>();
        Place(heading.rectTransform, transform, -160, 285, 680, 88);
        PackTypography.ApplyFont(heading);
        heading.alignment = TextAlignmentOptions.MidlineLeft;
        heading.color = Ivory;
        heading.fontStyle = FontStyles.Bold;
        heading.margin = Vector4.zero;
        if (offers.Count == 0) return;

        float spacing = 1020f / offers.Count;
        for (int i = 0; i < offers.Count; i++)
            BuildOffer(offers[i], (i - (offers.Count - 1) * .5f) * spacing, spacing);

        Picture(transform, "Divider", null, 0, -66, 1000, 2).color = Gold;
        title = Label(transform, "Unit", -217, -157, 560, 46);
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.MidlineLeft;
        var first = offers[0].source;
        var picker = first.unitMenue;
        var template = picker.unitPrefab;
        health = Stat(template.life, -478);
        Picture(transform, "Energy", picker.EnergyGlyph, -345, -249, 37, 37);
        energy = Value(-345);
        energy.color = new Color32(72, 215, 239, 255);
        damage = Stat(template.damage, -212);
        damage.color = Red;
        healing = Stat(template.heal, -79);

        var button = Picture(transform, "Buy", first.marketButton, 297, -206, 398, 98);
        button.raycastTarget = true;
        buy = button.gameObject.AddComponent<Button>();
        buy.targetGraphic = button;
        buy.onClick.AddListener(Purchase);
        action = Label(button.transform, "Action", -57, 0, 197, 36);
        buyCoin = Picture(button.transform, "Coin", first.marketCoin, 66, 0, 43, 43);
        cost = Label(button.transform, "Price", 125, 0, 74, 32);
        selected = offers.Find(item => !game.playerGeneralResourses.GetUnitCheck(item.id)) ?? offers[0];
        Refresh();
    }

    TMP_Text Value(float x)
    {
        return Label(transform, "Value", x + 56, -249, 68, 30);
    }

    TMP_Text Stat(TMP_Text original, float x)
    {
        foreach (Transform child in original.transform.parent)
        {
            if (!child.TryGetComponent<Image>(out var icon) || !icon.sprite) continue;
            Picture(transform, icon.name, icon.sprite, x, -249, 37, 37).color = icon.color;
            break;
        }
        return Value(x);
    }

    void BuildOffer(Offer item, float x, float spacing)
    {
        var stats = item.source.unit.estadisticaslvl0;
        var slot = Picture(transform, item.source.unit.name, null, x, 88, spacing - 4, 280);
        slot.color = Color.clear;
        slot.raycastTarget = true;
        var button = slot.gameObject.AddComponent<Button>();
        button.targetGraphic = slot;
        button.onClick.AddListener(() => { selected = item; Refresh(); });
        float width = Mathf.Min(175, spacing - 24);
        item.portrait = Picture(slot.transform, "Portrait", stats.retratoTarjeta ? stats.retratoTarjeta : stats.icono,
            0, 47, width, 157);
        item.highlight = item.portrait.gameObject.AddComponent<UnityEngine.UI.Outline>();
        item.highlight.effectColor = Gold;
        item.highlight.effectDistance = new Vector2(3, 3);
        item.name = Label(slot.transform, "Name", 0, -56, spacing - 6, 30);
        item.coin = Picture(slot.transform, "Coin", item.source.marketCoin, -33, -103, 33, 33);
        item.price = Label(slot.transform, "Price", 20, -103, spacing - 48, 25);
        var check = Picture(slot.transform, "Check", null, -70, -103, 26, 24);
        check.color = Color.clear;
        item.check = check.gameObject;
        var shortArm = Picture(check.transform, "Left", null, -6, -2, 12, 4);
        shortArm.color = Gold;
        shortArm.transform.localRotation = Quaternion.Euler(0, 0, -45);
        var longArm = Picture(check.transform, "Right", null, 4, 2, 22, 4);
        longArm.color = Gold;
        longArm.transform.localRotation = Quaternion.Euler(0, 0, 48);
    }

    void Purchase()
    {
        selected.source.BuyUnit();
        Refresh();
    }

    void OnEnable()
    {
        if (selected != null) Refresh();
    }

    void Refresh()
    {
        var game = RecursosPersistentes.instancia;
        var wallet = game.playerGeneralResourses;
        int balance = wallet.ReturnMoney();
        bool spanish = (int)game.myLenguage == 0;
        string purchased = spanish ? "Comprado" : "Purchased";
        foreach (var item in offers)
        {
            bool owned = wallet.GetUnitCheck(item.id);
            bool active = item == selected;
            item.name.text = item.source.unit.estadisticaslvl0.ReturnRace(game.myLenguage);
            item.highlight.enabled = active;
            item.name.color = active ? Gold : Ivory;
            item.portrait.transform.localScale = Vector3.one * (active ? 1.1f : 1f);
            item.portrait.color = owned && !active ? new Color(.75f, .75f, .75f) : Color.white;
            item.check.SetActive(owned);
            item.coin.enabled = !owned;
            item.price.text = owned ? purchased : item.source.Prise.ToString();
            item.price.color = owned || balance >= item.source.Prise ? Gold : Red;
        }

        var stats = selected.source.unit.estadisticaslvl0;
        title.text = selected.name.text;
        health.text = stats.HPbase.ToString();
        energy.text = stats.puntosDeAccion.ToString();
        damage.text = stats.fuerzaBasica.ToString();
        healing.text = stats.magiaBasica.ToString();
        int price = selected.source.Prise;
        bool unlocked = wallet.GetUnitCheck(selected.id);
        buy.interactable = !unlocked && balance >= price;
        buyCoin.enabled = cost.enabled = !unlocked;
        cost.text = price.ToString();
        cost.color = balance >= price ? Ivory : Red;
        action.text = unlocked ? purchased : (spanish ? "Comprar" : "Buy");
        action.rectTransform.anchoredPosition = new Vector2(unlocked ? 0 : -57, 0);
    }
}
