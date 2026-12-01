using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

[Serializable]
public struct CardData
{

}

public class Card : MonoBehaviour
{
    public Image myImage;
    public Button myButon;
    public CardManager myManager;
    public string cardName;
    public Sprite myIcon;
    public bool canDischard;

    public AudioManager audioManager;

    public Exceptions myExceptions;

    public LenguageTexts[] cardDesciption;


    public LenguageTexts[] cardTranslatedNames;

    public LenguageTexts[] warningMesage;

    public LenguageTexts[] cantUseMesage;

    public LenguageTexts[] ReturnName()
    {

    return cardTranslatedNames;
    }

    public void Action()
    {
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null) if(RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn)) if(RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].isPlayer) if(!myManager.isPlayingCard)
        {
                if (myImage.gameObject.activeSelf)
                {
                    ActivateCheck();
                    /*if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
                    if (myManager != null) myManager.RemoveCard(this);*/
                    TileManager.instance.canInteract = false;
                }
                else
                {
                    if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
                    if (myManager != null) myManager.ResetAnoters();
                    //TileManager.instance.canInteract = false;
                    ActiveAction();
                }
        }
        
    }

    public virtual void PlayAction(HexTyle hex)
    {
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null)
        {
            myManager.isPlayingCard = false;
            myManager.RemoveCard(this, TileManager.instance.currentTurn);
        }

        TileManager.instance.canInteract = true;
    }

    public void ActivateCheck()
    {
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null)
        {
            myManager.SendCheck(this);

        }
        
    }

    public void publicAnimation(AnimationStep[] steps)
    {
        if (gameObject.activeSelf)
        {
            StartCoroutine(AnimationCoorrutine(steps));
        }
    }

    public IEnumerator AnimationCoorrutine(AnimationStep[] steps)
    {
        if (steps.Length > 0)
        {
            transform.position = steps[0].position;
        }
        foreach (AnimationStep s in steps)
        {
            Vector3 startingPosition = transform.position;
            Quaternion startingRotation = transform.rotation;
            if (s.haveSound)
            {
                if (s.canUseSpecialSound)
                {
                    PlaySound(s.sound);
                }
                else
                {
                    PlaySound(s.sound);
                }
            }
            float aLapsOfTime = 0;
            while (aLapsOfTime < s.duration)
            {
                transform.position = Vector3.Lerp(startingPosition, s.position, aLapsOfTime / s.duration);
                transform.rotation = Quaternion.Lerp(startingRotation, s.rotation, aLapsOfTime / s.duration);
                aLapsOfTime += Time.deltaTime;
                yield return null;
            }

        }
        
    }

    public void PlaySound(string soundName)
    {
        if (audioManager == null) audioManager = FindObjectOfType<AudioManager>().GetComponent<AudioManager>();
        if (audioManager != null) audioManager.Play(soundName);
    }



    public void ActiveAction()
    {
        myImage.gameObject.SetActive(true);
    }

    public void DisableAction()
    {
        //myImage.gameObject.SetActive(false);
    }

    public virtual LenguageTexts[] GetDescription()
    {
        return cardDesciption;
    }

    public virtual bool CanUse()
    {
        return true;
    }

    public virtual bool Warning()
    {
        return false;
    }

    public virtual LenguageTexts[] CantUseMesage()
    {
        return cantUseMesage;
    }

    public virtual LenguageTexts[] WarningMesage()
    {
        return warningMesage;
    }

    public virtual void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null)
        {
            myManager.isPlayingCard = false;
            myManager.RemoveCard(this, TileManager.instance.currentTurn);
        }
    }

    public virtual bool IACheck()
    {
        if (!myManager) myManager = FindObjectOfType<CardManager>()?.GetComponent<CardManager>();
        if (myManager)
        {
            return (CanUse());
        }
        else
        {
            return false;
        }
            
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
