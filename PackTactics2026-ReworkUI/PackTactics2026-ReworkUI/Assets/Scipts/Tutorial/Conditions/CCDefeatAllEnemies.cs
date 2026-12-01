using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCDefeatAllEnemies : CampainCondition
{
    public override bool CheckCondition(TutorialScriptManage manager)
    {
        bool check = true;
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {

            Debug.Log($"KetCheck:  {i}");
            if (i != 1)
            {
                if (i > 0 && i <= RecursosPersistentes.instancia.diccionarioEquipos[1].alais.Length)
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
        return check;
    }
}
