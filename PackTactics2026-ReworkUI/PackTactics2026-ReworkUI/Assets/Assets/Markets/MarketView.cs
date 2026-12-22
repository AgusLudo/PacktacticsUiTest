using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarketView : MonoBehaviour
{
    [SerializeField] Sprite panel;
    [SerializeField] Sprite coins;
    [SerializeField] Sprite die;
    [SerializeField] Sprite primary;
    [SerializeField] Sprite secondary;
    [SerializeField] Button close;

    static readonly Color Ivory = new Color32(255, 239, 202, 255);
    static readonly Color Gold = new Color32(232, 184, 92, 255);
    static bool Spanish => (int)RecursosPersistentes.instancia.myLenguage == 0;
    MarketSlot[] slots;
    TextMeshProUGUI title;
    TextMeshProUGUI balance;
    TextMeshProUGUI closeLabel;
    int? lastBalance;

    public string mySound = "OpenMarket";

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    static Image Picture(Transform parent, string name, Sprite sprite, float x, float y, float width, float height)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        Place(image.rectTransform, x, y, width, height);
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    static void Style(TextMeshProUGUI label, float size)
    {
        PackTypography.ApplyFont(label);
        label.color = Ivory;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 18;
        label.fontSizeMax = size;
        label.enableWordWrapping = false;
        label.margin = Vector4.zero;
        label.raycastTarget = false;
    }

    TextMeshProUGUI Label(string name, float x, float y, float width, float size)
    {
        var label = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.transform.SetParent(transform, false);
        Place(label.rectTransform, x, y, width, 90);
        Style(label, size);
        return label;
    }

    void Awake()
    {
        slots = GetComponent<Market>().slots;
        var root = (RectTransform)transform;
        Place(root, 0, 0, 1120, 636);
        GetComponent<Image>().enabled = false;
        var shade = Picture(root, "Shade", null, 0, 0, 8000, 8000);
        shade.color = new Color(0, 0, 0, .62f);
        shade.raycastTarget = true;
        shade.transform.SetAsFirstSibling();
        Picture(root, "Shop panel", panel, 0, 0, 1120, 636).transform.SetSiblingIndex(1);
        title = Label("Title", 0, 218, 560, 68);
        title.fontStyle = FontStyles.Bold;
        balance = Label("Balance", 468, 218, 112, 48);
        Picture(root, "Wallet", coins, 383, 218, 78, 58).preserveAspect = true;
        Place((RectTransform)close.transform, 0, -253, 260, 65);
        close.image.sprite = secondary;
        close.image.type = Image.Type.Simple;
        closeLabel = close.GetComponentInChildren<TextMeshProUGUI>(true);
        Style(closeLabel, 35);
        for (int i = 0; i < slots.Length; i++)
        {
            float x = (i - (slots.Length - 1) * .5f) * 365;
            if (i > 0) Picture(root, "Divider", null, x - 182.5f, -15, 2, 284).color = Gold;
            SetupSlot(slots[i], x);
        }
    }

    void SetupSlot(MarketSlot slot, float x)
    {
        Place((RectTransform)slot.transform, x, -15, 344, 310);
        slot.background.enabled = false;
        Place(slot.icon.rectTransform, 0, 65, 274, 146);
        slot.icon.preserveAspect = true;
        slot.icon.raycastTarget = false;
        Place(slot.cardNameSlot.rectTransform, 0, -39, 338, 58);
        Style(slot.cardNameSlot, 39);
        Place((RectTransform)slot.button.transform, 0, 0, 344, 310);
        var price = Picture(slot.transform, "Price", secondary, 0, -119, 235, 70);
        slot.button.image.color = Color.clear;
        slot.button.targetGraphic = price;
        var colors = slot.button.colors;
        colors.normalColor = new Color(.88f, .88f, .88f);
        colors.highlightedColor = Color.white;
        slot.button.colors = colors;
        var currency = Picture(slot.transform, "Currency", coins, -34, -119, 62, 46);
        currency.preserveAspect = true;
        slot.buttonText.transform.SetAsLastSibling();
        Style(slot.buttonText, 38);
        slot.DefaultColor = Ivory;
        slot.FailColor = new Color32(255, 66, 59, 255);
        slot.soldMesage.transform.SetAsLastSibling();
        foreach (Transform child in slot.soldMesage.transform) child.gameObject.SetActive(false);
        Place((RectTransform)slot.soldMesage.transform, 0, 0, 344, 310);
        slot.soldMesage.GetComponent<Image>().color = new Color(0, 0, 0, .36f);
        slot.RefreshOffer = () =>
        {
            var card = slot.card.card;
            if (!card) return;
            bool free = slot.card.price == 0;
            bool gift = card.cardName == "FreeCoin";
            slot.icon.sprite = gift ? coins : card.cardName == "Fortuna" ? die :
                card.myIcon ? card.myIcon : slot.card.cardSprite;
            slot.cardNameSlot.text = gift && free ? (Spanish ? "Moneda gratis" : "Free coin") : card.cardName;
            price.sprite = free && slot.enable ? primary : secondary;
            currency.enabled = !free && slot.enable;
            Place(slot.buttonText.rectTransform, currency.enabled ? 37 : 0, -119, currency.enabled ? 94 : 212, 57);
            slot.buttonText.text = !slot.enable ? (Spanish ? "Vendido" : "Sold") :
                free ? (Spanish ? "Gratis" : "Free") : slot.card.price.ToString();
            if (!slot.enable) slot.buttonText.color = Ivory;
        };
    }

    void OnEnable()
    {
        transform.SetAsLastSibling();
        lastBalance = null;
        RefreshBalance();
        FindObjectOfType<AudioManager>()?.Play(mySound);
    }

    void LateUpdate()
    {
        RefreshBalance();
    }

    void RefreshBalance()
    {
        var data = RecursosPersistentes.instancia;
        if (!data || !TileManager.instance ||
            !data.diccionarioEquipos.TryGetValue(TileManager.instance.currentTurn, out var team)) return;
        int current = team.points;
        if (current == lastBalance) return;
        lastBalance = current;
        balance.text = current.ToString();
        title.text = Spanish ? "Tienda" : "Shop";
        closeLabel.text = Spanish ? "Cerrar" : "Close";
        foreach (var slot in slots)
            if (slot.card.card) slot.UpdateButtons();
    }
}
