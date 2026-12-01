using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCIsAlive : CampainCondition
{

    public int team = 1;

    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            if(invert) return !RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Where(x => x).Any();
            return RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Where(x => x).Any();
        }
        else { return false; }
    }
    
}
