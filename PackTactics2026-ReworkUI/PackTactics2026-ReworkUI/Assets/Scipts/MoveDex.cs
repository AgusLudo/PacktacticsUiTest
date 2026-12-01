using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MoveDex", menuName = "ScriptableObject/MoveDex")]
public class MoveDex : ScriptableObject
{
    public List<Tecnica> monsterDex;
}
