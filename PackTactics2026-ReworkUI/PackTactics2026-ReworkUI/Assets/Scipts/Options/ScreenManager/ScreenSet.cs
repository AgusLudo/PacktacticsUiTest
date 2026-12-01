using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenSet : MonoBehaviour, IScreen
{
    public ScreenSet screenNext;

    public void BTN_Close()
    {
        ScreenManager.Instance.Pop();
    }

    public void BTN_Active()
    {
        if(screenNext != null)
            ScreenManager.Instance.ActiveScreen(screenNext);
    }


    public void Activate()
    {
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public void Free()
    {
        Destroy(gameObject);
    }



    #region
    /* 
    Button[] _buttons;

    private void Awake()
    {
        _buttons = GetComponentsInChildren<Button>();

        foreach (var b in _buttons)
        {
            b.interactable = false;
        }
    }

    public void BTN_Back()
    {
        ScreenManager.Instance.Pop();
    }

    public void Activate()
    {
        foreach (var b in _buttons)
        {
            b.interactable = true;
        }
    }

    public void Deactivate()
    {
        foreach (var b in _buttons)
        {
            b.interactable = false;
        }
    }

    public void Free()
    {
        Destroy(gameObject);
    }
    */
    #endregion
}
