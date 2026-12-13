using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public struct ChalengeShowerWinScreen
{
    public Image imagen;
    public GenelarTextTranslader descripcion;
}

public class ScreenCover : MonoBehaviour
{

    public GameObject victory;
    public GameObject lose;
    public Button nextButton;
    public Button resetButton;
    public TutorialScriptManage manager;
    [SerializeField] Image _progressBar;
    [SerializeField] GameObject _progressBarContainer;
    public ChalengeShowerWinScreen[] Stars;

    public void LoadScreen(bool winer, bool haveNext, TutorialScriptManage manag, TutorialStep step)
    {
        this.gameObject.SetActive(true);
        manager = manag;
        if(victory)victory.SetActive(winer);
        if (lose) lose.SetActive(!winer);
        ChangeStars(manag, winer, step);
        if (_progressBar) _progressBar.color = UnitMenuUI.Gold;
        if (manag) CampaignUI.Results(this, winer, haveNext, _progressBarContainer);
        if (haveNext)
        {
            if (nextButton)
            {
                nextButton.gameObject.SetActive(winer);
            }
            if (resetButton)
            {
                resetButton.gameObject.SetActive(!winer);
            }
        }
        else
        {
            if (nextButton)
            {
                nextButton.gameObject.SetActive(false);
            }
            if (resetButton)
            {
                resetButton.gameObject.SetActive(false);
            }
        }
        
    }

    public void CloseButonAction()
    {
        if (nextButton) nextButton.interactable = false;
        if (resetButton) resetButton.interactable = false;
        if (_progressBarContainer) _progressBarContainer.SetActive(true);
        StartCoroutine(AsyncCharge("ScenaMenuEntrada"));
        //RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
    }

    IEnumerator AsyncCharge(string scene)
    {
        {
            
            AsyncOperation _AsyncOperation = SceneManager.LoadSceneAsync(scene);


            while (!_AsyncOperation.isDone)
            {

                yield return null;
                if(_progressBar)_progressBar.fillAmount = _AsyncOperation.progress;

            }

        }
    }

    public void AbleDisableStars(bool x)
    {
       foreach (ChalengeShowerWinScreen c in Stars)
        {
            if (c.imagen) c.imagen.gameObject.SetActive(x);
            if (c.descripcion) c.descripcion.gameObject.SetActive(x);
        }
    }

    public void ShowData(int ID, LenguageTexts[] translated , string Mesage, bool show)
    {
        if (Stars.Length <= ID) return;
        if (Stars[ID].imagen) { Stars[ID].imagen.gameObject.SetActive(show); }
        if (Stars[ID].descripcion) { Stars[ID].descripcion.gameObject.SetActive(true); Stars[ID].descripcion.LoadOptions(translated, Mesage); }
    }

    public void ChangeStars(TutorialScriptManage manag, bool x, TutorialStep step)
    {
        AbleDisableStars(x);
        if (!x) return;
        if (!step) return;
        ShowData(0,new LenguageTexts[0], "", true);
        for (int i = 1; i < Stars.Length; i++)
        {
            (LenguageTexts[] asitentTranslate, string asistent, bool completed) = step.ReturnAStar(i - 1, manag);
            ShowData(i, asitentTranslate, asistent, completed);
        }
    }

    public void DoNextMision()
    {
        if (!manager) { RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
            return;
        }
        manager.weFail = false;
        this.gameObject.SetActive(false);
    }

}
