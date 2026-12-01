using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class MoveTutorial : TutorialStep
{

    public int targetAmount;
    /*
    public override bool CheckWin(TutorialScriptManage manager, bool changing)
    {
        if (manager.tiles.Values.Where(x => x.ownewr == 1).Count() >= targetAmount)
        {
            if (changing)ChangeAllUnitsFactions(manager);
            return true;
        }
        return false;
    }

    public override bool CheckSurvive(TutorialScriptManage manager)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(1))
        {
            return RecursosPersistentes.instancia.diccionarioEquipos[1].unidades.Where(x=>x).Any();
        }
        else { return false; }
        
    }
    public override void Update()
    {
        if (checkeingChange)
        {
            // Suscribirse al evento en la inicialización
            if (savedManager)
            {
                savedManager.EndTurn();
            }
        }
    }

    public override void HandleTileCaptured(int newTeam)
    {
        if (!savedManager) savedManager = FindObjectOfType<TutorialScriptManage>();
        // Suscribirse al evento en la inicialización
        if (savedManager)
        {
            if (CheckWin(savedManager, false)) checkeingChange = true;
        }
    }*/
}
