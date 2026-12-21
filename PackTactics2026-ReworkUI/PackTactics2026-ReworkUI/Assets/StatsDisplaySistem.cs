using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnitMenuUI;

public class StatsDisplaySistem : MonoBehaviour
{
    public TextMeshProUGUI lifeDisplay;
    public TextMeshProUGUI damageDisplay;
    public TextMeshProUGUI healDisplay;
    public TextMeshProUGUI stamineDisplay;
    public MovingBox moving;
    [SerializeField] private Image background;

    static readonly Color Bonus = new Color32(83, 223, 255, 255);
    static readonly Color Warning = new Color32(255, 119, 106, 255);
    TMP_Text lifeLabel, damageLabel, energyLabel, healLabel;
    Lenguage? language;

    void Awake()
    {
        background.gameObject.AddComponent<MenuSectionFrame>();
        Picture(moving.transform, "Divider", null, 0, 0, 2, 78).color = Gold;
        lifeLabel = Row(lifeDisplay, -110, 24);
        damageLabel = Row(damageDisplay, -110, -24);
        energyLabel = Row(stamineDisplay, 110, 24);
        healLabel = Row(healDisplay, 110, -24);
    }

    static TMP_Text Row(TextMeshProUGUI value, float x, float y)
    {
        var icon = value.transform.parent.GetComponent<Image>();
        var panel = icon.transform.parent;
        Place(icon.rectTransform, panel, x - 86, y, 34, 34);
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        var label = Label(panel, value.name + " Label", x - 19, y, 92, 22);
        label.alignment = TextAlignmentOptions.MidlineLeft;
        Place(value.rectTransform, panel, x + 67, y, 74, 36);
        PackTypography.ApplyFont(value);
        value.margin = Vector4.zero;
        value.fontSize = value.fontSizeMax = 22;
        value.fontSizeMin = 12;
        value.enableAutoSizing = true;
        value.enableWordWrapping = false;
        value.alignment = TextAlignmentOptions.MidlineLeft;
        value.raycastTarget = false;
        return label;
    }

    void Update()
    {
        var game = RecursosPersistentes.instancia;
        if (!game) return;
        if (language != game.myLenguage)
        {
            language = game.myLenguage;
            bool spanish = language == Lenguage.Espaniol;
            lifeLabel.text = spanish ? "Vida" : "Health";
            damageLabel.text = spanish ? "Daño" : "Damage";
            energyLabel.text = spanish ? "Energía" : "Energy";
            healLabel.text = spanish ? "Curación" : "Healing";
        }
        if (moving && Input.GetKeyDown(game.Controls.displayStats))
            moving.Activate();
    }

    public void UpdateData(FichaEnMapa ficha)
    {
        if (!ficha) return;
        SetDamage(ficha);
        SetHeal(ficha);
        SetStamina(ficha);
        SetLife(ficha);
    }

    static Color ModifierColor(List<Vector2Int> modifiers)
    {
        int total = 0;
        foreach (var modifier in modifiers) total += modifier.x;
        return total > 0 ? Bonus : total < 0 ? Warning : Ivory;
    }

    public void SetDamage(FichaEnMapa ficha)
    {
        damageDisplay.color = ModifierColor(ficha.myStats.fuerzaBuff);
        damageDisplay.text = ficha.myStats.fuerzaActual.ToString();
    }

    public void SetHeal(FichaEnMapa ficha)
    {
        healDisplay.color = ModifierColor(ficha.myStats.magiaBuff);
        healDisplay.text = ficha.myStats.magiaActual.ToString();
    }

    public void SetStamina(FichaEnMapa ficha)
    {
        var stats = ficha.myStats;
        stamineDisplay.color = ModifierColor(stats.puntosDeBuff);
        stamineDisplay.text = $"{stats.puntosDeAccionActual}/{stats.puntosDeAccionMaximos}";
    }

    public void SetLife(FichaEnMapa ficha)
    {
        var stats = ficha.myStats;
        float ratio = stats.HPMaximaActual > 0 ? (float)stats.HPActual / stats.HPMaximaActual : 0;
        lifeDisplay.color = ratio > .75f ? Ivory : ratio > .3f ? Gold : Warning;
        lifeDisplay.text = $"{stats.HPActual}/{stats.HPMaximaActual}";
    }
}
