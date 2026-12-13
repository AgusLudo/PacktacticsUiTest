using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShowImageScreen : MonoBehaviour
{

    public Image image;
    public Button close;
    public Button next;
    public Button before;
    public int Page = 0;
    internal TMP_Text pageIndicator;
    public GenelarTextTranslader texto;
    public GenelarTextTranslader title;
    public ShowerImage[] savedTutorial;

    public bool checkIneed()
    {
        return (texto && title && image && close && next && before);
    }

    public void DisableAll()
    {
        if (texto) texto.gameObject.SetActive(false);
        if (title) title.gameObject.SetActive(false);
        if (image) image.gameObject.SetActive(false);
        if (close) close.gameObject.SetActive(false);
        if (next) next.gameObject.SetActive(false);
        if (before) before.gameObject.SetActive(false);
    }

    public void CheckNextBefore()
    {
        next.gameObject.SetActive(savedTutorial.Length >= Page + 1);
        before.gameObject.SetActive(Page > 0);
    }

    public bool LoadTutorial(ShowerImage[] newTutorial, bool preOpen)
    {
        savedTutorial = newTutorial;
        if (checkIneed())
        {
            Page = 0;
            CheckNextBefore();
            ChangeSlot();
            if (!(savedTutorial.Length > 0)) DisableAll();
            close.gameObject.SetActive(savedTutorial.Length > 0);
            this.gameObject.SetActive(savedTutorial.Length > 0 && preOpen);
            
            return savedTutorial.Length > 0;
        }
        DisableAll();
        this.gameObject.SetActive(false);
        return false;
    }

    public void ChangeSlot()
    {
        ShowerImage chosed = SelectSlot(Page);
        
        LoadImage(chosed.image);
        LoadText(chosed.textTranslate, chosed.texto);
        LoadTitle(chosed.titleTranslate, chosed.title);
        if (pageIndicator) CampaignUI.GuidePage(this);
        CheckNextBefore();
    }

    public ShowerImage SelectSlot(int x)
    {
        if (x < savedTutorial.Length && x>= 0)
        {
            return savedTutorial[x];
        }
        return new ShowerImage();
    }

    public void LoadImage(Sprite s)
    {
        if (s)
        {
            image.gameObject.SetActive(true);
            image.sprite = s;
        }
        else
        {
            image.gameObject.SetActive(false);
        }
    }

    public void LoadText(LenguageTexts[] x, string s)
    {
        texto.gameObject.SetActive(true);
        texto.LoadOptions(x,s);
    }

    public void LoadTitle(LenguageTexts[] x, string s)
    {
        title.gameObject.SetActive(true);
        title.LoadOptions(x, s);
    }

    public void NextAction()
    {
        Page += 1;
        if (Page >= savedTutorial.Length) { Page -= 1; CloseButtonAction(); return; }
        ChangeSlot();
    }

    public void CloseButtonAction()
    {
        this.gameObject.SetActive(!gameObject.activeSelf);
    }

    public void BeforeAction()
    {
        Page -= 1;
        if (Page < 0) Page = 0;
        ChangeSlot();
    }

}
