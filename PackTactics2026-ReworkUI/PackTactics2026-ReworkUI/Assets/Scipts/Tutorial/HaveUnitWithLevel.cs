using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class HaveUnitWithLevel : TutorialStep
{
    public int targetLevel;
/*
    public override bool CheckWin(TutorialScriptManage manager, bool changing)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(1))
        {
            bool check = RecursosPersistentes.instancia.diccionarioEquipos[1].unidades.Where(x => x).Where(x => x.myStats.lvl >= targetLevel).Any();
            if (check) if(changing) ChangeAllUnitsFactions(manager);
            return check;
        }
        else { return false; }
    }

    public override bool CheckSurvive(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(1))
        {
            return (RecursosPersistentes.instancia.diccionarioEquipos[1].unidades.Where(x => x).Any() && RecursosPersistentes.instancia.diccionarioEquipos[1].myCards.Where(x => x).Any());
        }
        else { return false; }

    }
*/
}
