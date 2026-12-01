using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MiniDisplayerManager : MonoBehaviour
{
    public DisplayPoints healDisplay;
    public DisplayPoints staminaDisplay;

    public void UpdateDisplay(EstadisticasFichasEspecificas stats)
    {

        if (healDisplay != null) healDisplay.UpdateBars(stats.HPActual, stats.HPMaximaActual);
        if (staminaDisplay != null) staminaDisplay.UpdateBars(stats.puntosDeAccionActual, stats.puntosDeAccionMaximos);
    }
}
