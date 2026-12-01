using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using TMPro;

public class ScrollerManager : MonoBehaviour
{
    //public int[] defaultTiles;

    public CasillaDeOpciones prefabTileSlot;
    public Transform containerPosibleTiles;


    public CasillaDeOpciones prefabSelectedTile;
    public Transform containerCurrentMaps;
    public List<CasillaDeOpciones> currentList;
    public Tile[] fillTiles;

    public int[] defaultDecorations;

    public CasillaDecoraciones prefabObstacleSlot;
    public Transform containerPosibleSlots;


    public CasillaDecoraciones prefabSelectedObstacles;
    public Transform containerCurrentObstacles;
    public List<CasillaDecoraciones> currentListObstacle;
    public MakeNatureObstacles[] fillobstacles;

    public int[] defaultevents;

    public EventSlot prefabEventSlot;
    public Transform containerPosibleEvents;


    public EventSlot prefabSelectedEvent;
    public Transform containerCurrentEvents;
    public List<EventSlot> currentListEvents;
    public GameEvents[] fillEvents;

    public GameObject[] panels;

    public Button[] slidersChosers;
    public GameObject cover;

    // Start is called before the first frame update
    public void Begine()
    {
        UpdateSlides(0);
        if (prefabTileSlot && containerPosibleTiles) for (int t = 0; t < RecursosPersistentes.instancia.playerGeneralResourses.myData.buyedTiles.Length; t++)
        {
            if (RecursosPersistentes.instancia.playerGeneralResourses.GetTileCheck(t))
            {
                    if(t < RecursosPersistentes.instancia.generalDex.tileDex.Length)
                    {
                        if (RecursosPersistentes.instancia.generalDex.tileDex[t])
                        {
                            CasillaDeOpciones x = Instantiate(prefabTileSlot, containerPosibleTiles);
                            x.transform.SetParent(containerPosibleTiles);
                            x.Create(RecursosPersistentes.instancia.generalDex.tileDex[t], this, RecursosPersistentes.instancia.playerGeneralResourses.ReturnTileCountain(t).amounts);
                        }
                    }
            }
        }
        for (int t = 0; t < RecursosPersistentes.instancia.playerGeneralResourses.mapComposition.tileCountain.Length; t++)
        {
            if (RecursosPersistentes.instancia.playerGeneralResourses.ReturnTileCountain(t).have)
            {
                if (t < RecursosPersistentes.instancia.generalDex.tileDex.Length)
                {
                    if (RecursosPersistentes.instancia.generalDex.tileDex[t])
                    {
                        AddTile(RecursosPersistentes.instancia.generalDex.tileDex[t], RecursosPersistentes.instancia.playerGeneralResourses.ReturnTileCountain(t).amounts);
                    }
                }
            }
        }
        if (prefabEventSlot && containerPosibleEvents) for (int t = 0; t < RecursosPersistentes.instancia.playerGeneralResourses.myData.buyedEvents.Length; t++)
        {
            if (RecursosPersistentes.instancia.playerGeneralResourses.GetEventCheck(t))
            {
                if (t < RecursosPersistentes.instancia.generalDex.eventsDex.Length)
                {
                        if (RecursosPersistentes.instancia.generalDex.eventsDex[t])
                        {
                            EventSlot x = Instantiate(prefabEventSlot, containerPosibleEvents);
                            x.transform.SetParent(containerPosibleEvents);
                            x.Create(RecursosPersistentes.instancia.generalDex.eventsDex[t], this, RecursosPersistentes.instancia.playerGeneralResourses.ReturnEventCountain(t).amounts);
                        }
                    
                }
            }
        }
        if (prefabObstacleSlot && containerPosibleSlots) for (int t = 0; t < RecursosPersistentes.instancia.playerGeneralResourses.mapComposition.eventCountain.Length; t++)
        {
            if (RecursosPersistentes.instancia.playerGeneralResourses.ReturnEventCountain(t).have)
            {
                if (t < RecursosPersistentes.instancia.generalDex.eventsDex.Length)
                {
                    if (RecursosPersistentes.instancia.generalDex.eventsDex[t])
                    {
                            AddEvent(RecursosPersistentes.instancia.generalDex.eventsDex[t], RecursosPersistentes.instancia.playerGeneralResourses.ReturnEventCountain(t).amounts);
                    }
                }
            }
        }
        for (int t = 0; t < RecursosPersistentes.instancia.playerGeneralResourses.myData.buyedDecorations.Length; t++)
        {
            if (RecursosPersistentes.instancia.playerGeneralResourses.GetDecorationCheck(t))
            {
                if (t < RecursosPersistentes.instancia.generalDex.decorationsDex.Length)
                {
                    if (RecursosPersistentes.instancia.generalDex.decorationsDex[t].token)
                    {
                        CasillaDecoraciones x = Instantiate(prefabObstacleSlot, containerPosibleTiles);
                        x.transform.SetParent(containerPosibleSlots);
                        x.Create(RecursosPersistentes.instancia.generalDex.decorationsDex[t], this, RecursosPersistentes.instancia.playerGeneralResourses.ReturnDecorationCountain(t).amounts);
                    }
                    
                }
            }
        }
        for (int t = 0; t < RecursosPersistentes.instancia.playerGeneralResourses.mapComposition.decorationCountain.Length; t++)
        {
            if (RecursosPersistentes.instancia.playerGeneralResourses.ReturnDecorationCountain(t).have)
            {
                if (t < RecursosPersistentes.instancia.generalDex.decorationsDex.Length)
                {
                    if (RecursosPersistentes.instancia.generalDex.decorationsDex[t].token)
                    {
                        AddObstacle(RecursosPersistentes.instancia.generalDex.decorationsDex[t], RecursosPersistentes.instancia.playerGeneralResourses.ReturnDecorationCountain(t).amounts);
                    }
                }
            }
        }
    }

