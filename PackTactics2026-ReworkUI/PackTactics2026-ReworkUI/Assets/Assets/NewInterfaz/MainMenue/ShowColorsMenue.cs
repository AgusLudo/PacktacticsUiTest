using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowColorsMenue : MonoBehaviour
{
    public Colorin savedColorin;
    public Image flag;
    public FillSlidersBeginingTeam manageSliders;
    public void LoadColor(Colorin unit, FillSlidersBeginingTeam newmanager)
    {
        this.gameObject.SetActive(true);
        savedColorin = unit;
        flag.color = unit.myColor;
        if (newmanager) manageSliders = newmanager;
    }

    public void choseColor()
    {
        if (manageSliders) manageSliders.ChoseColorForSlot(savedColorin);
    }


}
