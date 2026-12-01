using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenGO : IScreen
{
    Dictionary<Behaviour, bool> _before;

    Transform _root;

    public ScreenGO(Transform root)
    {
        _before = new Dictionary<Behaviour, bool>();

        _root = root;
/*
        foreach (var renderer in _root.GetComponentsInChildren<Renderer>())
        {
            renderer.material.color = Color.blue;
        }
        */
    }

    public void Activate()
    {
        foreach (var keyValue in _before)
        {
            keyValue.Key.enabled = keyValue.Value;

            //keyValue.Key.gameObject.GetComponent<Renderer>().material.color = Color.blue;
        }

        _before.Clear();
    }

    public void Deactivate()
    {
        foreach (var behaviour in _root.GetComponentsInChildren<Behaviour>())
        {
            _before[behaviour] = behaviour.enabled;
            behaviour.enabled = false;

            //behaviour.GetComponent<Renderer>().material.color = Color.yellow;
        }
    }

    public void Free()
    {
        GameObject.Destroy(_root.gameObject);
    }
}
