using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitColorManager : MonoBehaviour
{
    public Renderer[] materials;

    public void UpdateMaterialColor(Color newColor)
    {
        foreach (Renderer current in materials)
        {
            if (current) current.material.color = newColor;
        }
    }

}
