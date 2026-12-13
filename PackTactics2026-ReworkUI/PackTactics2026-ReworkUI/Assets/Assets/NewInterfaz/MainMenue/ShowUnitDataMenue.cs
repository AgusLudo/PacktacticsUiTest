using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShowUnitDataMenue : MonoBehaviour
{
    public int SlotReference;
    public TiposFichas SavedUnit;
    public GenelarTextTranslader race;
    public TextMeshProUGUI life;
    public TextMeshProUGUI damage;
    public TextMeshProUGUI stamine;
    public TextMeshProUGUI heal;
    public Image icon;
    public FillSlidersBeginingTeam manageSliders;
    public GameObject show;

    private bool teamPortrait;

    public void ArrangeTeamSlot(int index, int count)
    {
        var slot = (RectTransform)transform;
        var button = GetComponentInChildren<Button>(true);
        var nameLabel = race.targetText;
        icon.transform.SetParent(slot, false);
        nameLabel.transform.SetParent(slot, false);
        foreach (Transform child in slot)
        {
            if (child != button.transform && child != icon.transform && child != nameLabel.transform)
                child.gameObject.SetActive(false);
        }
        var background = GetComponent<Image>();
        if (background) background.enabled = false;
        Place(slot, (index - (count - 1) * 0.5f) * 205, 0, 186, 180);
        Place(icon.rectTransform, 0, 15, 172, 148);
        Place(nameLabel.rectTransform, 0, -72, 190, 34);
        Place((RectTransform)button.transform, 0, 0, 186, 180);
        button.image.color = Color.clear;
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        nameLabel.raycastTarget = false;
        nameLabel.enableAutoSizing = true;
        nameLabel.fontSizeMin = 16;
        nameLabel.fontSizeMax = 27;
        nameLabel.alignment = TextAlignmentOptions.Center;
        // Single entries belong to the scrollable replacement list.
        if (count > 1)
        {
            Place(slot, (index - (count - 1) * .5f) * 240, 0, 218, 200);
            Place(icon.rectTransform, 0, 28, 154, 132);
            Place(nameLabel.rectTransform, 0, -55, 215, 34);
            Place((RectTransform)button.transform, 0, 0, 218, 200);
            button.gameObject.AddComponent<TeamSlotHover>().Bind(this);
        }
        teamPortrait = true;
        if (SavedUnit) RefreshPortrait(SavedUnit);
    }

    private static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.localScale = Vector3.one;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    private void RefreshPortrait(TiposFichas unit)
    {
        var stats = unit.estadisticaslvl0;
        icon.sprite = teamPortrait && stats.retratoTarjeta ? stats.retratoTarjeta : stats.icono;
    }

    // Start is called before the first frame update
    public void LoadUnit(int slot, TiposFichas unit, FillSlidersBeginingTeam newmanager)
    {
        SlotReference = slot;
        if (unit)
        {
            this.gameObject.SetActive(true);
            string asist = "";
            if (RecursosPersistentes.instancia) asist = unit.estadisticaslvl0.ReturnRace(RecursosPersistentes.instancia.myLenguage);
            //Debug.Log($"alert: {race}");
            //Debug.Log($"alert: {asist}");
            //Debug.Log($"alert: {unit.estadisticaslvl0.ReturnRace()}");
            if(race)race.LoadOptions(unit.estadisticaslvl0.ReturnRace(), unit.estadisticaslvl0.razaCriatura);
            life.text = $"{unit.estadisticaslvl0.HPbase}";
            damage.text = $"{unit.estadisticaslvl0.fuerzaBasica}";
            stamine.text = $"{unit.estadisticaslvl0.puntosDeAccion}";
            heal.text = $"{unit.estadisticaslvl0.magiaBasica}";
            RefreshPortrait(unit);
            SavedUnit = unit;
            if (newmanager) manageSliders = newmanager;
        }
        else
        {
            this.gameObject.SetActive(false);
        }
    }

    public void ChoseSlot()
    {
        if (manageSliders) manageSliders.ChosedSlotUnit(SlotReference);
    }

    public void choseUnit()
    {
        if (manageSliders) if (SavedUnit)
            {
                manageSliders.ChoseUnitForSlot(SlotReference, SavedUnit);
            }
    }

    // Update is called once per frame
    public void UpdateID(int slot)
    {
        SlotReference = slot;
    }


}
