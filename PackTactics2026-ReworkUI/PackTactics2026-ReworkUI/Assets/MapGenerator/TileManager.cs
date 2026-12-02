using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
//using Unity.VisualScripting.Dependencies.Sqlite;

[Serializable]
public struct ContadorPuntos
{
    public GameObject relative;
    public GameObject cuadroConjunto;
    public TextMeshProUGUI puntos;
    public Image coloresBanderas;
    public Image medidorProgreso;
}

public enum spawnClas
{
    fullRandom,
    chunks
}

public class TileManager : MonoBehaviour
{
   

    public RectTransform cambasTransf;

    public float upDawnTime;

    public Tile specialTile;
    public Tile specialTileMenor;

    public TiposFichas guardian;
    //public Tile DefaultTileForMarco;

    public spawnClas formaSpawn;
    public static TileManager instance;
    public Dictionary<Vector3Int, HexTyle> tiles;
    public MapChunkSpawner myMapSpawner;
    public HexGrid generadorRandom;
    public GameObject highlight;
    public GameObject selector;
    public FichaEnMapa pUnit;
    public FlagManager teamShower;
    public PointDisplayManager teampointsShower;
    /*public TextMeshProUGUI[] puntos;
    public GameObject[] relative;
    public Image[] coloresBanderas;*/

    public List<HexTyle> asistenteSpawn;

    public FichaEnMapa chosenOne;

    public int currentTurn = 1;
    public InfoDisplayer manageInterfaz;
    public TileInfoDisplayer tiler;

    public GameObject bloqueExplicacion;
    public GenelarTextTranslader skillsDescription;

    public RecursosPersistentes materialTesteo;
    
    public TextMeshProUGUI puntosDorados;
    public GameObject helperGold;
    public Vector2 timers;

    public int lugar = 0;

    public bool canInteract = true;

    public LevelUpConfirmer levelConfirmer;

    public Card currentCard;

    public CardManager cardManager;

    public DecorationPlace decorations;

    public TeamDispley displayLifeBarrs;

    public VictoryCambas victoryFeedBack;

    public NoMoreActionDisplay noMoreAction;

    public CamaraControlObject myCamera;

    public int slotSelection = -1;

    public HexTyle skillHex;

    public HexTyle[] way;

    public InteligentSpawn RouletSistem;

    public Market myMarket;

    public Coroutine coorrutineWaitForIA;

    public int IA;

    public EventManager eventManager;

    public EventMesage eventMesage;

    public NoActionFeedBack feedBackCantPassForNow;

    public MesageManage mesageSistem;

    public virtual void UpdateMarkets()
    {
        if(myMarket) myMarket.UpdateMarkets();
    }

    public virtual void Awake()
    {
        if (!RouletSistem) RouletSistem = gameObject.AddComponent<InteligentSpawn>();

        if (levelConfirmer == null) levelConfirmer = FindObjectOfType<LevelUpConfirmer>();
        if (RecursosPersistentes.instancia == null)
        {
            materialTesteo.Awake();
        }
        AsignarColores();
        if (formaSpawn == spawnClas.fullRandom)
        {
            generadorRandom.LayoutGrid();
        }
        else if (formaSpawn == spawnClas.chunks)
        {
            myMapSpawner.LayoutGrid();
        }

        //myMapSpawner.LayoutGrid();
        if (instance) Destroy(instance.gameObject);
        instance = this;
        tiles = new Dictionary<Vector3Int, HexTyle>();
        HexTyle[] hexTyles = GetComponentsInChildren<HexTyle>();
        //Debug.Log(transform.childCount);
        foreach (HexTyle hexTyle in hexTyles)
        {

            RegisterTile(hexTyle);
            
        }

        foreach (HexTyle hexTyle in hexTyles)
        {
            List<HexTyle> neighborgs = GetNeighboregs(hexTyle);
            hexTyle.neigbours = neighborgs;
        }

        if (RecursosPersistentes.instancia.specialPoints>0) SpawnSpecial();
        foreach (HexTyle hexTyle in hexTyles)
        {
            hexTyle.ClearNeighboars();
        }
        TemporalSpawnUnits();
        manageInterfaz.ChangeActiveFlag(currentTurn);
        RecursosPersistentes.instancia.glowingMaterial.SetColor("_ColorTeam", RecursosPersistentes.instancia.coloresEquipos[0].myColor);
        //SpawnMarkets();
        
        SpawnDecoration();
        checkAllPlatPoints(currentTurn);
        foreach (FichaEnMapa i in RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null))
        {
            i.UpdateMyBars();
        }
        RollTiles();

        tiler.gameObject.SetActive(false);
        StartCoroutine(asisterColor());
        if (!cardManager) cardManager = FindObjectOfType<CardManager>()?.GetComponent<CardManager>();
        if (cardManager) { cardManager.Begine(); cardManager.NewTurnUpdate(); } 
        SpawnGraves();
        UpdateMarkets();
        foreach (HexTyle hexTyle in hexTyles)
        {

            hexTyle.SpawnerAction();

        }
        PlayBeginingAction(1);
        if (!RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer) UseIa(currentTurn);

