using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class TileVictoria : SpecialTile
{
    TutorialManager tut;
    override public int EndTurnAction()
    {
        if (myHex.objectOverMe != null)
        {
            if (myHex.neigbours.Where(ficha => ficha.objectOverMe != null).Where(ficha => ficha.objectOverMe.team == 2).Any())
            {
                if (tut == null) tut = FindObjectOfType<TutorialManager>();
                if (myHex.objectOverMe.myStats.lvl == 1)
                {
                    tut.TutorialSpawn(tut.casillaInicio, RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1, myHex.objectOverMe.myStats.miOrigen, 1, myHex.objectOverMe.myStats.exp);
                }
                else
                {
                    tut.TutorialSpawn(tut.casillaInicio, RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1, myHex.objectOverMe.myStats.miOrigen, 2, 0);
                }
                Destroy(myHex.objectOverMe.gameObject);

                foreach (Vector3Int i in tut.enemigos.posiciones)
                {
                    if (tut.tiles[i].objectOverMe == null)
                    {
                        tut.TutorialSpawn(i, RecursosPersistentes.instancia.coloresEquipos[2].myterial, 2, tut.enemigos.ficha, 1, 0);
                    }
                }
            }
            if (myHex.ownewr != 0)
            {
                RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
            }

        }
        

        return pointsGiven;

    }
}
