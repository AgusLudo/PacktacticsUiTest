using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Condition
{
    KillTHemAll
}
public abstract class WinCondition : MonoBehaviour
{
    abstract public int CheckWinCondition(Condition checkCondition);

    public void RemoveThis()
    {
        Destroy(this);
    }
}
