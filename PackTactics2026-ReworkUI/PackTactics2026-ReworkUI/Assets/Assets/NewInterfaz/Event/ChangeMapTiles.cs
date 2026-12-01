using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMapTiles : GameEvents
{
    public TileChangeRelation[] options;

    public override void PlayEvent(TileManager manager)
    {
        foreach (HexTyle h in manager.tiles.Values)
        {
            Change(h);
        }
    }

    public void Change(HexTyle chosenHex)
    {
        if (!chosenHex) return;
        if (!chosenHex.tileType) return;
        foreach (TileChangeRelation option in options)
        {
            if(option.origin && option.newTile)
            if ( option.origin == chosenHex.tileType)
            {
                    if (option.rate > Random.Range(0, 100))
                    {
                        chosenHex.updateTile(option.newTile);
                        PlayParticleinHex(chosenHex);
                        return;
                    }
            }
        }
    }
}
