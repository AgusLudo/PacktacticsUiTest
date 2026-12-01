using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CCMove : CampainCondition
{

    public int targetAmount;
    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if (manager.tiles.Values.Where(x => x.ownewr == 1).Count() >= targetAmount)
        {
            return true;
        }
        return false;
    }
}
