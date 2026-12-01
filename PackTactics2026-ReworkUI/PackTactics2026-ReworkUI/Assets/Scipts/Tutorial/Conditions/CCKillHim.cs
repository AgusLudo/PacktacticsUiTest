using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCKillHim : CCHaveUnitWithCondition
{
    
    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TargetTeam))
        {
            FichaEnMapa[] filteredUnits = RecursosPersistentes.instancia.diccionarioEquipos[TargetTeam].unidades.Where(x => x).ToArray();
            filteredUnits = Filter(filteredUnits);

            return !filteredUnits.Any();
        }
        else { return true; }
    }
}
