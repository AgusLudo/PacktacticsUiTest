using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public struct TeamSlot
{
    //Buton

}

public class TeamDispley : MonoBehaviour
{
    public NewTeamDisplay[] teams;


    public void Charge()
    {
        for (int i = 0; i < teams.Length; i++)
        {
            if (teams != null)
            {
                if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(i + 1))
                {
                    teams[i].gameObject.SetActive(true);
                    teams[i].Work(RecursosPersistentes.instancia.diccionarioEquipos[i + 1].unidades.Where(token => token != null).ToArray());
                    teams[i].cover.color = RecursosPersistentes.instancia.coloresEquipos[i + 1].myColor;
                }
                else
                {
                    teams[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
