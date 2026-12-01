using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagManager : MonoBehaviour
{
    [SerializeField] private Sprite blueFlag, redFlag, blueBanner, redBanner;
    public FlagSistem[] teamFlags;
    
    public FlagSistem littleFlag;

    public void UpdatePointsFlag(int ID, Sprite generalFlag, Sprite iconFlag)
    {
        if (teamFlags.Length >= ID)
        {
            if (teamFlags[ID - 1])
            {
                teamFlags[ID - 1].gameObject.SetActive(true);
                Sprite fabric = generalFlag;
                if (blueBanner && generalFlag == blueFlag) fabric = blueBanner;
                if (redBanner && generalFlag == redFlag) fabric = redBanner;
                teamFlags[ID - 1].UpdateFlag(fabric, iconFlag);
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
