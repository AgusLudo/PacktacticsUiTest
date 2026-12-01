using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SkillBotonManager : MonoBehaviour
{

    //public Button[] skills;
    public TextMeshProUGUI[] skillsNames;
    public Image[] imagenes;
    public TextMeshProUGUI[] costo;

    public SkillBoton[] skills;

    public Button evolveButton;

    public int skillCount;

    public TileManager myManager;


    public void FeedBacker(int chosenSkill)
    {
        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i]) skills[i].SelectSkill(i == chosenSkill);
        }
    }

    public void ShowSkill(FichaEnMapa checkUser)
    {
        if(!myManager) myManager = TileManager.instance;
        if (!myManager) myManager = FindObjectOfType<TileManager>();
        skillCount = 0;
        if (checkUser && checkUser.CanActNow())
        {
            skillCount = checkUser.myStats.misHabilidades.Length;
            //Debug.Log("wassCalled");
            for (int slot = 0; slot < skills.Length; slot++)
            {
                checkIfHave(checkUser, slot);
            }
            ArrangeVisibleActions();
            EvolutionBotton(checkUser);
        }
    }

    private void ArrangeVisibleActions()
    {
        const float firstCenter = -916f;
        const float spacing = 138f;
        int visibleIndex = 0;
        for (int slot = skills.Length - 1; slot >= 0; slot--)
        {
            var action = skills[slot];
            if (!action || !action.gameObject.activeSelf) continue;
            var rect = (RectTransform)action.transform;
            rect.anchoredPosition = new Vector2(firstCenter + visibleIndex * spacing, rect.anchoredPosition.y);
            visibleIndex++;
        }
    }

    public void Update()
    {
        int slot = 0;
        if (!myManager) return; 
        foreach(KeyCode k in RecursosPersistentes.instancia.Controls.skillsButons)
        {
            if (Input.GetKeyDown(k))
            {
                int index = skillCount - slot - 1;
                if (index >= 0 && index < skills.Length && skills[index] && skills[index].gameObject.activeSelf)
                {
                    myManager.testSkill(index);
                    return;
                }
            }
            slot += 1;
        }
        
    }

    public void PlayButonFromKey()
    {

    }

    public void checkIfHave(FichaEnMapa usar, int slot)
    {
        
        if (usar.myStats.misHabilidades.Length > slot && slot >= 0)
        {
            if(slot < 0 || skills.Length <= slot) return;
            if (!skills[slot]) return;
            if (!usar.myStats.misHabilidades[slot]) { skills[slot].gameObject.SetActive(false); return; }
            skills[slot].gameObject.SetActive(true);
            skills[slot].thisButton.interactable = true;
            skills[slot].UpdateColor(usar.myStats.misHabilidades[slot].CanUseMe(usar));
            skills[slot].Displayer(usar);
            
            
        }
        else
        {
            if (slot < 0 || skills.Length <= slot) return;
            if (!skills[slot]) return;
            skills[slot].gameObject.SetActive(false);
            
        }
    }

    public void EvolutionBotton(FichaEnMapa usar)
    {
        evolveButton.gameObject.SetActive(usar.HaveEvolution(usar));
        evolveButton.interactable = usar.CanEvolve(usar);
    }

}
