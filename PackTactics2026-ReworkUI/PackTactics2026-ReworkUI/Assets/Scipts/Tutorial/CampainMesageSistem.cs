using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CampainMesageSistem : MonoBehaviour
{

    public List<CampainMesage> mesages;
    public TextMeshProUGUI speakerName;
    public GenelarTextTranslader sentence;
    public Image speakerImage;
    public Image listenerImage;

    public Image speakerImageCountainer;
    public Image listenerImageCountainer;

    public TutorialScriptManage manager;


    public void resiveMesage(List<CampainMesage> newMesage)
    {
        this.gameObject.SetActive(true);
        mesages = newMesage;
        if(mesages.Count > 0)
        {
            LoadMesage(mesages[0]);
        }
        else
        {
            CheckRetourn();
            this.gameObject.SetActive(false);
            
        }
    }

    public void LoadMesage(CampainMesage showMesage)
    {
        if (speakerImageCountainer) { speakerImageCountainer.gameObject.SetActive(false); }
        if (listenerImageCountainer) { listenerImageCountainer.gameObject.SetActive(false); }
        if (speakerName) { speakerName.gameObject.SetActive(true); speakerName.text = showMesage.speaker; } else { speakerName.gameObject.SetActive(false); }
        if (sentence) { sentence.gameObject.SetActive(true); sentence.LoadOptions(showMesage.translatedMesage, showMesage.mesage); } else { sentence.gameObject.SetActive(false); }
        if (speakerImage && showMesage.imageLeft) { speakerImage.gameObject.SetActive(true); speakerImage.sprite = showMesage.imageLeft; if (speakerImageCountainer) { speakerImageCountainer.gameObject.SetActive(true); } } else { speakerImage.gameObject.SetActive(false); }
        if (listenerImage && showMesage.imageRigth) { listenerImage.gameObject.SetActive(true); listenerImage.sprite = showMesage.imageRigth; if (listenerImageCountainer) { listenerImageCountainer.gameObject.SetActive(true); } } else { listenerImage.gameObject.SetActive(false); }
    }

    public void NextMesage()
    {
        this.gameObject.SetActive(true);
        if (mesages.Count > 0) mesages.RemoveAt(0);
        if (mesages.Count > 0)
        {
            LoadMesage(mesages[0]);
        }
        else
        {
            CheckRetourn();
            this.gameObject.SetActive(false);
            if (manager) if (manager.currentStep)
                {
                    (TutorialStep newStep, bool win, bool cover, bool archivedCondition) = manager.currentStep.EvaluateTransition(manager);
                    if (archivedCondition) manager.EndTurn();
                } 
        }
    }

    public void CheckRetourn()
    {
        if (!manager) manager = FindObjectOfType<TutorialScriptManage>();
        if (!manager)
        {
            RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
        }
        else
        {
            if (manager.weFail) RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
        }
    }
}
