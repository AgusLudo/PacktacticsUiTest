using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FlagSistem : MonoBehaviour
{
    public Image flag;
    public Image icon;

    public bool UpdateFlag(Sprite newFlag, Sprite newIcon)
    {
        
        if (flag && newFlag)
        {
            //Debug.Log("CargandoIcono");
            flag.gameObject.SetActive(true);
            flag.sprite = newFlag;
            if (icon && newIcon)
            {
                //Debug.Log("CargandoIcono2");
                icon.gameObject.SetActive(true);
                icon.sprite = newIcon;
            }else if(icon)
            {
                icon.gameObject.SetActive(false);
            }

        }else if (flag)
        {
            flag.gameObject.SetActive(false);
        }
        return (flag && newFlag);
    }
}