        //solution();
        /*foreach (HexTyle hexTyle in hexTyles)
        {
            hexTyle.ClearNeighboars();
        }*/
    }

    public virtual void CheckActionAbaile()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(currentTurn))
        {
            if (RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null).Where(ficha => ficha.myStats.puntosDeAccionActual > 0).Any())
            {

                if (noMoreAction != null) noMoreAction.LoadData(false, 0);
            }
            else
            {
                if (RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].myCards.Where(card => card.CanUse()).Any())
                {
                    if (noMoreAction != null) noMoreAction.LoadData(true, .8f);
                }
                else
                {
                    if (noMoreAction != null) noMoreAction.LoadData(true, 1);
                }
            }
        }
        
    }

    public virtual void ExecuteLifeCheker()
    {
        if (displayLifeBarrs != null)
        {
            displayLifeBarrs.Charge();
        }
    }

    public IEnumerator asisterColor()
    {
        yield return new WaitForSeconds(3);
        RecursosPersistentes.instancia.glowingMaterial.SetColor("_ColorTeam", RecursosPersistentes.instancia.coloresEquipos[currentTurn].myColor);
    }

    public virtual void AsignarColores()
    {
        //Debug.Log(RecursosPersistentes.instancia.equiposTraspaso);
        for (int i = 0; i < RecursosPersistentes.instancia.equiposTraspaso.Length; i++)
        {
            RecursosPersistentes.instancia.coloresEquipos[i + 1] = RecursosPersistentes.instancia.equiposTraspaso[i].teamColor;

        }
    }

    public virtual void SpawnDecoration()
    {
        //Debug.Log("1");
        foreach (MakeNatureObstacles i in RecursosPersistentes.instancia.myObstacles)
        {
            asistenteSpawn = new List<HexTyle>();
            //Debug.Log("2");
            foreach (HexTyle h in tiles.Values)
            {
                if (!h.objectOverMe && Array.IndexOf(i.posibleSpawn, h.tileType) != -1)
                {
                    //Debug.Log("4");
                    asistenteSpawn.Add(h);
                }
            }
            
            for (int x = 0; x < i.maxObstacles; x++)
            {
                //Debug.Log("5");
                if (asistenteSpawn.Any())
                {
                    //Debug.Log("6");
                    //int randomValue = UnityEngine.Random.Range(0, asistenteSpawn.Count);
                    HexTyle asistente = RouletSistem.PlaseForDecoration(asistenteSpawn);//asistenteSpawn[randomValue];

                    SpawnDecorationInPlace(asistente, i.token);

                    asistenteSpawn.Remove(asistente);
                    //asistenteSpawn.RemoveAt(asistente);
                }
            }

        }
    }

    public virtual void SpawnMarkets()
    {
        var asister = tiles.Values.Where(espacio => espacio != null).Where(espacio => espacio.objectOverMe == null).Where(espacio => espacio.tile.posiblesMercados.Where(espa => espa != null).Any()).ToList();
        for (int x = 0; x < RecursosPersistentes.instancia.mercados; x++)
        {
            if (asister.Any())
            {
                int randomValue = UnityEngine.Random.Range(0, asister.Count);
                HexTyle asistente = asister[randomValue];
                int myRando = UnityEngine.Random.Range(0, asistente.tile.posiblesMercados.Length);
                GameObject b = SpawnToken(asistente, asistente.tile.posiblesMercados[myRando]);
                

                FichaEnMapa f = b.GetComponent<FichaEnMapa>();
                f.myTile = asistente;
                f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(asistente.tile.posiblesMercados[myRando], 1);
                f.team = 0;
                
                if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(0))
                {
                    f.swampSkin(f.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[0].myKingdom, null, false);
                }
                else
                {
                    f.swampSkin(f.myStats.miOrigen, null, null,false);
                }
                f.SwampModelBase(f.myStats.miOrigen/*, RecursosPersistentes.instancia.coloresEquipos[0].myterial*/);
                asistente.objectOverMe = f;
                asistente.GetCatched(0, 0);
                asister.RemoveAt(randomValue);
                f.transform.position = f.myTile.transform.position + new Vector3(0, .3f, 0);
            }
        }
    }

    public virtual void SpawnDecorationInPlace(HexTyle targetPlace, TiposFichas currentUnit)
    {
        if(targetPlace && currentUnit) if (!targetPlace.objectOverMe){
            GameObject b = SpawnToken(targetPlace, currentUnit);

            FichaEnMapa f = b.GetComponent<FichaEnMapa>();
            f.myTile = targetPlace;
            f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(currentUnit, 1);
            f.team = 0;
                if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(0))
                {
                    f.swampSkin(f.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[0].myKingdom, null, false);
                }
                else
                {
                    f.swampSkin(f.myStats.miOrigen, null, null, false);
                }
                f.SwampModelBase(f.myStats.miOrigen/*, RecursosPersistentes.instancia.coloresEquipos[0].myterial*/);
            targetPlace.objectOverMe = f;
            targetPlace.GetCatched(0, 0);
                //f.transform.position = f.myTile.transform.position + new Vector3(0, .3f, 0);
            }
        
    }

    public GameObject SpawnToken(HexTyle targetPlace, TiposFichas currentUnit)
    {
        GameObject b = null;
        if (targetPlace && currentUnit)
        {
            if (currentUnit.estadisticaslvl0.fichaPropia)
            {
                if (targetPlace.tile.unitPosition)
                {
                    b = Instantiate(currentUnit.estadisticaslvl0.fichaPropia.gameObject, targetPlace.tile.unitPosition.position + targetPlace.transform.position, transform.rotation);
                }
                else
                {
                    b = Instantiate(currentUnit.estadisticaslvl0.fichaPropia.gameObject, targetPlace.transform.position + new Vector3(0, .3f, 0), transform.rotation);
                }

            }
            else
            {
                if (targetPlace.tile.unitPosition)
                {
                    b = Instantiate(pUnit.gameObject, targetPlace.tile.unitPosition.position + targetPlace.transform.position, transform.rotation);
                }
                else
                {
                    b = Instantiate(pUnit.gameObject, targetPlace.transform.position + new Vector3(0, .3f, 0), transform.rotation);
                }
            }
        }
            
        return b;
    }

    public virtual void SpawnSpecial()
    {
        Vector2Int casilla = new Vector2Int((int)generadorRandom.gridSize.x / 2, (int)generadorRandom.gridSize.y / 2);
        Vector3Int pos = UtilytiClass.offSetToCube(casilla);
        tiles[pos].updateTile(specialTile);
        if(RecursosPersistentes.instancia.guardians > 0)SpawnDecorationInPlace(tiles[pos], guardian);
        foreach (HexTyle i in tiles[pos].neigbours)
        {
            i.updateTile(specialTileMenor);
        }

        if (RecursosPersistentes.instancia.specialPoints > 1)
        {
            casilla = new Vector2Int((int)generadorRandom.gridSize.x-1, (int)generadorRandom.gridSize.y-1);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], guardian);

            casilla = new Vector2Int((int)0, (int)generadorRandom.gridSize.y-1);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], guardian);

            casilla = new Vector2Int((int)generadorRandom.gridSize.x-1, (int)0);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], guardian);

            casilla = new Vector2Int((int)0, (int)0);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], guardian);
        }

        if (RecursosPersistentes.instancia.specialPoints > 2)
        {
            casilla = new Vector2Int((int)generadorRandom.gridSize.x / 2, (int)generadorRandom.gridSize.y-1);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], guardian);

            casilla = new Vector2Int((int)0, (int)generadorRandom.gridSize.y / 2);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], guardian);

            casilla = new Vector2Int((int)generadorRandom.gridSize.x-1, (int)generadorRandom.gridSize.y / 2);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], guardian);

            casilla = new Vector2Int((int)generadorRandom.gridSize.x / 2, (int)0);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], guardian);
        }


    }

    public virtual void TemporalSpawnUnits()
    {
        RecursosPersistentes.instancia.diccionarioEquipos = new Dictionary<int, BloqueDiccionario>();
        SpawnTeam(new Vector2Int(2, 2), RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1, new Vector2Int(1,0));
        SpawnDecorationFromTeam(new Vector2Int(-2, -2), 1);
        SpawnTeam(new Vector2Int(generadorRandom.gridSize.x - 2, generadorRandom.gridSize.y - 2), RecursosPersistentes.instancia.coloresEquipos[2].myterial, 2, new Vector2Int(generadorRandom.gridSize.x - 2, generadorRandom.gridSize.y - 1));
        SpawnDecorationFromTeam(new Vector2Int(generadorRandom.gridSize.x + 2, generadorRandom.gridSize.y + 2), 2);
        if (RecursosPersistentes.instancia.numeroEquipos > 2)
        {
            SpawnTeam(new Vector2Int(2, generadorRandom.gridSize.y - 2), RecursosPersistentes.instancia.coloresEquipos[3].myterial, 3, new Vector2Int(1, generadorRandom.gridSize.y - 1));
            SpawnDecorationFromTeam(new Vector2Int(- 2, generadorRandom.gridSize.y + 2), 3);
            if (RecursosPersistentes.instancia.numeroEquipos > 3)
            {
                SpawnTeam(new Vector2Int(generadorRandom.gridSize.x - 2, 2), RecursosPersistentes.instancia.coloresEquipos[4].myterial, 4, new Vector2Int(generadorRandom.gridSize.x - 2, 0));
                SpawnDecorationFromTeam(new Vector2Int(generadorRandom.gridSize.x + 2, - 2), 4);
            }
        }

    }

    public virtual void SpawnGraves()
    {
        if (decorations == null)
        {
            if (DecorationPlace.instance == null)
            {
                decorations = FindObjectOfType<DecorationPlace>().GetComponent<DecorationPlace>();
            }
            else
            {
                decorations = DecorationPlace.instance;
            }
        }
        if (decorations != null)
        {
            decorations.CreateGraveyard(new Vector2Int(-3, -2), new Vector2Int(0, generadorRandom.gridSize.y), 0);
            decorations.CreateGraveyard(new Vector2Int(generadorRandom.gridSize.x + 3, generadorRandom.gridSize.x + 2), new Vector2Int(0, generadorRandom.gridSize.y), 1);
            decorations.CreateGraveyard(new Vector2Int(0, generadorRandom.gridSize.x), new Vector2Int(-3, -2), 2);
            decorations.CreateGraveyard(new Vector2Int(0, generadorRandom.gridSize.x), new Vector2Int(generadorRandom.gridSize.y + 3, generadorRandom.gridSize.y + 2), 3);
            //decorations.Register(team, RecursosPersistentes.instancia.WinCondition, UtilytiClass.GetPositionFromHexFromCordinate(coordenates.x, coordenates.y));
        }
    }

    public virtual void SpawnDecorationFromTeam(Vector2Int coordenates, int team)
    {
        if (decorations == null)
        {
            if (DecorationPlace.instance == null)
            {
                decorations = FindObjectOfType<DecorationPlace>().GetComponent<DecorationPlace>();
            }
            else
            {
                decorations = DecorationPlace.instance;
            }
        }if(decorations!= null)
        {
            decorations.Register(team, RecursosPersistentes.instancia.maxPoints, UtilytiClass.GetPositionFromHexFromCordinate(coordenates.x, coordenates.y));
        }
        
    }

    public virtual void ShowPoints()
    {
        ShowMe(1);
        ShowMe(2);
        if (RecursosPersistentes.instancia.numeroEquipos > 2)
        {
            ShowMe(3);
            if (RecursosPersistentes.instancia.numeroEquipos > 3)
            {
                ShowMe(4);
            }
        }
    }

    public virtual void ShowMe(int equipo)
    {
        if(teamShower)teamShower.UpdatePointsFlag(equipo,RecursosPersistentes.instancia.coloresEquipos[equipo].bandera, RecursosPersistentes.instancia.coloresEquipos[equipo].factionIcon);
        if(teampointsShower)teampointsShower.UpdatePoints(equipo, RecursosPersistentes.instancia.diccionarioEquipos[equipo].points);
    
        UpdateTokens(equipo);
    }

    public virtual void UpdateTokens(int team)
    {
        if (decorations == null)
        {
            if (DecorationPlace.instance == null)
            {
                decorations = FindObjectOfType<DecorationPlace>()?.GetComponent<DecorationPlace>();
            }
            else
            {
                decorations = DecorationPlace.instance;
            }
        }
        if (decorations != null)
        {
            decorations.UpdateCoins(team, RecursosPersistentes.instancia.diccionarioEquipos[team].points , RecursosPersistentes.instancia.maxPoints, new Vector3 (0,0,0));
        }
    }

    public virtual void testSkill(int tested)
    {
        if (canInteract)
        {
            AudioManager.instance.Play("SFX_ButtonPress");

            if (chosenOne.myStats.puntosDeAccionActual < chosenOne.myStats.misHabilidades[tested].Cost && manageInterfaz)
            {
                manageInterfaz.Ticker(.5f);
                manageInterfaz.ActivatePrevievFiell(true,
                (float)((float)chosenOne.myStats.puntosDeAccionActual/(float)chosenOne.myStats.puntosDeAccionMaximos),
                (float)((float)chosenOne.myStats.puntosDeAccionActual/(float)chosenOne.myStats.puntosDeAccionMaximos));
                manageInterfaz.LvlPreviever.Activate(false);
                manageInterfaz.FeedBacker(tested);
            }
            else{
                manageInterfaz.ActivatePrevievFiell(true,
                (float)((float)chosenOne.myStats.puntosDeAccionActual/(float)chosenOne.myStats.puntosDeAccionMaximos),
                (float)((float)chosenOne.myStats.misHabilidades[tested].Cost/(float)chosenOne.myStats.puntosDeAccionMaximos));
                manageInterfaz.LvlPreviever.Activate(false);
                manageInterfaz.FeedBacker(tested);
            }

            foreach (HexTyle i in chosenOne.destinosDisponibles)
            {
                i.tile.CanMove(false, 0);
            }
            chosenOne.destinosDisponibles = chosenOne.myStats.misHabilidades[tested].HabilidadCheck(chosenOne);
            float cont = 0;
            foreach (HexTyle i in chosenOne.destinosDisponibles)
            {
                i.tile.CanMove(true, cont*.05f);
                cont += 1;
            }
            ShowSkillDescription(tested);
        } 
    }

    private void ShowSkillDescription(int slot)
    {
        var buttons = manageInterfaz.botonses.skills;
        if (slot < 0 || slot >= buttons.Length || !buttons[slot] || !buttons[slot].thisButton)
        {
            bloqueExplicacion.SetActive(false);
            return;
        }

        var skill = chosenOne.myStats.misHabilidades[slot];
        var names = skill.DevolverNombre(chosenOne);
        var descriptions = skill.DevolverTexto(chosenOne);
        var localized = new LenguageTexts[descriptions.Length];
        for (int i = 0; i < descriptions.Length; i++)
        {
            var entry = descriptions[i];
            string title = names.Where(name => name.lenguage == entry.lenguage)
                .Select(name => name.description).FirstOrDefault();
            string body = (entry.description ?? "").Replace("<color=blue>", "<color=#39DBEC>");
            localized[i] = new LenguageTexts {
                lenguage = entry.lenguage,
                description = $"<b>{title}</b>\n{body}"
            };
        }

        skillsDescription.LoadOptions(localized, "");
        bloqueExplicacion.SetActive(true);
        var label = skillsDescription.targetText;
        label.enableAutoSizing = false;
        label.fontSize = 22f;
        label.color = new Color32(250, 235, 202, 255);
        label.alignment = TextAlignmentOptions.TopLeft;
        label.enableWordWrapping = true;
        const float width = 360f;
        float height = label.GetPreferredValues(label.text, width - 40f, Mathf.Infinity).y + 38f;
        var panel = (RectTransform)bloqueExplicacion.transform;
        var button = (RectTransform)buttons[slot].thisButton.transform;
        panel.pivot = new Vector2(0, 0);
        panel.sizeDelta = new Vector2(width, height);
        panel.position = button.TransformPoint(new Vector3(button.rect.center.x - 68f, button.rect.yMax + 5f, 0));
        var textRect = label.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(20, 21);
        textRect.offsetMax = new Vector2(-20, -12);
    }

    public virtual void Evolve()
    {
        if (canInteract)
        {
            if (chosenOne)
            {
                AudioManager.instance.Play("SFX_ButtonPress");
                foreach (HexTyle i in chosenOne.destinosDisponibles)
                {
                    i.tile.CanMove(false, 0);
                }
                bloqueExplicacion.SetActive(false);
                chosenOne.Evolve();
            }
            SelectUnit(chosenOne);
        }
    }
    public virtual void SpawnTeam(Vector2Int casilleroInicial, Material materialEquipo, int team, Vector2Int spawnUnicPosition)
    {
        RecursosPersistentes.instancia.MakeTeam(team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].isPlayer);
        SpawnForNow(new Vector2Int(casilleroInicial.x, casilleroInicial.y), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team-1].unidades[0], RecursosPersistentes.instancia.equiposTraspaso[team - 1].isPlayer);
        SpawnForNow(new Vector2Int(casilleroInicial.x - 1, casilleroInicial.y), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[1], RecursosPersistentes.instancia.equiposTraspaso[team - 1].isPlayer);
        SpawnForNow(new Vector2Int(casilleroInicial.x, casilleroInicial.y - 1), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[2], RecursosPersistentes.instancia.equiposTraspaso[team - 1].isPlayer);
        SpawnForNow(new Vector2Int(casilleroInicial.x - 1, casilleroInicial.y - 1), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[3], RecursosPersistentes.instancia.equiposTraspaso[team - 1].isPlayer);
        if(RecursosPersistentes.instancia.equiposTraspaso[team - 1].myKingdom) if (RecursosPersistentes.instancia.equiposTraspaso[team - 1].myKingdom.factionUnit) SpawnForNow(spawnUnicPosition, materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].myKingdom.factionUnit, RecursosPersistentes.instancia.equiposTraspaso[team - 1].isPlayer);
    }

    public virtual void SpawnForNow(Vector2Int casilla, Material myterial, int team, TiposFichas thisToken, bool isPlayer)
    {
        if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            RecursosPersistentes.instancia.MakeTeam(team, isPlayer);
            
        }

        Vector3Int pos = UtilytiClass.offSetToCube(casilla);
        GameObject b = SpawnToken(tiles[pos], thisToken);
        
        
        FichaEnMapa f = b.GetComponent<FichaEnMapa>();
        f.myTile = tiles[pos];
        f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(thisToken, 1);
        f.team = team;
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            f.swampSkin(f.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[team].myKingdom, null, false);
        }
        else
        {
            f.swampSkin(f.myStats.miOrigen, null, null, false);
        }
        f.SwampModelBase(f.myStats.miOrigen/*, myterial*/);
        f.UpdateMyBars();
        tiles[pos].objectOverMe = f;
        tiles[pos].GetCatched(team, 0);
        f.transform.position = f.myTile.transform.position + f.myTile.tile.unitPosition.position;
        //f.transform.position = f.myTile.transform.position + new Vector3(0, .3f, 0);

        RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Add(f);
    }

    public virtual bool CheckWin(Condition checkCondition)
    {
        int asister = 0;
        foreach (WinCondition condition in RecursosPersistentes.instancia.winCondition)
        {
            int innerAsister = condition.CheckWinCondition(checkCondition);
            if (innerAsister != 0) asister = innerAsister;
        }

        if (asister != 0)
        {
            foreach (FichaEnMapa i in RecursosPersistentes.instancia.diccionarioEquipos[asister].unidades)
            {
                if (i != null)
                {
                    RecursosPersistentes.instancia.winer = i.team;
                    if (victoryFeedBack)
                    {
                        victoryFeedBack.UpdateWiner(i.team);
                        return true;
                    }
                    else
                    {
                        RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
                    }

                }
            }
        }
        return false;


    }

    public virtual void EndTurn()
    {
        if (canInteract | !(RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer))
        {
            if (feedBackCantPassForNow) feedBackCantPassForNow.CloseFeedBack();
            slotSelection = -1;
            tiler.gameObject.SetActive(false);
            bloqueExplicacion.SetActive(false);
            UnSelectUnit(null);

            {
                manageInterfaz.ActiveSkillWindow(chosenOne, false);
            }
            CheckWin(Condition.KillTHemAll);

            currentTurn += 1;
            if (currentTurn > RecursosPersistentes.instancia.numeroEquipos)
            {

                PlayActions(0); checkAllPlatPoints(0); PlayBeginingAction(0);
                UseIa(0);
                GameEvents thisEvent = eventManager.EventTime(RecursosPersistentes.instancia.eventsForGame, RecursosPersistentes.instancia.eventRate);
                if (thisEvent) { thisEvent.PlayEvent(this); if (eventMesage) eventMesage.LoadMesage(thisEvent); }
                currentTurn = 1;
            }
            if (RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null).Any()) { PlayActions(currentTurn); checkAllPlatPoints(currentTurn); PlayBeginingAction(currentTurn); };
            CheckWin(Condition.KillTHemAll);
            while (!RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null).Any())
            {
                currentTurn += 1;
                if (currentTurn > RecursosPersistentes.instancia.numeroEquipos)
                {
                    PlayActions(0); checkAllPlatPoints(0); PlayBeginingAction(0);
                    UseIa(0);
                    GameEvents thisEvent = eventManager.EventTime(RecursosPersistentes.instancia.eventsForGame, RecursosPersistentes.instancia.eventRate);
                    if (thisEvent) thisEvent.PlayEvent(this);
                    currentTurn = 1;
                }
                if (RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null).Any()) { PlayActions(currentTurn); checkAllPlatPoints(currentTurn); PlayBeginingAction(currentTurn); };
                CheckWin(Condition.KillTHemAll);
            }
            
            /*foreach (FichaEnMapa i in fichasFiltradas)
            {
                i.MyturnAction();
                i.UpdateMyBars();
            }*/
            manageInterfaz.ChangeActiveFlag(currentTurn);
            RecursosPersistentes.instancia.glowingMaterial.SetColor("_ColorTeam", RecursosPersistentes.instancia.coloresEquipos[currentTurn].myShinyColor);
            RollTiles();
            canInteract = true;
            if (levelConfirmer != null) levelConfirmer.gameObject.SetActive(false);
            if (cardManager == null) cardManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
            if (cardManager != null)
            {
                
                cardManager.NewTurnUpdate();
            }

            UpdateMarkets();
            if (!RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer) { UseIa(currentTurn); }
            else
            {
                MoveCamaraAnimated(currentTurn);
            }
        }
        else
        {
            if (!canInteract)
            {
                if (feedBackCantPassForNow) feedBackCantPassForNow.Alarm();
            }
        }
    }

    public void PlayActions(int team)
    {
        List<FichaEnMapa> fichasFiltradas = new List<FichaEnMapa>();
        foreach (HexTyle h in tiles.Values)
        {
            if (h) if (h.objectOverMe) if (h.objectOverMe.team == team) fichasFiltradas.Add(h.objectOverMe);
        }
        
        foreach (FichaEnMapa i in fichasFiltradas)
        {
            i.MyturnAction();
            i.UpdateMyBars();
        }
    }

    public void MoveCamaraAnimated(int team)
    {
        if (myCamera == null)
        {
            myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
        }
        if (myCamera != null)if(RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            var fichas = RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Where(ficha => ficha)
                    .Where(ficha => ficha.team == team);


            if (fichas.Any())
            {
                Vector3 targetPlace = new Vector3(0, 0, 0);
                foreach (FichaEnMapa f in fichas)
                {
                    targetPlace += f.transform.position;
                }
                targetPlace = targetPlace / fichas.Count();

                myCamera.AnimationForChangeTurn(targetPlace);
            }
        }
    }

    public void MoveCameraToUnit(FichaEnMapa target)
    {
        if (!target) return;
        if (!myCamera)
        {
            myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
            if (!myCamera) return;
        }
        
        
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(target.team))
        {
            myCamera.AnimationForChangeTurn(target.transform.position);
        }
    }

    public void MoveCameraToCoordinates(Vector2Int target)
    {
        
        Vector3Int pos = UtilytiClass.offSetToCube(target);
        if (tiles.ContainsKey(pos))
        {
            if (!myCamera)
            {
                myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
                if (!myCamera) return;
            }
            myCamera.AnimationForChangeTurn(tiles[pos].transform.position);
        }

    }

    public virtual void RollTiles()
    {
        if (RecursosPersistentes.instancia.probabilidadSpawn > 0) if (RecursosPersistentes.instancia.probabilidadSpawn >= UnityEngine.Random.Range(0, 100))
        {
            var asister = tiles.Values.Where(espacio => espacio != null).Where(espacio => espacio.objectOverMe == null).Where(espacio => !espacio.accionesCaptura.Where(espa => espa != null).Any()).Where(espacio => espacio.tile.reactiveActions.Where(espa => espa != null).Any()).ToList();
                if (asister.Any())
                {
                    HexTyle he = RouletSistem.ChoseTile(asister);//asister[UnityEngine.Random.Range(0, asister.Count)];
                    var ast = he.tile.reactiveActions.Where(espacio => espacio !=null).ToArray();
                    GetCatchedActionBlock curretnToSpawn = RouletSistem.ChoseSlot(ast);
                    //he.updateTile(ast[UnityEngine.Random.Range(0, ast.Length)]);
                    if (curretnToSpawn)
                    he.AddCatcheddAction(curretnToSpawn);
                }
        }
        
    }

    public virtual void PlayBeginingAction(int val)
    {
        var asistent = tiles.Values.Where(x => x.ownewr == val);
        int colector = 0;
        foreach (HexTyle i in asistent)
        {
            colector += i.tile.EndTurnAction();
        }
        StartCoroutine(DisplayGolden(colector));
    }

    public virtual void checkAllPlatPoints(int val)
    {
        StopAllCoroutines();
        ShowPoints();
        
        foreach (HexTyle i in tiles.Values)
        {
            if (i.objectOverMe != null) i.objectOverMe.ResetBuff();
        }

        foreach (HexTyle i in tiles.Values)
        {
            i.tile.StopAllCoroutines();
            i.tile.myOwnewColor.material = RecursosPersistentes.instancia.coloresEquipos[i.ownewr].myterial;
            if (i.objectOverMe != null)
            {
                i.tile.EverAction();
                //Debug.Log(i);
                i.objectOverMe.AllTurnAction(val);
            }
        }
    }

    public IEnumerator DisplayGolden(int gold)
    {
        
        yield return new WaitForSeconds(1f);
        ShowPoints();
    }

    public virtual void UpdatePoints(int team, int amount)
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            BloqueDiccionario newDic = RecursosPersistentes.instancia.diccionarioEquipos[team];
            newDic.points += amount;
            RecursosPersistentes.instancia.diccionarioEquipos[team] = newDic;
        }
        if (myMarket) myMarket.UpdateCanBuy();
        ShowPoints();
    }

    public virtual void OnHighlightTile(HexTyle tile)
    {
        NewChose(tile);

    }

    public virtual void NewChose(HexTyle tile)
    {
        if (canInteract)
        {
            if (selector != null) selector.transform.position = tile.transform.position;
            if (highlight != null) highlight.transform.position = tile.transform.position;
            tiler.GetCalled(tile);
            bloqueExplicacion.SetActive(false);

            if (chosenOne != null)
            {
                if (System.Array.IndexOf(chosenOne.destinosDisponibles, tile) != -1)
                {
                    PlaySkill(tile);
                    if (chosenOne.myStats.puntosDeAccionActual < chosenOne.chosenSkill.Cost && manageInterfaz)
                    {
                        manageInterfaz.Ticker(.5f);
                        manageInterfaz.ActivatePrevievFiell(true,
                        (float)((float)chosenOne.myStats.puntosDeAccionActual/(float)chosenOne.myStats.puntosDeAccionMaximos),
                        (float)((float)chosenOne.myStats.puntosDeAccionActual/(float)chosenOne.myStats.puntosDeAccionMaximos));
                    }else{
                        manageInterfaz.ActivatePrevievFiell(true,
                        (float)((float)chosenOne.myStats.puntosDeAccionActual/(float)chosenOne.myStats.puntosDeAccionMaximos),
                        (float)((float)chosenOne.chosenSkill.Cost/(float)chosenOne.myStats.puntosDeAccionMaximos));
                    }
                }
                else
                {
                    SelectUnit(tile.objectOverMe);
                    manageInterfaz.ActivatePrevievFiell(false, 0, 0);
                }
            }
            else
            {
                SelectUnit(tile.objectOverMe);
                manageInterfaz.ActivatePrevievFiell(false, 0, 0);
                
            }
        }
        else
        {
            if (currentCard != null)
            {
                currentCard.PlayAction(tile);
            }
            else
            {
                //canInteract = true;
            }
        }
    }

    public virtual void PlaySkill(HexTyle tile)
    {
        manageInterfaz.LvlPreviever.Activate(false);
        chosenOne.chosenSkill.Habilidad(chosenOne, tile);
        UpdateSelect();
    }

    public virtual void SelectUnit(FichaEnMapa chesen)
    {
        manageInterfaz.FeedBacker(-1);
        manageInterfaz.LvlPreviever.Activate(false);
        UnSelectUnit(chesen);
        chosenOne = chesen;
        ChangeIcon(chesen);

        

        

        if (chesen)
        {
            
            manageInterfaz.ActivateData(chesen, true);
            manageInterfaz.ActiveSkillWindow(chesen, chesen.CanActNow());
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(chesen.team))
            {
                if (RecursosPersistentes.instancia.diccionarioEquipos[chesen.team].isPlayer)
                {
                    if(chesen.team == currentTurn) MoveCameraToUnit(chesen);
                }
            }
            //chosenOne.MoveMeUP((chosenOne.myTile.transform.position), upDawnTime);
        }  
    }

    public virtual void UnSelectUnit(FichaEnMapa chesen)
    {
        bloqueExplicacion.SetActive(false);
        manageInterfaz.LvlPreviever.Activate(false);
        clearWay();
        manageInterfaz.ActiveSkillWindow(chesen, false);
        manageInterfaz.ActivateData(chesen, false);
        if (chosenOne)
        {
            if (chosenOne != chesen)
            {
                Vector3 asister = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                if (chosenOne.myTile.tile.unitPosition) asister = chosenOne.myTile.tile.unitPosition.position;
                chosenOne.MoveMeDown(asister, upDawnTime);

            }
            
            chosenOne.chosenSkill = null;
            foreach (HexTyle i in chosenOne.destinosDisponibles)
            {
                i.tile.CanMove(false, 0);
            }
            chosenOne.destinosDisponibles = new HexTyle[0];
            chosenOne = null;
        }
    }

    public virtual void UpdateSelect()
    {
        manageInterfaz.LvlPreviever.Activate(false);
        clearWay();
        if (chosenOne)
        {
            foreach (HexTyle i in chosenOne.destinosDisponibles)
            {
                i.tile.CanMove(false, 0);
            }
            chosenOne.destinosDisponibles = new HexTyle[0];
            manageInterfaz.ActivateData(chosenOne, true);
            if (chosenOne.chosenSkill != null)
            {
                if (chosenOne.chosenSkill.CanUseMe(chosenOne))
                {
                    chosenOne.destinosDisponibles = chosenOne.chosenSkill.HabilidadCheck(chosenOne);
                    float cont = 0;
                    foreach (HexTyle i in chosenOne.destinosDisponibles)
                    {
                        i.tile.CanMove(true, cont * .03f);
                        cont += 1;
                    }
                    ShowSkillDescription(Array.IndexOf(chosenOne.myStats.misHabilidades, chosenOne.chosenSkill));
                }//if (chosenOne.myStats.puntosDeAccionActual <= 0) chosenOne.particulaEnergia.SetActive(false);
            }
            manageInterfaz.ActiveSkillWindow(chosenOne, chosenOne.CanActNow());

        }
        
    }

    

    public virtual void ChangeIcon(FichaEnMapa chosen)
    {
        if (chosen)
        {
            if (manageInterfaz)
            {
                manageInterfaz.ActivateData(chosen, true);
            }
        }
        else
        {
            manageInterfaz.ActivateData(null, false);
        }
    }

    public virtual void OnSelectTile(HexTyle tile)
    {
        selector.transform.position = tile.transform.position;
    }
    public virtual List<HexTyle> GetNeighboregs(HexTyle tile)
    {
        List<HexTyle> neighborgs = new List<HexTyle>();
        Vector3Int[] neighborgsCoordinates = new Vector3Int[]
        {
            new Vector3Int(1,-1,0),
            new Vector3Int(1, 0, -1),
            new Vector3Int(0, -1, 1),
            new Vector3Int(0, 1, -1),
            new Vector3Int(-1, 0, 1),
            new Vector3Int(-1, 1, 0)
        };

        foreach (Vector3Int neighborgsCoordinate in neighborgsCoordinates)
        {
            Vector3Int tileCoord = tile.cubeCoordinate;
            if (tiles.TryGetValue(tileCoord + neighborgsCoordinate, out HexTyle neighbour))
            {
                neighborgs.Add(neighbour);
            }
        }
        return neighborgs;
    }

    public virtual void RegisterTile(HexTyle tile)
    {
        tiles.Add(tile.cubeCoordinate, tile);
    }

    public virtual void AsistenteParaMostrar(FichaEnMapa fichaEncontrada)
    {
        if (fichaEncontrada != null)
        {
            
            tiler.gameObject.SetActive(false);
            bloqueExplicacion.SetActive(false);
            
            if (chosenOne != null)
            {
                foreach (HexTyle i in chosenOne.destinosDisponibles)
                {
                    i.tile.CanMove(false, 0);
                }
                if (chosenOne != null) chosenOne.transform.position = chosenOne.myTile.tile.unitPosition.position;
            }

            {
                manageInterfaz.ActiveSkillWindow(chosenOne, false);
            }

            if (chosenOne != null)
            {
                chosenOne.chosenSkill = null;
                chosenOne.destinosDisponibles = new HexTyle[0];
            }
            chosenOne = null;
            SelectUnit(fichaEncontrada);
            

            chosenOne = fichaEncontrada;

            if (chosenOne != null) SendHimUp(chosenOne);//chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.6f, 0);
            manageInterfaz.ActiveSkillWindow(chosenOne, true);

        }
    }

    public virtual void clearWay()
    {
        foreach(HexTyle tile in way)
        {
            tile.tile.wayUpdate(false);
            

        }
        skillHex = null;
        way = new HexTyle[0];
    }

    public virtual void updateWay(HexTyle tile)
    {
        if (canInteract)
        {
            
            
            if (skillHex != tile)
            {
                int asister = 0;
                clearWay();
                if (chosenOne) if (chosenOne.chosenSkill) if (System.Array.IndexOf(chosenOne.destinosDisponibles, tile) != -1)
                        {
                        skillHex = tile;
                        way = chosenOne.chosenSkill.ReturnWay(chosenOne, tile);
                        }
                foreach (HexTyle target in way)
                {
                    asister += target.tile.wayUpdate(true);
                }
                if (chosenOne) if (chosenOne.chosenSkill) if (chosenOne.chosenSkill.skillKind.move)
                        {

                            //Debug.Log("was HereTesting");
                            if (asister + RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].myCards.Where(slot => slot).Count() > RecursosPersistentes.instancia.mercados)
                            {

                                if (cardManager) { cardManager.CardExesAlarm(); }
                            }
                        }
                
            }
        }
            
    }

    public void OpenMarket()
    {
        if (canInteract | !(RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer))
        {
            if (myMarket) myMarket.ActivateMarket();
        }
    }

    public virtual void Update()
    {
        if (canInteract | !(RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer))
        {
            
            if (Input.GetKeyDown(RecursosPersistentes.instancia.Controls.lowestUnit))
            {
                slotSelection += 1;
                var fichas = RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null)
                    .Where(ficha => ficha.team == currentTurn && ficha.myStats.puntosDeAccionActual > 0);
                if (fichas.Any())
                {
                    if (!fichas.Skip(slotSelection).Any())
                    {
                        slotSelection = 0;
                    }
                    var fichaEncontrada = fichas.Skip(slotSelection)
                    .FirstOrDefault();
                    if (fichaEncontrada != null)
                    {
                        if (myCamera == null)
                        {
                            myCamera = FindObjectOfType<CamaraControlObject>().GetComponent<CamaraControlObject>();
                        }
                        if (myCamera != null)
                        {
                            SelectUnit(fichaEncontrada);
                            //myCamera.transform.position = new Vector3(fichaEncontrada.transform.position.x, myCamera.transform.position.y, fichaEncontrada.transform.position.z);
                        }
                    }
                } 
            }
            if (Input.GetKeyDown(RecursosPersistentes.instancia.Controls.market))
            {
                if (myMarket) myMarket.ActivateMarket(); ;
            }
            if (Input.GetKeyDown(RecursosPersistentes.instancia.Controls.pasarTurno))
            {
                EndTurn();
            }
            if (chosenOne != null)
            {
                if (!chosenOne.isUp) SendHimUp(chosenOne);

                if (!chosenOne.characterModel)
                {
                    chosenOne.Rotar();
                    
                }
                else
                {
                    if (!chosenOne.characterModel.myAnimator)
                    {
                        chosenOne.Rotar();
                    }
                    else
                    {
                        if (chosenOne.characterModel.IsStatic())
                        {
                            chosenOne.Rotar();
                        }
                    }
                }    
            }
        }
        
    }


    public virtual void UseIa(int iaTeam)
    {
        TileManager.instance.canInteract = false;
        foreach (HexTyle h in tiles.Values.Where(x => x).Where(x => x.objectOverMe).Where(x => x.objectOverMe.team == iaTeam))
        {
            h.objectOverMe.ResetActionPoints();
        }

        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(iaTeam))
        {
            runBuyCards(iaTeam);
        }
        else
        {
            IAUnitWork(iaTeam);
        }
        coorrutineWaitForIA = StartCoroutine(CoorrutineWait(iaTeam));
        if (RecursosPersistentes.instancia) if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(iaTeam)) if (RecursosPersistentes.instancia.diccionarioEquipos[iaTeam].myCards.Where(slot => slot).Count() >= RecursosPersistentes.instancia.mercados) IADischartCards(iaTeam);
    }

    public bool runCards(int team)
    {
        bool returner = false;
        Card asistentCard = null;
        foreach (Card c in RecursosPersistentes.instancia.diccionarioEquipos[team].myCards)
        {
            if (c) if (c.IACheck())
                {
                    returner = true;
                    asistentCard = c;
                }
        }

        while (asistentCard)
        {
            asistentCard.IAPlayAction(tiles.Values.ToArray(), team);
            asistentCard = null;
            foreach (Card c in RecursosPersistentes.instancia.diccionarioEquipos[team].myCards)
            {
                if (c) if (c.IACheck())
                    {
                        asistentCard = c;
                    }
            }
        }

        if (returner)
        {
            return runBuyCards(team);
        }
        else
        {
            return IAUnitWork(team);
        }
    }

    public bool runBuyCards(int team)
    {
        //bool returner = false;

        foreach (MarketSlot m in myMarket.slots)
        {
            if (m)if(m.card.card) if (m.CanBuy(m.card))
            {
                        m.BuyCard();
                        //returner = true;
            }
        }
        return runCards(team);
    }

    public bool IAUnitWork(int team)
    {
        bool returner = false;
        foreach (HexTyle h in tiles.Values.Where(x => x).Where(x => x.objectOverMe).Where(x => x.objectOverMe.team == team))
        {
            if (h.objectOverMe.IAWorking()) returner = true;
        }
        if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team)) { return false; }
        if (returner)
        {
            return runCards(team);
        }
        else
        {
            return returner;
        }
        
    }

    public void JustMooveIa(int team)
    {
        foreach (HexTyle h in tiles.Values.Where(x => x).Where(x => x.objectOverMe).Where(x => x.objectOverMe.team == team))
        {
            h.objectOverMe.IAWorking();
        }
    }

    public void IADischartCards(int team)
    {
        if (!cardManager) cardManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (!cardManager) return;
        Card asistentCard = null;
        foreach (Card c in RecursosPersistentes.instancia.diccionarioEquipos[team].myCards)
        {
            if (c) if (c.canDischard)
                {
                    asistentCard = c;
                }
        }

        while (asistentCard)
        {
            cardManager.RemoveCard(asistentCard, team);
            asistentCard = null;
            foreach (Card c in RecursosPersistentes.instancia.diccionarioEquipos[team].myCards)
            {
                if (c) if (c.canDischard)
                    {
                        asistentCard = c;
                    }
            }
        }
    }

    public void OnDisable()
    {
        
        StopCoroutine(coorrutineWaitForIA);
        if (IA != 0 && !(RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer))
        {
            EndTurn();
        }
    }

    public IEnumerator CoorrutineWait(int iaTeam)
    {
        if (!CheckWin(Condition.KillTHemAll))
        {
            yield return new WaitForSeconds(1);
            TileManager.instance.canInteract = true;
            IA = iaTeam;
            if (iaTeam != 0)
            {

                EndTurn();
            }
        }
        
    }

    public void solution()
    {
        if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(currentTurn)) return;
        if (!RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].isPlayer) { UseIa(currentTurn); }
        else
        {
            MoveCamaraAnimated(currentTurn);
        }
    }

    public void SendHimUp(FichaEnMapa unit)
    {
        {
            Vector3 vector = unit.transform.position + new Vector3(0, 0.3f, 0);
            if (unit.myTile.tile.unitPosition) { vector = unit.myTile.tile.unitPosition.position; }
            unit.MoveMeUP(vector, upDawnTime);
        }
    }

    public virtual void OnDeathActionGeneral(FichaEnMapa unit){
        if(CheckWin(Condition.KillTHemAll)){
            EndTurn();
        }
    }

}
