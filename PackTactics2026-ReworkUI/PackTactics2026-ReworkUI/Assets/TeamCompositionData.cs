using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct TeamSlotData
{
    public TiposFichas[] currentUnits;

    public Sprite icon;

    public Colorin myColor;

    public string teamName;

    public int defaultColor;

    public bool isPlayer;

    public Kingdoms myKingdom;
    public bool[] alais;
}

public class TeamCompositionData : MonoBehaviour
{
    public TeamSlotData[] teams;
    public Slider teamNumber;
    public int IntChosen = 0;
    public Button[] slidersChosers;
    public GameObject cover;
    public FillSlidersBeginingTeam newManager;
    public TextMeshProUGUI isPlayer;

    public void Call()
    {
        teamNumber.value = RecursosPersistentes.instancia.playerGeneralResourses.ReturnPlayersAmount();
        ActivateMyDisplays();
        firstLoad();

    }

    public void firstLoad()
    {
        if (newManager)
        for (int i = 0; i < teams.Length; i++)
        {
                teams[i].currentUnits = new TiposFichas[4];
                for (int x = 0; x < teams[i].currentUnits.Length; x++)
                {
                    teams[i].currentUnits[x] = RecursosPersistentes.instancia.generalDex.unitDex[RecursosPersistentes.instancia.playerGeneralResourses.ReturnUnit(i, x)].unit;
                }
            
            //teams[i].currentUnits = RecursosPersistentes.instancia.equiposTraspaso[i].unidades;
            teams[i].myColor = newManager.beginingColors[teams[i].defaultColor];
            teams[i].teamName = $"Equipo {i + 1}";
            teams[i].isPlayer = true;
                teams[i].myKingdom = newManager.begineFactions[0];

        }
        UpdateSlides(0);
    }

    public void CheckAnothersColors(int current, Colorin newColor)
    {
        for (int i = 0; i < teams.Length; i++)
        {
            if (i != current)
            {
                if (teams[i].myColor.bandera == newColor.bandera)
                {
                    changeColor(i, teams[current].myColor);
                    
                }
            }
        }
        changeColor(current, newColor);
       
    }

    public void changeColor(int current, Colorin newColor)
    {
        newColor.factionIcon = teams[current].myColor.factionIcon;
        teams[current].myColor = newColor;
    }

    public void ActivateMyDisplays()
    {
        //Debug.Log("was caled");
        int cantidad = (int)teamNumber.value;
        if (IntChosen >= cantidad)
        {
            IntChosen = cantidad - 1;
        }
        for (int i = 0; i< slidersChosers.Length; i++)
        {
            if (slidersChosers[i]) slidersChosers[i].interactable = i < cantidad;
        }

        UpdateSlides(IntChosen);
    }
    public void UpdateSlides(int chosen)
    {
        IntChosen = chosen;
        TextMeshProUGUI asist;
        for (int i = 0; i< slidersChosers.Length; i++)
        {
            asist = slidersChosers[i].GetComponentInChildren<TextMeshProUGUI>();
            if (asist) asist.text = teams[i].teamName;
        }
        if (cover)
        {
            asist = cover.GetComponentInChildren<TextMeshProUGUI>();
            if (asist) asist.text = teams[chosen].teamName;
            cover.transform.position = slidersChosers[chosen].transform.position;
        }

        newManager.LoadMenue(chosen);
    }

    public void UpdateUnit(int slot, int team, TiposFichas unit)
    {
        teams[team].currentUnits[slot] = unit;
        for (int i = 0; i < RecursosPersistentes.instancia.generalDex.unitDex.Length; i++)
        {
            if (unit == RecursosPersistentes.instancia.generalDex.unitDex[i].unit)
            {
                RecursosPersistentes.instancia.playerGeneralResourses.UpdateTeamUnit(team, slot, i);
                return;
            }
        }
    }

    public void UpdateName()
    {
        teams[IntChosen].teamName = newManager.names.text;
        slidersChosers[IntChosen].GetComponentInChildren<TextMeshProUGUI>().text = teams[IntChosen].teamName;
        cover.GetComponentInChildren<TextMeshProUGUI>().text = teams[IntChosen].teamName;
    }

    public void UpdateIsPlayer()
    {
        teams[IntChosen].isPlayer = !teams[IntChosen].isPlayer;
        UpdatePlayerShow(IntChosen);
    }

    public void UpdatePlayerShow(int team)
    {
        if (isPlayer) { if (teams.Length > team) { if (teams[team].isPlayer) { isPlayer.text = "Jugador"; } else { isPlayer.text = "IA"; } } }
        
    }
}
