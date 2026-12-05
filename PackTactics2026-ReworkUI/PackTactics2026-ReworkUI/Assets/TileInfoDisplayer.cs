using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class TileInfoDisplayer : MonoBehaviour
{
    public Image imagen;
    public FlagSistem team;
    public Button catchedAction;
    public Image cardIcon;
    public GenelarTextTranslader nombre;
    public GenelarTextTranslader description;

    public GameObject DescriptionContainer;

    public GenelarTextTranslader cardDescription;

    public FillDescriptionsPull descriptions;

    [SerializeField] private RectTransform effectsPanel;
    [SerializeField] private Image arrow;
    [SerializeField] private Sprite openArrow;
    [SerializeField] private Sprite closeArrow;
    [SerializeField] private Sprite blueBanner;
    private bool expanded;
    private int visibleEffects;

    private void Awake()
    {
        if (!effectsPanel) return;
        var root = (RectTransform)transform;
        root.anchorMin = root.anchorMax = new Vector2(1, 0);
        root.pivot = new Vector2(.5f, .5f);
        root.sizeDelta = new Vector2(315, 130);
        root.anchoredPosition = new Vector2(-168, 76);
        var flagRect = (RectTransform)team.transform;
        flagRect.anchorMin = flagRect.anchorMax = new Vector2(.5f, .5f);
        flagRect.anchoredPosition = new Vector2(121, 41);
        flagRect.sizeDelta = new Vector2(42, 60);
        foreach (var graphic in team.GetComponentsInChildren<Graphic>(true))
            graphic.raycastTarget = false;
        RefreshPanel();
    }

    public void ToggleEffects()
    {
        if (!effectsPanel || visibleEffects == 0) return;
        expanded = !expanded;
        RefreshPanel();
    }

    private void RefreshPanel()
    {
        if (!effectsPanel) return;
        bool open = expanded && visibleEffects > 0;
        arrow.gameObject.SetActive(visibleEffects > 0);
        arrow.sprite = open ? closeArrow : openArrow;
        int rows = Mathf.Clamp(visibleEffects, 1, 3);
        float height = 130 + (rows - 1) * 104;
        effectsPanel.sizeDelta = new Vector2(389, height);
        effectsPanel.anchoredPosition = new Vector2(-349, (height - 130) / 2);
        var scroll = effectsPanel.GetComponentInChildren<ScrollRect>(true);
        if (scroll) {
            ((RectTransform)scroll.transform).sizeDelta = new Vector2(352, height - 26);
            scroll.verticalNormalizedPosition = 1;
        }
        effectsPanel.gameObject.SetActive(open);
    }

    public void GetCalled(HexTyle myHex)
    {
        if (myHex)
        {
            this.gameObject.SetActive(true);
            //description.LoadOptions(myHex.tile.GetMyDescription(), "") = myHex.tile.GetMyDescription();
            var effects = myHex.tile.GetMyDescription() ?? new Efects[0];
            descriptions.LoadPull(effects);
            visibleEffects = effects.Count(effect => effect.myEfects != null && effect.myEfects.Length > 0);
            RefreshPanel();
            nombre.LoadOptions(myHex.tile.ReturnName(), myHex.tile.tileName);
            //Debug.Log("Alert");
            imagen.sprite = myHex.tile.myIcon;
            if (myHex.ownewr == 0)
            {
                team.gameObject.SetActive(false);
            }
            else
            {
                team.gameObject.SetActive(true);
                var owner = RecursosPersistentes.instancia.coloresEquipos[myHex.ownewr];
                bool isBlue = owner.myColor.b > owner.myColor.r && owner.myColor.b > owner.myColor.g;
                team.UpdateFlag(isBlue && blueBanner && owner.bandera ? blueBanner : owner.bandera, owner.factionIcon);
            }

            if (catchedAction) if(cardIcon)
            {
                GetCatchedAction asister = null;
                var step1 = myHex.accionesCaptura.Where(slot => slot != null);
                if (step1.Any())
                {
                    var step2 = step1.Where(slot => slot.myActions.Where(current => current != null).Any()).FirstOrDefault();
                    if (step2)
                    {
                        asister = step2.myActions.Where(current => current != null).Where(current => current.icon).FirstOrDefault();
                    }
                }


                if (asister)
                {
                    catchedAction.gameObject.SetActive(true);
                    cardIcon.sprite = asister.ReturnSprite();
                    if(DescriptionContainer & cardDescription){
                            LenguageTexts[] cards = GetCardDescription(asister);
                        if(cards.Length <= 0){
                            DescriptionContainer.SetActive(false);
                            cardDescription.LoadOptions(cards, "");
                        }else{
                            //DescriptionContainer.SetActive(true);
                            cardDescription.LoadOptions(cards, "");
                        }
                    }
                }
                else
                {
                    catchedAction.gameObject.SetActive(false);
                    if(DescriptionContainer)DescriptionContainer.SetActive(false);
                }
            }
            
        }
        else
        {
            expanded = false;
            this.gameObject.SetActive(false);
        }
    }

    public LenguageTexts[] GetCardDescription(GetCatchedAction cardGiver){
        if (cardGiver.GetComponent<GiveCard>()){
            return cardGiver.GetComponent<GiveCard>().myCard.GetDescription();
        }
        return new LenguageTexts[0];

    }

    public void ActivateInfoCard(){
        if(cardDescription & DescriptionContainer){
            if(cardDescription.options.Length > 0){
                DescriptionContainer.SetActive(!DescriptionContainer.activeSelf);
            }
        }
    }


}
