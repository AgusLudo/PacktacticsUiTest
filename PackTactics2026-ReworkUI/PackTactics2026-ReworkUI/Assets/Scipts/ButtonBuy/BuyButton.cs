using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BuyButton : MonoBehaviour
{
    public Sprite marketCoin;
    public Sprite marketButton;
    public int Prise;
    public TiposFichas unit;
    public TextMeshProUGUI prisePlace;
    public FillSlidersBeginingTeam unitMenue;
    public TemporalShowMoney moneyShow;


    void Start()
    {
        if(!unit)
        {
            this.gameObject.SetActive(false);
            return;
        }
        if (prisePlace)
        {
            prisePlace.text = $"{Prise}";
        }
        int i = RecursosPersistentes.instancia.generalDex.ReturnUnitID(unit);
        if (i < 0) { this.gameObject.SetActive(false); return; }

        this.gameObject.SetActive(!RecursosPersistentes.instancia.playerGeneralResourses.GetUnitCheck(i));
    }

    public void BuyUnit()
    {
        if (RecursosPersistentes.instancia.playerGeneralResourses.ReturnMoney() >= Prise)
        {
            int i = RecursosPersistentes.instancia.generalDex.ReturnUnitID(unit);
            if (i < 0) { this.gameObject.SetActive(false); return; }
            if (!RecursosPersistentes.instancia.playerGeneralResourses.GetUnitCheck(i))
            {
                RecursosPersistentes.instancia.playerGeneralResourses.UpdateMoney(-Prise);
                RecursosPersistentes.instancia.playerGeneralResourses.UpdateUnits(i, true);
                if (unitMenue) unitMenue.FillUnitsMenue();
                if (moneyShow) moneyShow.Start();
                this.gameObject.SetActive(false);

            }

        }
    }


}
