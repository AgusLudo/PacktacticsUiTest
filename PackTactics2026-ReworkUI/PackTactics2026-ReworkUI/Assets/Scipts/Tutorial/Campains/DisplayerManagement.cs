using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayerManagement : MonoBehaviour
{
    public GameObject[] campanas;

    public void Awake()
    {
        CloseAll();
    }

    public void CloseAll()
    {
        foreach (GameObject c in campanas)
        {
            if (c) c.SetActive(false);
        }
    }

    public void Chose(int i)
    {
        CloseAll();
        if(i >= 0 && i< campanas.Length)
        {
            if (campanas[i]) campanas[i].SetActive(true);
        }
    }
}
