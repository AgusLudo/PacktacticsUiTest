using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using TMPro;

public class SpecialManagers : MonoBehaviour
{

    public RecursosPersistentes materialTesteo;
    public spawnClas formaSpawn;

    public MapChunkSpawner myMapSpawner;
    public HexGrid generadorRandom;

    public static SpecialManagers instance;

    public Dictionary<Vector3Int, HexTyle> tiles;

    public Tile specialTile;
    public Tile specialTileMenor;
    public FichaEnMapa pUnit;
    public List<HexTyle> asistenteSpawn;
    public TextMeshProUGUI displaySpecialData;

    public TiposFichas defaultGuardian;

    // Start is called before the first frame update
    public virtual void Start()
    {
        GenerarMapa();
        FindObjectOfType<especialCamaraManager>()?.iniciar();
        FindObjectOfType<camaraInicio>()?.Inicio();
    }


    public virtual void GenerarMapa()
    {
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

        if (RecursosPersistentes.instancia.specialPoints > 0) SpawnSpecial();
        TemporalSpawnUnits();
        //manageInterfaz.ChangeActiveFlag(currentTurn);
        RecursosPersistentes.instancia.glowingMaterial.SetColor("_ColorTeam", RecursosPersistentes.instancia.coloresEquipos[0].myColor);
        //SpawnMarkets();
        SpawnDecoration();
        //checkAllPlatPoints();
        /*foreach (FichaEnMapa i in RecursosPersistentes.instancia.diccionarioEquipos[currentTurn].unidades.Where(ficha => ficha != null))
        {
            i.particulaEnergia.SetActive(true);
        }*/

        //tiler.gameObject.SetActive(false);
        //StartCoroutine(asisterColor());
    }

    public void AsignarColores()
    {
        //Debug.Log(RecursosPersistentes.instancia.equiposTraspaso);
        for (int i = 0; i < RecursosPersistentes.instancia.equiposTraspaso.Length; i++)
        {
            RecursosPersistentes.instancia.coloresEquipos[i + 1] = RecursosPersistentes.instancia.equiposTraspaso[i].teamColor;

        }
    }

    public void RegisterTile(HexTyle tile)
    {
        tiles.Add(tile.cubeCoordinate, tile);
    }

    protected List<HexTyle> GetNeighboregs(HexTyle tile)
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

    public virtual void SpawnDecorationInPlace(HexTyle targetPlace, TiposFichas currentUnit)
    {
        if (targetPlace && currentUnit) if (!targetPlace.objectOverMe)
            {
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
                f.transform.position = f.myTile.tile.unitPosition.position;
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

    public void SpawnSpecial()
    {

        Vector2Int casilla = new Vector2Int((int)generadorRandom.gridSize.x / 2, (int)generadorRandom.gridSize.y / 2);
        Vector3Int pos = UtilytiClass.offSetToCube(casilla);
        tiles[pos].updateTile(specialTile);
        if (RecursosPersistentes.instancia.guardians > 0) SpawnDecorationInPlace(tiles[pos], defaultGuardian);
        foreach (HexTyle i in tiles[pos].neigbours)
        {
            i.updateTile(specialTileMenor);
        }

        if (RecursosPersistentes.instancia.specialPoints > 1)
        {
            casilla = new Vector2Int((int)generadorRandom.gridSize.x-1, (int)generadorRandom.gridSize.y-1);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], defaultGuardian);

            casilla = new Vector2Int((int)0, (int)generadorRandom.gridSize.y-1);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], defaultGuardian);

