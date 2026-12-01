using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCHaveCards : CampainCondition
{
    public int cardAmount;

    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(1))
        {
            return (RecursosPersistentes.instancia.diccionarioEquipos[1].myCards.Where(x => x).Count() >= cardAmount);
        }
        else { return false; }
    }
}
