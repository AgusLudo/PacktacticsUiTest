using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct CurrentCard
{
    public Card card;
    public int price;
    public Sprite cardSprite;
}

[CreateAssetMenu(fileName = "CardPull", menuName = "Card/CardPull")]
public class CardPull : ScriptableObject
{
    public CurrentCard[] cards;
}
