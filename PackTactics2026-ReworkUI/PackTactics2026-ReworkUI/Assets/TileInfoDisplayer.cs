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

    // Start is called before the first frame update
    public void GetCalled(HexTyle myHex)
    {
        if (myHex)
        {
            this.gameObject.SetActive(true);
            //description.LoadOptions(myHex.tile.GetMyDescription(), "") = myHex.tile.GetMyDescription();
            descriptions.LoadPull(myHex.tile.GetMyDescription());
            nombre.LoadOptions(myHex.tile.ReturnName(), "");
            //Debug.Log("Alert");
            imagen.sprite = myHex.tile.myIcon;
            if (myHex.ownewr == 0)
            {
                team.gameObject.SetActive(false);
            }
            else
            {
                team.gameObject.SetActive(true);
                team.UpdateFlag(RecursosPersistentes.instancia.coloresEquipos[myHex.ownewr].bandera, RecursosPersistentes.instancia.coloresEquipos[myHex.ownewr].factionIcon);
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
