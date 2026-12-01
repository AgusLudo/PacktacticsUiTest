using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="tilegen/GenerationSeting")]
public class HexGenerationSetings : ScriptableObject
{
    public enum TileTipe
    {   
        standar,
        water,
        tallGrass,
        corpose

    }

    public GameObject standar;
    public GameObject water;
    public GameObject tallGrass;
    public GameObject corpose;

    public GameObject GetTile(TileTipe tileTipe)
    {
        switch (tileTipe)
        {
            case TileTipe.standar:
                return standar;
            case TileTipe.water:
                return water;
            case TileTipe.tallGrass:
                return tallGrass;
            case TileTipe.corpose:
                return corpose;
        }
        return null;
    }
}
