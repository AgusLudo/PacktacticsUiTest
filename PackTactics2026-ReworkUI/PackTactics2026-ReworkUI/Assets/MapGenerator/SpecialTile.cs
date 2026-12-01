using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SpecialTile : Tile
{
    public SpecialManagers myManager;
    public string myText;
    override public int EndTurnAction()
    {
        if (myHex.ownewr != 0)
        {
            if (myManager == null) myManager = FindObjectOfType<SpecialManagers>();
            
            if (myHex.objectOverMe != null)
            {
                Action();
            }
            StartCoroutine(Shine(0.8f));
        }

        return pointsGiven;

    }

    public void ShowTutorial()
    {
        if (myManager != null) if (myManager.displaySpecialData != null) myManager.displaySpecialData.text = myText;
    }

    virtual public bool tutorialCondition()
    {
        return (myHex.objectOverMe != null);
    }

    public void Action()
    {
        ShowTutorial();
    }

    //override public string GetMyDescription()
    //{
    //    return $"";
    //}

    override public void MakeSpecial()
    {
        ShowTutorial();
    }
}
