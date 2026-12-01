using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCHaveUnitsWithCondition : CCHaveUnitWithCondition
{

    public int targetCuantity;

    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TargetTeam))
        {
            FichaEnMapa[] filteredUnits = RecursosPersistentes.instancia.diccionarioEquipos[TargetTeam].unidades.Where(x => x).ToArray();
            filteredUnits = Filter(filteredUnits);

            if (invert) return !(filteredUnits.Length >= targetCuantity);
            return (filteredUnits.Length >= targetCuantity);
        }
        else { return invert; }
    }

}
