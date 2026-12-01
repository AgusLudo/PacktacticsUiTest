using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCSpeUnitPosit : CCHaveUnitWithCondition
{
    public Vector2Int[] targets;

    public bool checkTeam;


    public override bool CheckCondition(TutorialScriptManage manager)
    {
        List<FichaEnMapa> asistingList = new List<FichaEnMapa>();

        foreach (Vector2Int target in targets)
        {
            if (manager.tiles.ContainsKey(UtilytiClass.offSetToCube(target)))
            {
                if (manager.tiles[UtilytiClass.offSetToCube(target)].objectOverMe)
                {
                    asistingList.Add(manager.tiles[UtilytiClass.offSetToCube(target)].objectOverMe);
                }
            }
        }

        FichaEnMapa[] filteredUnits = asistingList.ToArray();
        filteredUnits = Filter(filteredUnits);

        if (checkTeam) filteredUnits = filteredUnits.Where(x => x.team == TargetTeam).ToArray();

        if (invert) return !filteredUnits.Any();
        return filteredUnits.Any();

        
    }
}