            casilla = new Vector2Int((int)generadorRandom.gridSize.x-1, (int)0);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], defaultGuardian);

            casilla = new Vector2Int((int)0, (int)0);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 1) SpawnDecorationInPlace(tiles[pos], defaultGuardian);
        }

        if (RecursosPersistentes.instancia.specialPoints > 2)
        {
            casilla = new Vector2Int((int)generadorRandom.gridSize.x / 2, (int)generadorRandom.gridSize.y-1);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], defaultGuardian);

            casilla = new Vector2Int((int)0, (int)generadorRandom.gridSize.y / 2);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], defaultGuardian);

            casilla = new Vector2Int((int)generadorRandom.gridSize.x-1, (int)generadorRandom.gridSize.y / 2);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], defaultGuardian);

            casilla = new Vector2Int((int)generadorRandom.gridSize.x / 2, (int)0);
            pos = UtilytiClass.offSetToCube(casilla);
            tiles[pos].updateTile(specialTile);
            if (RecursosPersistentes.instancia.guardians > 2) SpawnDecorationInPlace(tiles[pos], defaultGuardian);
        }
    }

    public void TemporalSpawnUnits()
    {
        RecursosPersistentes.instancia.diccionarioEquipos = new Dictionary<int, BloqueDiccionario>();
        SpawnTeam(new Vector2Int(2, 2), RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1);
        SpawnTeam(new Vector2Int(generadorRandom.gridSize.x - 2, generadorRandom.gridSize.y - 2), RecursosPersistentes.instancia.coloresEquipos[2].myterial, 2);
        if (RecursosPersistentes.instancia.numeroEquipos > 2)
        {
            SpawnTeam(new Vector2Int(2, generadorRandom.gridSize.y - 2), RecursosPersistentes.instancia.coloresEquipos[3].myterial, 3);
            if (RecursosPersistentes.instancia.numeroEquipos > 3)
            {
                SpawnTeam(new Vector2Int(generadorRandom.gridSize.x - 2, 2), RecursosPersistentes.instancia.coloresEquipos[4].myterial, 4);

            }
        }

    }

    public void SpawnTeam(Vector2Int casilleroInicial, Material materialEquipo, int team)
    {
        SpawnForNow(new Vector2Int(casilleroInicial.x, casilleroInicial.y), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[0]);
        SpawnForNow(new Vector2Int(casilleroInicial.x - 1, casilleroInicial.y), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[1]);
        SpawnForNow(new Vector2Int(casilleroInicial.x, casilleroInicial.y - 1), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[2]);
        SpawnForNow(new Vector2Int(casilleroInicial.x - 1, casilleroInicial.y - 1), materialEquipo, team, RecursosPersistentes.instancia.equiposTraspaso[team - 1].unidades[3]);
        //RecursosPersistentes.instancia.diccionarioEquipos[team].nombreEquipo = RecursosPersistentes.instancia.equiposTraspaso[team - 1].nombreEquipo;
    }

    public void SpawnForNow(Vector2Int casilla, Material myterial, int team, TiposFichas thisToken)
    {
        if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            BloqueDiccionario newteam;
            newteam.unidades = new List<FichaEnMapa>();
            newteam.isAlive = true;
            newteam.points = 0;
            newteam.nombreEquipo = RecursosPersistentes.instancia.equiposTraspaso[team - 1].nombreEquipo;
            newteam.myCards = new List<Card>();
            newteam.isPlayer = true;
            newteam.myKingdom = RecursosPersistentes.instancia.equiposTraspaso[team - 1].myKingdom;
            newteam.alais = RecursosPersistentes.instancia.equiposTraspaso[team - 1].alais;
            RecursosPersistentes.instancia.diccionarioEquipos[team] = (newteam);

        }

        Vector3Int pos = UtilytiClass.offSetToCube(casilla);
        GameObject b = Instantiate(pUnit.gameObject, tiles[pos].tile.unitPosition.position, transform.rotation);
        b.transform.SetParent(transform, true);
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
            f.swampSkin(f.myStats.miOrigen, null, null,false);
        }
        f.SwampModelBase(f.myStats.miOrigen/*, myterial*/);
        tiles[pos].objectOverMe = f;
        tiles[pos].GetCatched(team, 0);
        f.transform.position = f.myTile.transform.position + f.myTile.tile.unitPosition.position;

        RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Add(f);
    }

    public void TutorialSpawn(Vector3Int pos, Material myterial, int team, TiposFichas thisToken, int lvl, int exp)
    {
        GameObject b = Instantiate(pUnit.gameObject, tiles[pos].tile.unitPosition.position, transform.rotation);
        b.transform.SetParent(transform, true);
        FichaEnMapa f = b.GetComponent<FichaEnMapa>();
        f.myTile = tiles[pos];
        f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(thisToken, lvl);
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
        f.myStats.exp = exp;
        tiles[pos].objectOverMe = f;
        tiles[pos].GetCatched(team, 0);

        //RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Add(f);
    }

    public void SpawnMarkets()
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
                    f.swampSkin(f.myStats.miOrigen, null, null, false);
                }
                f.SwampModelBase(f.myStats.miOrigen/*, RecursosPersistentes.instancia.coloresEquipos[0].myterial*/);
                asistente.objectOverMe = f;
                asistente.GetCatched(0, 0);
                asister.RemoveAt(randomValue);
            }
        }
    }

    public void SpawnDecoration()
    {
        //Debug.Log("1");
        foreach (MakeNatureObstacles i in RecursosPersistentes.instancia.myObstacles)
        {
            asistenteSpawn = new List<HexTyle>();
            //Debug.Log("2");
            foreach (HexTyle h in tiles.Values)
            {
                //bool chequeado = false;
                //Debug.Log("3");
                /*Debug.Log(h.tile);
                foreach (Tile x in i.posibleSpawn)
                {
                    Debug.Log(x);
                }*/
                if (h != null)
                if (h.objectOverMe == null && Array.IndexOf(i.posibleSpawn, h.tileType) != -1)
                {
                    //Debug.Log("4");
                    asistenteSpawn.Add(h);
                }
            }

            for (int x = 0; x < i.maxObstacles; x++)
            {
                //Debug.Log("5");
                if (asistenteSpawn.Count > 0)
                {
                    //Debug.Log("6");
                    int randomValue = UnityEngine.Random.Range(0, asistenteSpawn.Count);
                    HexTyle asistente = asistenteSpawn[randomValue];
                    //Debug.Log($"{asistenteSpawn.Count}");
                    GameObject b = SpawnToken(asistente, i.token);
                    
                    b.transform.SetParent(transform, true);
                    FichaEnMapa f = b.GetComponent<FichaEnMapa>();
                    f.myTile = asistente;
                    f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(i.token, 1);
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

                    asistenteSpawn.RemoveAt(randomValue);
                }
            }

        }
    }
}
