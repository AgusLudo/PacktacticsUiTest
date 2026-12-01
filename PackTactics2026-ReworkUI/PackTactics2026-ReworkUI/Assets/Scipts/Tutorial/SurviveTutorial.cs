using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SurviveTutorial : TutorialStep
{
    /*
    public override bool CheckWin(TutorialScriptManage manager, bool changing)
    {
        bool check = true;
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {

            Debug.Log($"KetCheck:  {i}");
            if (i != 1)
            {
                if (i> 0 && i <= RecursosPersistentes.instancia.diccionarioEquipos[1].alais.Length)
                {
                    if (!RecursosPersistentes.instancia.diccionarioEquipos[1].alais[i - 1])
                    {
                        if (RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(x => x).Any()) return false;
                    }
                }
                else
                {
                    if (RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(x => x).Any()) return false;
                }
                
                
                Debug.Log($"KetCheck: {i} tiene  {RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Count()} ");
                foreach (FichaEnMapa f in RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(x => x))
                {
                    Debug.Log(f);
                }

            }
        }
        if(changing)if (check) ChangeAllUnitsFactions(manager);
        return check;
    }

    public override bool CheckSurvive(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(1))
        {
            return RecursosPersistentes.instancia.diccionarioEquipos[1].unidades.Where(x=>x).Any();
        }
        else { return false; }

    }
*/
}
