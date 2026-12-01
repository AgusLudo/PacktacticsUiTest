using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Faction", menuName = "Fichas/KingDoms")]
public class Kingdoms : ScriptableObject
{
    public Sprite factionIcon;
    public string factionName;
    public Pull factionCards;
    public TiposFichas factionUnit;
    public EventRater[] factionEvents;
}
