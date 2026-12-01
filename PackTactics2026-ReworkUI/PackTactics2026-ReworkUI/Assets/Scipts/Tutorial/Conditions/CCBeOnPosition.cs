using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CCBeOnPosition : CampainCondition
{
    public Vector2Int[] targets;

    public override bool CheckCondition(TutorialScriptManage manager)
    {
        foreach (Vector2Int target in targets)
        {
            if (manager.tiles.ContainsKey(UtilytiClass.offSetToCube(target)))
            {
                if (manager.tiles[UtilytiClass.offSetToCube(target)].objectOverMe && manager.tiles[UtilytiClass.offSetToCube(target)].ownewr == 1)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
