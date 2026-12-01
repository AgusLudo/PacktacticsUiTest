using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public static ScreenManager Instance {get; private set; }

    Stack<IScreen> _screnStack;

    
    void Start()
    {
        Instance = this;

        _screnStack = new Stack<IScreen>();
    }


    public void ActiveScreen(IScreen screen)
    {
        screen.Activate();
        Push(screen);
    }

    public void Push(IScreen newScreen)
    {
        if(_screnStack.Count > 0)
        {
            _screnStack.Peek().Deactivate();
        }
        _screnStack.Push(newScreen);

        newScreen.Activate();

    }

    public void Push(string ScreenName)
    {
        var go = Instantiate(Resources.Load<GameObject>($"Screens/{ScreenName}"));
        Push(go.GetComponent<IScreen>());
    }

    public void Pop()
    {
        if (_screnStack.Count <= 1) return;

        _screnStack.Pop().Free();

        _screnStack.Peek().Activate();
    }
}
