using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BeOnPosition : TutorialStep
{

    public Vector2Int[] targets;

    /*public override bool CheckWin(TutorialScriptManage manager, bool changing)
    {
        foreach(Vector2Int target in targets)
        {
            if (manager.tiles.ContainsKey(UtilytiClass.offSetToCube(target)))
            {
                if (manager.tiles[UtilytiClass.offSetToCube(target)].objectOverMe && manager.tiles[UtilytiClass.offSetToCube(target)].ownewr == 1)
                {
                    if(changing) ChangeAllUnitsFactions(manager);
                    return true;
                }
            }
        }
        
        return false;
    }

    public override bool CheckSurvive(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(1))
        {
            return RecursosPersistentes.instancia.diccionarioEquipos[1].unidades.Where(x => x).Any();
        }
        else { return false; }

    }

    public override void Update()
    {
        if (checkeingChange)
        {
            if (savedManager)
            {
                savedManager.EndTurn();
            }
        }
    }
/*
    public override void HandleTileCaptured(int newTeam)
    {
        if (!savedManager) savedManager = FindObjectOfType<TutorialScriptManage>();
        // Suscribirse al evento en la inicialización
        if (savedManager)
        {
            if(CheckWin(savedManager, false)) checkeingChange = true;
        }
    }
*/
}
