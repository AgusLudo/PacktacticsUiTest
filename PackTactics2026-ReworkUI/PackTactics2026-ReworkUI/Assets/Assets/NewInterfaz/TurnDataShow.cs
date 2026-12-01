using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TurnDataShow : MonoBehaviour
{
    public FlagSistem flag;
    public TextMeshProUGUI teamName;

    public void UpdateFlag(Sprite generalFlag, Sprite iconFlag, string newName)
    {
        if (flag)
        {
            flag.UpdateFlag(generalFlag, iconFlag);
        }
        if (teamName)
        {
            teamName.text = newName;
        }

    }
}
