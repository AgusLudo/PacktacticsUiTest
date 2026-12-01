using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PriorityQueue<T>
{
    // Para utilizar esto necesita un script como Node o lo que vayas a usar ej: new PriorityQueue<Node>();
    private Dictionary<T, float> _allElems = new Dictionary<T, float>();

    public int Count { get { return _allElems.Count; } }


    public void Put(T key, float value)
    {
        if (_allElems.ContainsKey(key))
            _allElems[key] = value;
        else
            _allElems.Add(key, value);
    }

    public T Get()
    {
        T node = default(T);
        foreach (var item in _allElems)
        {
            if (node == null)
                node = item.Key;
            if (item.Value < _allElems[node])
                node = item.Key;
        }
        _allElems.Remove(node);

        return node;
    }


    public void Enqueue(T elem, float cost)
    {
        if (!_allElems.ContainsKey(elem)) _allElems.Add(elem, cost);
        else _allElems[elem] = cost;
    }

    public T Dequeue()
    {
        T min = default;
        float currentValue = Mathf.Infinity;

        foreach (var item in _allElems)
        {
            if (item.Value < currentValue)
            {
                min = item.Key;
                currentValue = item.Value;
            }
        }
        _allElems.Remove(min);
        return min;
    }
}
