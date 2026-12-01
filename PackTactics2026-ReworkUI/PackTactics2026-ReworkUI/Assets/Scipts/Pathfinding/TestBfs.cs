using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestBfs : MonoBehaviour
{

    public static TestBfs instance;
    Pathfinding _pf = new Pathfinding();

    public HexTyle _startingHex;


    void Start()
    {
        instance = this;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            if(_startingHex != null) _pf.CheckTilesWithBFS(_startingHex, 30);
        }
    }

    public void ChangeObjectColor(GameObject obj, Color color)
    {
        obj.GetComponentInChildren<Renderer>().material.color = color;
    }

}
