using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveCard : GetCatchedAction
{
    public CardManager cardManager;
    public Card myCard;
    override public bool Ejecutar(HexTyle my)
    {
        if (myCard != null)
        {
            if (cardManager == null) cardManager = FindObjectOfType<CardManager>()?.GetComponent<CardManager>();
            if (cardManager != null)
            {
                if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn))
                {
                    cardManager.AddCard(myCard, TileManager.instance.currentTurn);
                    return destoyOnExecute;
                }
            }
        }
        
        //Cambio(my);
        return true;


    }

    override public string ReturnText()
    {
        if (myCard != null)
        {
            return $"Otorga la carta <b>{myCard.cardName}</b> al ser capturado";
        }
        return $"No se ha cargado una carta";
    }
}
