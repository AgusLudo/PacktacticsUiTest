using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenue : MonoBehaviour
{

    public Slider puntos;
    public Slider plyers;
    public Slider X;
    public Slider Y;

    public Slider mercados;

    public Slider probs;

    public Slider probsDecoration;
    public Slider probsEvent;

    public TextMeshProUGUI puntosText;
    public TextMeshProUGUI playersText;
    public TextMeshProUGUI Size;
    public TextMeshProUGUI Winer;
    public TextMeshProUGUI displayMercados;
    public TextMeshProUGUI displayProb;
    public TextMeshProUGUI treeProb;
    public TextMeshProUGUI EventAmount;
    public PasoDeScena sceneManager;
    public string play;
    public Image colorGanador;

    public TeamCompositionData teamManagement;

    public Slider specialPoints;
    public TextMeshProUGUI showSpecialAmount;

    public Slider guardiansAmount;
    public TextMeshProUGUI showGuardianAmount;

    public GameObject[] listaCambastica;


    public Tile tileDefault;

    [SerializeField] Image _progressBar;

    bool loading = false;

    public int activeSlot;

    public ScrollerManager MapMenue;

    public VolumeSetting myVolumeSeting;

    public void Start()
    {
        LoadSize();
        ChangeMapSizeX();
        LoadEventAmount();
        ChangeEventAmount();
        LoadPlayer();
        ChangeMaxPlayers();
        LoadMaxMoney();
        ChangePointsRecods();
        LoadMaxCards();
        ChangeMarketNumbers();
        LoadProbability();
        ChangeProbability();
        LoadTreeAmount();
        ChangeTreeAmount();
        if (RecursosPersistentes.instancia.winer != 0)
        {
            
            Winer.text = $"Equipo {RecursosPersistentes.instancia.diccionarioEquipos[RecursosPersistentes.instancia.winer].nombreEquipo} ha ganado";
            colorGanador.gameObject.SetActive(true);
            Winer.color = RecursosPersistentes.instancia.coloresEquipos[RecursosPersistentes.instancia.winer].myColor;
            colorGanador.sprite = RecursosPersistentes.instancia.coloresEquipos[RecursosPersistentes.instancia.winer].bandera;
        }

        foreach (GameObject i in listaCambastica)
        {
            var section = (RectTransform)i.transform;
            MenuSectionFrame.Apply(section);
            if (section.Find("Slider (Master)"))
                PauseOptionsView.StyleMainMenu(section);

            if (section.GetComponentInChildren<PrevievFiller>(true))
                i.AddComponent<BestiaryView>().Initialize(teamManagement.newManager);

            if (section.name == "Market")
                i.AddComponent<UnitMarketView>();

            if (section.GetComponent<DisplayerManagement>())
                i.AddComponent<CampaignPathView>();
            i.SetActive(false);
        }

        if (activeSlot < listaCambastica.Length) { listaCambastica[activeSlot].SetActive(true); }
        else { listaCambastica[0].SetActive(true); }

        MapMenue.Begine();
        MapMenue.gameObject.AddComponent<MapRulesView>().Initialize(this);
        if (NewAudioManager.instance) NewAudioManager.PlaySound(this.gameObject, "MenuMusic");
        SetStartVolume();
    }
    
    public void SetStartVolume()
    {
        if (myVolumeSeting)
        {
            myVolumeSeting.Start();
        }
    }

    public void LoadSize()
    {
        Vector2Int vec = RecursosPersistentes.instancia.playerGeneralResourses.ReturnMapSize();
        X.value = vec.x;
        Y.value = vec.y;
    }

    public void LoadEventAmount()
    {
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnEventRate();
        probsEvent.value = asist;
    }

    public void LoadPlayer()
    {
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnPlayersAmount();
        plyers.value = asist;
    }
    public void LoadMaxMoney()
    {
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnMaxtGold();
        puntos.value = asist;
    }

    public void LoadMaxCards()
    {
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnMaxCards();
        mercados.value = asist;
    }

    public void LoadProbability()
    {
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnCardsRate();
        probs.value = asist;
    }

    public void LoadTreeAmount()
    {
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnDecorationRate();
        probsDecoration.value = asist;
    }

    public void ChangePointsRecods()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdateMaxGold((int)puntos.value);
        puntosText.text = $"{puntos.value}";
    }

    public void ChangeMarketNumbers()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdateMaxCards((int)mercados.value);
        displayMercados.text = $"{mercados.value}";
    }

    public void ChangeProbability()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdateCardsRate((int)probs.value);
        displayProb.text = $"%{probs.value}";
    }

    public void ChangeTreeAmount()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdateDecorationRate((int)probsDecoration.value);
        treeProb.text = $"%{probsDecoration.value}";
    }

    public void ChangeEventAmount()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdateEventRate((int)probsEvent.value);
        EventAmount.text = $"%{probsEvent.value}";
    }

    public void ChangeMaxPlayers()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdatePlayersAmount((int)plyers.value);
        playersText.text = $"{plyers.value}";
    }

    public void ChangeMapSizeX()
    {
        RecursosPersistentes.instancia.playerGeneralResourses.UpdateMapeSize((int)X.value, (int)Y.value);
        Size.text = $"{X.value} X {Y.value}";
    }

    public void UpdateToLoad()
    {
        RecursosPersistentes.instancia.size = new Vector2Int((int)X.value, (int)Y.value);
        RecursosPersistentes.instancia.numeroEquipos = (int)plyers.value;
        RecursosPersistentes.instancia.maxPoints = (int)puntos.value;
        RecursosPersistentes.instancia.specialPoints = (int)specialPoints.value;
        RecursosPersistentes.instancia.guardians = (int)guardiansAmount.value;
        RecursosPersistentes.instancia.mercados = (int)mercados.value;
        RecursosPersistentes.instancia.probabilidadSpawn = (int)probs.value;
        RecursosPersistentes.instancia.eventRate = (int)probsEvent.value;
        UpdateTeams();
        UpdateOptions();
    }

    public void UpdateTeams()
    {
        Theam(0);
        Theam(1);
        Theam(2);
        Theam(3);
    }

    public void Theam(int numeroEquipo)
    {
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].teamColor = teamManagement.teams[numeroEquipo].myColor;
        AddUnit(numeroEquipo, 0);
        AddUnit(numeroEquipo, 1);
        AddUnit(numeroEquipo, 2);
        AddUnit(numeroEquipo, 3);
        
        /*
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].unidades[0] = teamManagement.opcionesDeInicio[teamManagement.teams[numeroEquipo].dropdownUnidades[0].value];
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].unidades[1] = teamManagement.opcionesDeInicio[teamManagement.teams[numeroEquipo].dropdownUnidades[1].value];
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].unidades[2] = teamManagement.opcionesDeInicio[teamManagement.teams[numeroEquipo].dropdownUnidades[2].value];
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].unidades[3] = teamManagement.opcionesDeInicio[teamManagement.teams[numeroEquipo].dropdownUnidades[3].value];
        */
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].nombreEquipo = teamManagement.teams[numeroEquipo].teamName;
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].isPlayer = teamManagement.teams[numeroEquipo].isPlayer;
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].myKingdom = teamManagement.teams[numeroEquipo].myKingdom;
        RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].alais = teamManagement.teams[numeroEquipo].alais;
        for (int i = 0; i< RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].alais.Length; i++)
        {
            RecursosPersistentes.instancia.equiposTraspaso[numeroEquipo].alais[i] = (i == numeroEquipo);
        }
    }

    public void AddUnit(int team, int unitSlot)
    {
        if (RecursosPersistentes.instancia.equiposTraspaso.Length >= team) if (RecursosPersistentes.instancia.equiposTraspaso[team].unidades.Length> unitSlot)
            {
                if (teamManagement.teams.Length >= team) if (teamManagement.teams[team].currentUnits.Length > unitSlot) if (teamManagement.teams[team].currentUnits[unitSlot])
                        {
                            RecursosPersistentes.instancia.equiposTraspaso[team].unidades[unitSlot] = teamManagement.teams[team].currentUnits[unitSlot];
                        }
            }
    }

    public void StartGame()
    {
        if (!loading)
        {
            
            loading = true;
            UpdateToLoad();
            //SceneManager = RecursosPersistentes.instancia.ScenManager;
            //SceneManager.ChangeScene(play);
            //SceneSelector.instance.LoadScene(1);
            StartCoroutine(AsyncCharge(play));
        }
        
    }

    public void UpdateSliderSpecial()
    {
        string asister = "";
        if ((int)specialPoints.value == 0) asister = "null";
        else if ((int)specialPoints.value == 1) asister = "low";
        else if ((int)specialPoints.value == 2) asister = "medium";
        else if ((int)specialPoints.value == 3) asister = "high";
        showSpecialAmount.text = asister;

        asister = "";
        if ((int)guardiansAmount.value == 0) asister = "null";
        else if ((int)guardiansAmount.value == 1) asister = "low";
        else if ((int)guardiansAmount.value == 2) asister = "medium";
        else if ((int)guardiansAmount.value == 3) asister = "high";
        showGuardianAmount.text = asister;
    }

    public void Tutorial(TutorialStep stepList)
    {
        if (!loading)
        {
            if (RecursosPersistentes.instancia) if (RecursosPersistentes.instancia.equiposTraspaso.Length > 0) { RecursosPersistentes.instancia.equiposTraspaso[0].isPlayer = true; }
            loading = true;
            //Theam(0);
            //Theam(1);
            RecursosPersistentes.instancia.Campain = stepList;
            StartCoroutine(AsyncCharge("Tutorial"));
        }
    }

    public void VistaPrevia()
    {
        SpecialManagers parent = FindObjectOfType<SpecialManagers>();
        parent.tiles = new Dictionary<Vector3Int, HexTyle>();
        List<Transform> children = new List<Transform>();
        foreach (Transform child in parent.transform)
        {
            children.Add(child);
        }
        foreach (Transform i in children)
        {
            if (i != null) Destroy(i.gameObject);
        }
        if (!loading) UpdateToLoad();
        parent.Start();
        
    }

    public void CambiarMenu(GameObject active)
    {
        foreach (GameObject i in listaCambastica)
        {
            i.SetActive(false);
        }
        active.SetActive(true);
    }

    public void UpdateOptions()
    {
        List<MakeTileRate> tiles = new List<MakeTileRate>();
        MakeTileRate asister;
        List<MakeNatureObstacles> naturas = new List<MakeNatureObstacles>();
        List<EventRater> eventsFor = new List<EventRater>();
        EventRater eventAsister;
        foreach (CasillaDeOpciones i in MapMenue.currentList)
        {
            if(i)if(i.mytileTipe)if(i.rate.value >0)
                {
                    asister.tile = i.mytileTipe;
                    asister.rate = (int)i.rate.value;
                    tiles.Add(asister);
            }
        }
        if (tiles.Count <= 0)
        {
            asister.tile = tileDefault;
            asister.rate = 1;
            tiles.Add(asister);
        }
        
        foreach (CasillaDecoraciones i in MapMenue.currentListObstacle)
        {
            if (i.myObstacle.token)
            {
                i.Actualizar();
                naturas.Add(i.myObstacle);
            }
        }

        foreach (EventSlot i in MapMenue.currentListEvents)
        {
            if (i)if(i.myEvent && i.ingreso)
            {
                    eventAsister.chosenEvent = i.myEvent;
                    eventAsister.choseRate = (int)i.ingreso.value;
                    eventsFor.Add(eventAsister);
            }
        }

        foreach (TeamSlotData t in teamManagement.teams)
        {
            foreach (EventRater e in t.myKingdom.factionEvents)
            {
                eventsFor.Add(e);
            }
        }

        naturas = CorrectNatures(naturas);
        RecursosPersistentes.instancia.posiblesTilesParaPartido = tiles.ToArray();
        RecursosPersistentes.instancia.myObstacles = naturas.ToArray();
        RecursosPersistentes.instancia.eventsForGame = eventsFor.ToArray();
    }

    public List<MakeNatureObstacles> CorrectNatures(List<MakeNatureObstacles> natures)
    {
        if (probsDecoration.value <= 0) {
            List<MakeNatureObstacles> list = new List<MakeNatureObstacles>();
            MakeNatureObstacles aDecoration;
            foreach (MakeNatureObstacles n in natures)
            {
                aDecoration.maxObstacles = 0;
                aDecoration.posibleSpawn = n.posibleSpawn;
                aDecoration.token = n.token;
                list.Add(aDecoration);
            }
            return list;
        }
        
        int size = ((int)X.value * (int)Y.value);
        size -= (int)plyers.value * 4;
        if (specialPoints.value > 0) size -= 7;
        if (specialPoints.value > 1) size -= 4;
        if (specialPoints.value > 2) size -= 4;
        int asister = 0;
        foreach (MakeNatureObstacles n in natures)
        {
            asister += n.maxObstacles;
        }
        if (asister == 0) return natures;
        float multiplier = ((float)size * ((float)probsDecoration.value /(float)100f)) / (float)asister;
        List<MakeNatureObstacles> asistList = new List<MakeNatureObstacles>();
        MakeNatureObstacles asistentDecoration;
        foreach (MakeNatureObstacles n in natures)
        {
            asistentDecoration.maxObstacles = (int)((float)n.maxObstacles * multiplier);
            asistentDecoration.posibleSpawn = n.posibleSpawn;
            asistentDecoration.token = n.token;
            asistList.Add(asistentDecoration);
        }
        return asistList;
    }


    IEnumerator AsyncCharge(string scene)
    {
        {

            AsyncOperation _AsyncOperation = SceneManager.LoadSceneAsync(scene);


            while (!_AsyncOperation.isDone)
            {

                yield return null;
                _progressBar.fillAmount = _AsyncOperation.progress;

            }
            
        }
    }

    public void Cerrar()
    {
        Application.Quit();
    }
}
