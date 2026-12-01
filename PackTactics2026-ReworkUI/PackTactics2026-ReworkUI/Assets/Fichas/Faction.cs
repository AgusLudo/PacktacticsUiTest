using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Faction", menuName = "Fichas/Faction")]
public class Faction : ScriptableObject
{
    public Sprite factionIcon;
    public string factionName;

    public LenguageTexts[] factionTranslatedName;

    public LenguageTexts[] ReturnName()
    {

        return factionTranslatedName;
    }
}
