using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileReset : SpecialTile
{
    //public Vector3Int objetivoReset;
    TutorialManager tut;

    override public int EndTurnAction()
    {
        if (myHex.ownewr != 0)
        {
            if (myManager == null) myManager = FindObjectOfType<SpecialManagers>();

            if (myHex.objectOverMe != null)
            {
                Action();
                ReturnAction();
            }
            StartCoroutine(Shine(0.8f));
        }

        return pointsGiven;
    }

    public virtual bool ReturnCondition()
    {
        return false;
    }

    public virtual void ReturnAction()
    {
        if (myHex.objectOverMe != null)
        {
            if (tut == null)tut = FindObjectOfType<TutorialManager>();
            if (myHex.objectOverMe.myStats.lvl == 1)
            {
                tut.TutorialSpawn(tut.casillaInicio, RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1, myHex.objectOverMe.myStats.miOrigen, 1, myHex.objectOverMe.myStats.exp);
            }
            else
            {
                tut.TutorialSpawn(tut.casillaInicio, RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1, myHex.objectOverMe.myStats.miOrigen, 2, 0);
            }
            Destroy(myHex.objectOverMe.gameObject);
        }
    }

}
