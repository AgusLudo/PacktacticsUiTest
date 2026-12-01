using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LookyCards : Card
{
    public int cardsAmount;
    public int cost;
    public Card[] cards;

    public LenguageTexts[] alternativeMesage;


    public override void PlayAction(HexTyle hex)
    {
        if (!myManager) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager)
        {

            cards = cards.Where(x => x).ToArray();

            if (cards.Any())
            {
                for (int i = 0; i <cardsAmount; i++)
                {
                    myManager.AddCard(cards[Random.Range(0, cards.Length)], TileManager.instance.currentTurn);
                }
            }
            TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, -cost);
            myManager.isPlayingCard = false;
            myManager.RemoveCard(this, TileManager.instance.currentTurn);
        }

        TileManager.instance.canInteract = true;
    }

    public override LenguageTexts[] GetDescription()
    {
        //string message = $"Otorga";
        //if (cardsAmount > 1)
        //{
        //    message = $"{message} <b>{cardsAmount} cartas aleatorias</b>.";
        //}
        //else
        //{
        //    message = $"{message} <b>{cardsAmount} carta aleatoria</b>.";
        //}
        return FilterText();
    }

    //"Consume <b><color=yellow>-cost- moneda</color></b> para conseguir <b> -cards- cartas aleatorias</b>."

    //"Spend <b><color=yellow>-cost- coin</color></b> to get <b> -cards- random cards </b>."

    public LenguageTexts[] FilterText()
    {
        LenguageTexts[] asister = new LenguageTexts[cardDesciption.Length];
        for (int i = 0; i < cardDesciption.Length; i++)
        {
            asister[i] = cardDesciption[i];
            asister[i].description = asister[i].description.Replace("-cost-", $"{cost}");
            asister[i].description = asister[i].description.Replace("-cards-", $"{cardsAmount}");
        }
        return asister;
    }

    public override bool CanUse()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost)CoinDanger();
        if (RecursosPersistentes.instancia) if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn)) if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myCards.Where(slot => slot).Count() < RecursosPersistentes.instancia.mercados)
                {
                    return (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= cost);
                }
        return false;
    }

    public override bool Warning()
    {
        return (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myCards.Where(slot => slot).Count() + cardsAmount  > RecursosPersistentes.instancia.mercados);
    }

    public override void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        PlayAction(null);
    }

    public override LenguageTexts[] CantUseMesage()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= cost) return cantUseMesage;
        return alternativeMesage;
    }

    
}
