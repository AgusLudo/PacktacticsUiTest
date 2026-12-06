using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class MarketSlot : MonoBehaviour
{
    public System.Action RefreshOffer;
    public CurrentCard card;
    public TextMeshProUGUI cardNameSlot;
    public Button button;
    public TextMeshProUGUI buttonText;
    public Image icon;
    public CardManager cardManager;
    public bool enable = true;
    public GameObject soldMesage;
    public Image background;
    //public TileManager manager;
    public Color FailColor;

    public Color DefaultColor;

    public void Start()
    {
        //CheckManager();
    }

    public void UpdateCard(CurrentCard newCard, Color rarity)
    {
        enable = true;
        card = newCard;
        cardNameSlot.text = newCard.card.cardName;
        buttonText.text = $"{newCard.price}";
        icon.sprite = newCard.cardSprite;
        soldMesage.SetActive(!enable);
        background.color = rarity;
        UpdateButtons();
    }


    public void BuyCard()
    {
        if(CanBuy(card)){
            if (cardManager == null) cardManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
            if (cardManager != null)
            {
                if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn))
                {
                    if(RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < card.price){
                        if(buttonText) buttonText.color = FailColor;
                        return;
                    }
                    cardManager.AddCard(card.card, TileManager.instance.currentTurn);
                    TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, -card.price);
                }
            }
            enable = false;
            soldMesage.SetActive(!enable);
            UpdateButtons();
        }else if(card.card){
            if(RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < card.price){
                CoinDanger();
            }
        }
        

    }


    public bool CanBuy(CurrentCard newCard)
    {
        //CheckManager();
        if (TileManager.instance)
        {
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn))
            {
                return (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myCards.Where(slot => slot != null).Count() < RecursosPersistentes.instancia.mercados && RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= newCard.price && enable);
            }
            else { return false; };
        }
        
        return false;
    }

    public bool BuyedCard(){
        if (TileManager.instance)
        {
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn))
            {
                return (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myCards.Where(slot => slot != null).Count() < RecursosPersistentes.instancia.mercados && enable);
            }
            else { return false; };
        }
        
        return false;
    }

    public void UpdateButtons()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn))
            {
                if(RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < card.price){
                    if(buttonText) buttonText.color = FailColor;
                }else{
                    if(buttonText) buttonText.color = DefaultColor;
                }
            }
        button.interactable = BuyedCard();
        RefreshOffer?.Invoke();
    }

    public void CoinDanger(){
        if ((RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].isPlayer)){
            PointDisplayManager x = FindObjectOfType<PointDisplayManager>();
            if(x){
                x.Danger(TileManager.instance.currentTurn);
            }
        }
    }
}
