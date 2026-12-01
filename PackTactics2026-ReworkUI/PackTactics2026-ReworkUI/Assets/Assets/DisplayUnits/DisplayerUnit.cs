using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayerUnit : MonoBehaviour
{
    public Image myHealBarr;
    public Image myActionBarr;
    public Image myIcon;
    public FichaEnMapa myUnit;


    public void UpdateCharacter(FichaEnMapa newUnit)
    {
        myUnit = newUnit;
        if (myUnit != null)
        {
            this.gameObject.SetActive(true);
            myIcon.sprite = myUnit.myStats.miOrigen.estadisticaslvl0.icono;
            myHealBarr.fillAmount = ((float)myUnit.myStats.HPActual / (float)myUnit.myStats.HPMaximaActual) / 2;
            myActionBarr.fillAmount = ((float)myUnit.myStats.puntosDeAccionActual / (float)myUnit.myStats.puntosDeAccionMaximos) / 2;
        }
        else
        {
            this.gameObject.SetActive(false);
        }
        
    }
}
