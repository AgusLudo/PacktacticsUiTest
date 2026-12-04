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

    private Image backdrop;

    private void OnEnable()
    {
        if (!backdrop)
        {
            var layer = new GameObject("Fondo de carta", typeof(RectTransform), typeof(Image));
            layer.layer = gameObject.layer;
            backdrop = layer.GetComponent<Image>();
            backdrop.color = new Color(0f, 0f, 0f, 0.65f);
            var rect = backdrop.rectTransform;
            rect.SetParent(transform.parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
        backdrop.gameObject.SetActive(true);
        backdrop.transform.SetAsLastSibling();
        transform.SetAsLastSibling();
    }

    private void OnDisable()
    {
        if (backdrop) backdrop.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (backdrop) Destroy(backdrop.gameObject);
    }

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
