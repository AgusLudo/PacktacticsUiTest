using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class CampainCondition : MonoBehaviour
{
    public bool invert;
    public void Start()
    {
        this.enabled = false;
    }

    public virtual bool CheckCondition(TutorialScriptManage manager)
    {
        return true;
    }
}
