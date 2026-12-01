using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FichaMercado : FichaCapturable
{
    // Start is called before the first frame update
    public override bool CanActNow()
    {
        bool can = team == TileManager.instance.currentTurn;

        if (can == false && team == 0)
        {
            foreach(HexTyle i in myTile.neigbours)
            {
                if (i != null)
                {
                    if (i.ownewr == TileManager.instance.currentTurn) can = true;
                }
            }
        }

        return can;
    }
}