    public void AddTile(Tile newTile, int amount)
    {
        if (!currentList.Where(z => z.mytileTipe == newTile).Any())
        {
            CasillaDeOpciones x = Instantiate(prefabSelectedTile, containerCurrentMaps);
            x.transform.SetParent(containerCurrentMaps);
            x.Create(newTile, this, amount);
            currentList.Add(x);
        }
    }

    public void AddObstacle(MakeNatureObstacles newObstacle, int amount)
    {
        if (!currentListObstacle.Where(z => z.myObstacle.token == newObstacle.token).Any())
        {
            CasillaDecoraciones x = Instantiate(prefabSelectedObstacles, containerCurrentMaps);
            x.transform.SetParent(containerCurrentObstacles);
            x.Create(newObstacle, this, amount);
            currentListObstacle.Add(x);
        }
    }

    public void AddEvent(GameEvents newEvent, int amount)
    {
        if (!currentListEvents.Where(z => z.myEvent == newEvent).Any())
        {
            EventSlot x = Instantiate(prefabSelectedEvent, containerCurrentEvents);
            x.transform.SetParent(containerCurrentEvents);
            x.Create(newEvent, this, amount);
            currentListEvents.Add(x);
        }
    }



    public void UpdateSlides(int chosen)
    {
        TextMeshProUGUI asist1;
        TextMeshProUGUI asist2;
        CloseAll();
        if (cover)
        {
            asist1 = cover.GetComponentInChildren<TextMeshProUGUI>();
            if (slidersChosers[chosen]) {
                asist2 = slidersChosers[chosen].GetComponentInChildren<TextMeshProUGUI>();
                if (asist1 && slidersChosers[chosen]) asist1.text = asist2.text;
                cover.transform.position = slidersChosers[chosen].transform.position;
            } 
            
        }
        if (slidersChosers[chosen] && panels[chosen])
        {
            panels[chosen].SetActive(true);
        }
        
    }

    public void CloseAll()
    {
        foreach (GameObject g in panels)
        {
            if (g) g.SetActive(false);
        }
    }

}
