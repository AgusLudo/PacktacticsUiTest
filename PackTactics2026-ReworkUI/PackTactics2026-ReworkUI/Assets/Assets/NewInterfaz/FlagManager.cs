using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagManager : MonoBehaviour
{
    public FlagSistem[] teamFlags;
    
    public FlagSistem littleFlag;

    public void UpdatePointsFlag(int ID, Sprite generalFlag, Sprite iconFlag)
    {
        if (teamFlags.Length >= ID)
        {
            if (teamFlags[ID - 1])
            {
                teamFlags[ID - 1].gameObject.SetActive(true);
                teamFlags[ID - 1].UpdateFlag(generalFlag, iconFlag);
            }

        }
    }

    

    public void LittleFlag(Sprite generalFlag, Sprite iconFlag)
    {
        if (littleFlag)
        {
            littleFlag.gameObject.SetActive(true);
            littleFlag.UpdateFlag(generalFlag, iconFlag);
        }
    }
}
