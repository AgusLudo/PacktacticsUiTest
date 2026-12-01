using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CCWinFast : CampainCondition
{

    public int maxTurn;

    public override bool CheckCondition(TutorialScriptManage manager)
    {
        if(invert) return manager.timer > maxTurn;
        return manager.timer <= maxTurn;
    }
}
