using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FillSlidersBeginingTeam : MonoBehaviour
{
    public TiposFichas[] begineUnits;
    public List<ShowUnitDataMenue> unitChoseList = new List<ShowUnitDataMenue>();
    public Transform containerUnits;
    public GameObject sliderUnits;
    public ShowUnitDataMenue unitPrefab;

    public Sprite[] begineSprites;
    public List<ShowSpritesMenue> spritetChoseList = new List<ShowSpritesMenue>();
    public Transform containerIcons;
    public GameObject sliderIcons;
    public ShowSpritesMenue spritePrefab;


    public Colorin[] beginingColors;
    public List<ShowColorsMenue> colorChoseList = new List<ShowColorsMenue>();
    public Transform containerColors;
    public GameObject sliderColors;
    public ShowColorsMenue colorPrefab;

    public Kingdoms[] begineFactions;
    public List<ShowFactionMenue> factionChoseList = new List<ShowFactionMenue>();
    public Transform containerfactions;
    public GameObject sliderFaction;
    public ShowFactionMenue FactionPrefab;

    public ShowUnitDataMenue[] SeeUnits;
    public ManageFlagSpectacle flagSpectacle;
    public Image butonFaction;

    public TeamCompositionData data;

    public TMP_InputField names;
    // Start is called before the first frame update


    public void ClearWindows(Transform container)
    {
        if (!container) return;
        // Obtiene todos los hijos del GameObject
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
    }
    public void FillUnitsMenue()
    {
        ClearWindows(containerUnits);
        if (containerUnits && sliderUnits && unitPrefab) foreach (TiposFichas f in begineUnits)
            {
                if (f)
                {
                    for (int i = 0; i < RecursosPersistentes.instancia.generalDex.unitDex.Length; i++)
                    {
                        if (RecursosPersistentes.instancia.generalDex.unitDex[i].unit)
                        {
                            if (f == RecursosPersistentes.instancia.generalDex.unitDex[i].unit)
                            {
                                if (RecursosPersistentes.instancia.playerGeneralResourses.GetUnitCheck(i))
                                {
                                    ShowUnitDataMenue asist = Instantiate(unitPrefab, containerUnits);
                                    asist.transform.SetParent(containerUnits);
                                    asist.LoadUnit(-1, f, this);
                                    unitChoseList.Add(asist);
                                }
                            }
                        }
                    }
                }
            }
    }

    void Start()
    {
        for (int i = 0; i < SeeUnits.Length; i++)
        {
            if (SeeUnits[i]) SeeUnits[i].ArrangeTeamSlot(i, SeeUnits.Length);
        }
        data.Call();

        //LoadUnitsMenueBegine(0);
        
        FillUnitsMenue();
        if (spritePrefab && sliderIcons && containerIcons) foreach (Sprite f in begineSprites)
            {
                ShowSpritesMenue asist = Instantiate(spritePrefab, containerUnits);
                asist.transform.SetParent(containerIcons);
                asist.LoadSprite(f, this);
                /*if (f)
                {
                }*/
            }
        if (colorPrefab && sliderColors && containerColors) foreach (Colorin f in beginingColors)
            {
                    ShowColorsMenue asist = Instantiate(colorPrefab, containerUnits);
                    asist.transform.SetParent(containerColors);
                    asist.LoadColor(f, this);
            }
        if (FactionPrefab && sliderFaction && containerfactions) foreach (Kingdoms f in begineFactions)
            {
                if (f)
                {
                    for (int i = 0; i < RecursosPersistentes.instancia.generalDex.factionsDex.Length; i++)
                    {
                        if (RecursosPersistentes.instancia.generalDex.factionsDex[i])
                        {
                            if (f == RecursosPersistentes.instancia.generalDex.factionsDex[i])
                            {
                                if (RecursosPersistentes.instancia.playerGeneralResourses.GetFactionCheck(i))
                                {
                                    ShowFactionMenue asist = Instantiate(FactionPrefab, containerfactions);
                                    asist.transform.SetParent(containerfactions);
                                    asist.LoadFaction(f, this);
                                }
                            }
                        }
                    }
                }
            }
        LoadMenue(data.IntChosen);
        CloseAll();
    }

    public void LoadUnitsMenueBegine(int number)
    {
        if (RecursosPersistentes.instancia)
        {
            for (int i = 0; i < RecursosPersistentes.instancia.equiposTraspaso[number].unidades.Length; i++)
            {
                if (i < SeeUnits.Length) if (SeeUnits[i])
                    {
                        SeeUnits[i].LoadUnit(i, RecursosPersistentes.instancia.equiposTraspaso[number].unidades[i], this);
                    }
            }
        }
    }

    public void LoadMenue(int number)
    {
        CloseAll();
        for (int i = 0; i < data.teams[number].currentUnits.Length; i++)
            {
                if (i < SeeUnits.Length) if (SeeUnits[i])
                    {
                        SeeUnits[i].LoadUnit(i, RecursosPersistentes.instancia.generalDex.unitDex[ReturnUnitFromList(number, i)].unit, this);
                    }
            }
        ChoseColorForSlot(data.teams[number].myColor);
        ChoseSpriteForSlot(data.teams[number].myColor.factionIcon);
        ChoseFactionForSlot(data.teams[number].myKingdom);
        names.text = data.teams[number].teamName;
        data.UpdatePlayerShow(number);
        
    }

    public int ReturnUnitFromList(int user, int slot)
    {
        return RecursosPersistentes.instancia.playerGeneralResourses.ReturnUnit(user, slot);

    }

    public void LoadFlag(Colorin loadFlag)
    {
        
    }


    // Update is called once per frame
    public void ChosedSlotUnit(int i)
    {
        if (sliderUnits)
        {
            CloseAll();
            sliderUnits.SetActive(true);
            if (SeeUnits[i]) if (SeeUnits[i].show) SeeUnits[i].show.gameObject.SetActive(true);
            
            foreach (ShowUnitDataMenue unit in unitChoseList)
            {
                if (unit) unit.UpdateID(i);
            }
        }
        
    }

    public void ChosedSlotColor()
    {
        if (sliderColors)
        {
            CloseAll();
            sliderColors.SetActive(true);
        }

    }

    public void ChosedSlotSprite()
    {
        if (sliderIcons)
        {
            CloseAll();
            sliderIcons.SetActive(true);
        }

    }

    public void ChosedSlotFaction()
    {
        if (sliderIcons)
        {
            CloseAll();
            sliderFaction.SetActive(true);
        }

    }

    public void ChoseUnitForSlot(int slotm, TiposFichas newUnit)
    {
        if (slotm >= 0 && slotm < SeeUnits.Length)if(SeeUnits[slotm])
        SeeUnits[slotm].LoadUnit(slotm, newUnit, this);
        data.UpdateUnit(slotm, data.IntChosen, newUnit);
        //data.teams[data.IntChosen].currentUnits[slotm] = newUnit;
    }

    public void ChoseColorForSlot(Colorin newColor)
    {
        flagSpectacle.UpdateColor(newColor);
        data.CheckAnothersColors(data.IntChosen, newColor);
        
    }

    public void ChoseSpriteForSlot(Sprite newSprite)
    {
        flagSpectacle.UpdateIcon(newSprite);
        data.teams[data.IntChosen].myColor.factionIcon = newSprite;
    }


    public void ChoseFactionForSlot(Kingdoms newKingdom)
    {
        data.teams[data.IntChosen].myKingdom = newKingdom;

        if(newKingdom) butonFaction.sprite = newKingdom.factionIcon;
    }
    public void CloseAll()
    {
        if (sliderUnits) sliderUnits.SetActive(false);
        if (sliderIcons) sliderIcons.SetActive(false);
        if (sliderColors) sliderColors.SetActive(false);
        if (sliderFaction) sliderFaction.SetActive(false);
        for (int a = 0; a < SeeUnits.Length; a++)
        {
            if (SeeUnits[a]) if (SeeUnits[a].show) SeeUnits[a].show.gameObject.SetActive(false);
        }
    }

    
}
