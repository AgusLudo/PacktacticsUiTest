using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;

public class CheckSkillSistem : MonoBehaviour
{

    public CardManager cardManager;
    public Card currentCard;
    public Image displayImage;
    public GenelarTextTranslader cardName;
    public GenelarTextTranslader cardDescriotion;
    public GameObject warning;
    public GenelarTextTranslader warningMesage;
    public Button aceptButton;
    public Button dischardButon;

    public void LoadData(Card card)
    {
        if (card != null)
        {
            this.gameObject.SetActive(true);
            TileManager.instance.canInteract = false;
            TileManager.instance.UnSelectUnit(null);
            currentCard = card;
            cardName.LoadOptions(card.ReturnName(), card.cardName);
            cardDescriotion.LoadOptions(card.GetDescription(), "");
            displayImage.sprite = card.myIcon;
            WarnMesage(card);
            dischardButon.interactable = card.canDischard;
        }
        
    }

    public void WarnMesage(Card card)
    {
        aceptButton.interactable = card.CanUse();
        warning.SetActive(false);
        if (card.Warning())
        {
            warning.SetActive(true);
            if(warningMesage) warningMesage.LoadOptions(card.WarningMesage(), "");
        }
        if (!card.CanUse())
        {
            warning.SetActive(true);
            if (warningMesage) warningMesage.LoadOptions(card.CantUseMesage(), "");
        }
    }

    public void DestroyCard()
    {
        if (currentCard != null)
        {
            if (cardManager == null) cardManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
            if (cardManager != null) cardManager.RemoveCard(currentCard, TileManager.instance.currentTurn);
            TileManager.instance.canInteract = true;
            this.gameObject.SetActive(false);
        } 
    }

    public void CancelAction()
    {
        TileManager.instance.canInteract = true;
        this.gameObject.SetActive(false);
    }

    public void AceptAction()
    {
        this.gameObject.SetActive(false);
        if (cardManager == null) cardManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (cardManager != null) 
        {
            
            cardManager.isPlayingCard = true;
            TileManager.instance.canInteract = false;
            TileManager.instance.currentCard = currentCard;
            currentCard.PlayAction(null);
        }
        
    }

    public void DischardAction()
    {

    }
}
