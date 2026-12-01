using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class KillThemAll : WinCondition
{

    public override int CheckWinCondition(Condition checkCondition)
    {
        if (checkCondition == Condition.KillTHemAll)
        {
            int winerTeam = 0;
            int teamsAlive = 0;

            foreach(int asistent in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
            {
                bool winer = true;
                //Debug.Log($"testing {asistent}");
                foreach (FichaEnMapa i in RecursosPersistentes.instancia.diccionarioEquipos[asistent].unidades.Where(ficha => ficha))
                {
                    i.UpdateMyBars();
                }
                foreach (int c in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
                {
                    
                    if (asistent != c)
                    {
                        //Debug.Log($"{asistent} get here");
                        if (c <= 0 || c > RecursosPersistentes.instancia.diccionarioEquipos[asistent].alais.Length)
                        {
                            //Debug.Log($"{asistent} is alay of {c}: {false}");
                            winer = false;
                        }
                        else if (!RecursosPersistentes.instancia.diccionarioEquipos[asistent].alais[c - 1])
                        {
                            //Debug.Log($"{asistent} is alay of {c}: {RecursosPersistentes.instancia.diccionarioEquipos[asistent].alais[c - 1]}");
                            if (RecursosPersistentes.instancia.diccionarioEquipos[c].unidades.Where(ficha => ficha).Any()) winer = false;
                        }
                        else
                        {
                            //Debug.Log($"{asistent} is alay of {c}: {RecursosPersistentes.instancia.diccionarioEquipos[asistent].alais[c - 1]}");
                        }
                    }
                }
                if (winer) return asistent;
            }
        }
        
        return 0;
    }
}
