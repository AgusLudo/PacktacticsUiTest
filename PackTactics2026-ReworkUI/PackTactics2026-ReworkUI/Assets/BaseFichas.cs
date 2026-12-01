using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BaseFichas : MonoBehaviour
{
    public Image displayLife;
    public Renderer ColorTeam;
    public GameObject particulaEnergia;
    public Transform targetPositionForUnit;
    public MiniDisplayerManager myBars;

    public void UpdateLife(int ActualLife, int MaxLife)
    {
        displayLife.fillAmount = (float)ActualLife/ (float)MaxLife;
    }

    public void UpdateTeam(Colorin newColor)
    {
        ColorTeam.material.color = newColor.myColor;
        displayLife.color = newColor.myColor;
    }

    public void ActiveHaveStamina(bool activate)
    {
        if (particulaEnergia)
        {
            particulaEnergia.SetActive(activate);
        }
    }

    public void EnableDisableBars(bool x)
    {
        if (myBars) myBars.gameObject.SetActive(x);
    }
}
