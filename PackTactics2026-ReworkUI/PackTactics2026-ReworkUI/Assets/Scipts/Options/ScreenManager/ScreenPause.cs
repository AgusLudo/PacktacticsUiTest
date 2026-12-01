using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenPause : MonoBehaviour, IScreen
{

    Button[] _buttons;

    private void Awake()
    {
        _buttons = GetComponentsInChildren<Button>();

        foreach (var b in _buttons)
        {
            b.interactable = false;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            BTN_Back();
        }

    }

    public void BTN_Options()
    {
        ScreenManager.Instance.Push("Options Canvas");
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
}
