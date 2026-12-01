using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PartialColorScript : MonoBehaviour
{
    public Color[] newColor;
    public UnitColorManager defauldUpdatedMaterial;
    void Start()
    {
        if (newColor.Length > 0)
        {
            if (!defauldUpdatedMaterial) defauldUpdatedMaterial = GetComponent<UnitColorManager>();
            if (defauldUpdatedMaterial) defauldUpdatedMaterial.UpdateMaterialColor(newColor[Random.Range(0, newColor.Length)]);
        }
        
    }

}
