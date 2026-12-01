using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SeeUnitPreviev : MonoBehaviour
{
    public TiposFichas unit;

    public PrevievFiller previever;

    public void ButtonAction(){
        if (previever){
            previever.LoadUnit(unit);
        }
    }

    
}
