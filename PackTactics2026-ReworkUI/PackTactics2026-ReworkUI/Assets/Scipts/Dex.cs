using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]
public struct Skins
{
    public AnimationManageSistem[] AnimationManageSistem;
}

[Serializable]
public struct UnitDex
{
    public TiposFichas unit;
    public Skins[] mySkins;
}

[CreateAssetMenu(fileName = "Dex", menuName = "Dex/GeneralDex")]
public class Dex : ScriptableObject
{
    public UnitDex[] unitDex;
    public Colorin[] colorsDex;
    public Sprite[] flagsDex;
    public Kingdoms[] factionsDex;
    public GameEvents[] eventsDex;
    public MakeNatureObstacles[] decorationsDex;
    public Tile[] tileDex;

    public int ReturnUnitID(TiposFichas f)
    {
        if(f)for (int i = 0; i < unitDex.Length; i++)
        {
            if(f == unitDex[i].unit)
                {
                    return i;
                }
            }

        return -1;
    }
}
