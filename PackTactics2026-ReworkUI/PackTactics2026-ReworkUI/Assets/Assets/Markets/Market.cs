using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[System.Serializable]
public struct Pull
{
    public CardPull pull;
    public int priority;
    public Color pullColor;
}

public class Market : MonoBehaviour
{
    public MarketSlot[] slots;
    public Pull[] pulls;
    public CurrentCard defaultCard;

    public void Start()
    {
        ClearBadPulls();
    }

    public void ActivateMarket()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }

    public void ClearBadPulls()
    {
        Pull[] asisterPull;

        asisterPull = pulls.Where(x => x.pull.cards.Where(y => y.card).Any()).ToArray();
        pulls = asisterPull;
    }

    public void UpdateMarkets()
    {
        if (pulls.Any())
        {
            foreach(MarketSlot market in slots)
            {
                (CurrentCard ca, Color co) = SelectPull();
                market.UpdateCard(ca, co);
            }
        }
    }

    public (CurrentCard, Color) SelectPull()
    {
        int asist = 0;
        List<Pull> asistedPull = pulls.ToList();
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myKingdom.factionCards.pull)
        {
            asistedPull.Add(RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myKingdom.factionCards);
        }
        


        foreach (Pull p in asistedPull)
        {
            if (p.priority < 1)
            {
                asist += 1;
            }
            else
            {
                asist += p.priority;
            }
        }
        int randomValue = Random.Range(0, asist + 1);
        foreach(Pull p in asistedPull)
        {
            if (p.priority < 1)
            {
                randomValue -= 1;
            }
            else
            {
                randomValue -= p.priority;
            }
            if (randomValue <= 0)
            {
                return (SelectCard(p.pull), p.pullColor);
            }
        }
        return (defaultCard, Color.white) ;
    }

    public CurrentCard SelectCard(CardPull p)
    {
        CurrentCard[] filteredPull = p.cards;
        int asist = 0;
        foreach (CurrentCard c in filteredPull)
        {
            asist += 1;

        }
        int randomValue = Random.Range(0, asist + 1);
        foreach (CurrentCard c in filteredPull)
        {
            randomValue -= 1;
            if (randomValue <= 0)
            {
                return c;
            }
        }
        return defaultCard;
    }

    public CurrentCard[] FilterCards(CurrentCard[] origin)
    {
        return origin.Where(x => x.card).ToArray();
    }

    public void UpdateCanBuy()
    {
        if (pulls.Any())
        {
            foreach (MarketSlot market in slots)
            {
                market.UpdateButtons();
            }
        }
    }

    public void UpdateSpecificCards(SpecialTutorialCardMarket[] treeSteps)
    {
        for (int i = 0; i  < slots.Length; i++)
        {
            if (slots[i])
            {
                if (treeSteps.Length > i)
                {
                    if (treeSteps[i].card.card)
                    {
                        slots[i].UpdateCard(treeSteps[i].card, treeSteps[i].pullColor);
                        slots[i].enable = treeSteps[i].avail;
                        slots[i].soldMesage.SetActive(!slots[i].enable);
                        slots[i].UpdateButtons();
                    }
                    else
                    {
                        slots[i].UpdateCard(defaultCard, Color.white);
                        slots[i].enable = false;
                        slots[i].soldMesage.SetActive(!slots[i].enable);
                        slots[i].UpdateButtons();
                    }
                }
                else
                {
                    slots[i].UpdateCard(defaultCard, Color.white);
                    slots[i].enable = false;
                    slots[i].soldMesage.SetActive(!slots[i].enable);
                    slots[i].UpdateButtons();
                }
            }
        }
    }
}
