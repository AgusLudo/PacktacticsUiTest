using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseGameOption : MonoBehaviour
{
    public void CloseGame()
    {
        Application.Quit();
    }

    public void AutoActive()
    {
        this.gameObject.SetActive(!this.gameObject.activeSelf);
    }
}
