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
            if(race)race.LoadOptions(unit.estadisticaslvl0.ReturnRace(), "asist");
            life.text = $"{unit.estadisticaslvl0.HPbase}";
            damage.text = $"{unit.estadisticaslvl0.fuerzaBasica}";
            stamine.text = $"{unit.estadisticaslvl0.puntosDeAccion}";
            heal.text = $"{unit.estadisticaslvl0.magiaBasica}";
            icon.sprite = unit.estadisticaslvl0.icono;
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
