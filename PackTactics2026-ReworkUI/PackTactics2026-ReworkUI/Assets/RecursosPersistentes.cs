using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public struct BloqueDiccionario
{
    public List<FichaEnMapa> unidades;
    public bool isAlive;
    public int points;
    public string nombreEquipo;
    public List<Card> myCards;
    public bool isPlayer;
    public Kingdoms myKingdom;
    public bool[] alais;
}

[System.Serializable]
public struct Colorin
{
    public Material myterial;
    public Sprite bandera;
    public Sprite factionIcon;
    public Sprite icono;
    public Color myColor;
    public Color myShinyColor;
    public Color modifiedUnitColor;
    public Color textColor;

}

[System.Serializable]
public struct MakeNatureObstacles
{
    public Tile[] posibleSpawn;
    public TiposFichas token;
    public int maxObstacles;
}

[System.Serializable]
public struct MakeTileRate
{
    public Tile tile;
    public int rate;
}

[System.Serializable]
public struct EventRater
{
    public GameEvents chosenEvent;
    public int choseRate;
}

[System.Serializable]
public struct TeamData
{
    public TiposFichas[] unidades;
    public Colorin teamColor;
    public string icon;
    public string nombreEquipo;
    public bool isPlayer;
    public Kingdoms myKingdom;
    public bool[] alais;
}

[System.Serializable]
public enum Lenguage{
    Espaniol = 0,
    inglish = 1
}
[System.Serializable]
public struct LenguageTexts{
    public Lenguage lenguage;

    public string description;
}

public class RecursosPersistentes : MonoBehaviour
{
    public float rice;

    public TiposFichas unidadDefault;

    public static RecursosPersistentes instancia;

    //public CreatureDex monsterDex;
    public MoveDex moveDex;
    public DexFichas fichasDex;
    public ImputManager Controls;
    public CreadorFichas maker;
    public MakeTileRate[] posiblesTilesParaPartido;
    public GameObject fichaDefault;
    public Colorin[] coloresEquipos = new Colorin[5];
    [Range(2, 4)] public int numeroEquipos = 2;

    public Dictionary<int, BloqueDiccionario> diccionarioEquipos = new Dictionary<int, BloqueDiccionario>();


    public List<EstadisticasFichasEspecificas> misFichas;
    public int money;
    public int maxPoints;

    public int winer = 0;

    public Vector2Int size;

    public PasoDeScena scenManager;

    public MakeNatureObstacles[] myObstacles;

    public TeamData[] equiposTraspaso;

    public int specialPoints;
    public int guardians;



    public Material glowingMaterial;

    public int mercados = 0;

    public int probabilidadSpawn = 0;

    public int eventRate = 0;
    public EventRater[] eventsForGame;

    public List<WinCondition> winCondition = new List<WinCondition>();

    public TutorialStep Campain;

    public PlayerResourses playerGeneralResourses;

    public Dex generalDex;

    public Lenguage myLenguage;

    public void Awake()
    {
        if (!instancia)
        {
            instancia = this;
            DontDestroyOnLoad(gameObject);
            //mySave.LoadGame();
            Cursor.lockState = CursorLockMode.Confined;
            if (playerGeneralResourses) { playerGeneralResourses.LoadData(); TestSkinSistem();}
        }
        else
        {
            if (instancia != this)
            {
                instancia.ConfirmWinCondition();
                Destroy(gameObject);
            }
        }
        ConfirmWinCondition();
    }


    public void TestSkinSistem()
    {
        for (int i = 0; i < 4; i++)
        {
            playerGeneralResourses.UpdateColor(i, i);
            playerGeneralResourses.UpdateColor(i, i);
            playerGeneralResourses.UpdateColor(i, i);
            playerGeneralResourses.UpdateColor(i, i);
        }
        for(int i = 0; i < 7; i++)
        {
            playerGeneralResourses.UpdateTiles(i, true);
        }
        for (int i = 0; i < 7; i++)
        {
            playerGeneralResourses.UpdateEvents(i, true);
        }
        for (int i = 0; i < 3; i++)
        {
            playerGeneralResourses.UpdateDecorations(i, true);
        }

    }

    public void ConfirmWinCondition()
    {
        winCondition = winCondition.Where(win => win == true).ToList();
        if (!winCondition.Any())
        {
            winCondition.Add(this.gameObject.AddComponent<KillThemAll>());
        }
    }

    public void MakeTeam(int team, bool user)
    {
        BloqueDiccionario newteam;
        newteam.unidades = new List<FichaEnMapa>();
        newteam.isAlive = true;
        newteam.points = 0;
        newteam.nombreEquipo = RecursosPersistentes.instancia.equiposTraspaso[team - 1].nombreEquipo;
        newteam.myCards = new List<Card>();
        newteam.isPlayer = user;
        newteam.myKingdom = RecursosPersistentes.instancia.equiposTraspaso[team - 1].myKingdom;
        newteam.alais = RecursosPersistentes.instancia.equiposTraspaso[team - 1].alais;
        RecursosPersistentes.instancia.diccionarioEquipos[team] = (newteam);
    }

    public void ResetPoints(int team)
    {
        BloqueDiccionario newteam;
        newteam.unidades = RecursosPersistentes.instancia.diccionarioEquipos[team].unidades;
        newteam.isAlive = RecursosPersistentes.instancia.diccionarioEquipos[team].isAlive;
        newteam.points = 0;
        newteam.nombreEquipo = RecursosPersistentes.instancia.diccionarioEquipos[team].nombreEquipo;
        newteam.myCards = RecursosPersistentes.instancia.diccionarioEquipos[team].myCards;
        newteam.isPlayer = RecursosPersistentes.instancia.diccionarioEquipos[team].isPlayer;
        newteam.myKingdom = RecursosPersistentes.instancia.diccionarioEquipos[team].myKingdom;
        newteam.alais = RecursosPersistentes.instancia.diccionarioEquipos[team].alais;
        RecursosPersistentes.instancia.diccionarioEquipos[team] = (newteam);
    }

    public void ResetCards(int team)
    {
        BloqueDiccionario newteam;
        newteam.unidades = RecursosPersistentes.instancia.diccionarioEquipos[team].unidades;
        newteam.isAlive = RecursosPersistentes.instancia.diccionarioEquipos[team].isAlive;
        newteam.points = RecursosPersistentes.instancia.diccionarioEquipos[team].points;
        newteam.nombreEquipo = RecursosPersistentes.instancia.diccionarioEquipos[team].nombreEquipo;
        newteam.myCards = new List<Card>();
        newteam.isPlayer = RecursosPersistentes.instancia.diccionarioEquipos[team].isPlayer;
        newteam.myKingdom = RecursosPersistentes.instancia.diccionarioEquipos[team].myKingdom;
        newteam.alais = RecursosPersistentes.instancia.diccionarioEquipos[team].alais;
        RecursosPersistentes.instancia.diccionarioEquipos[team] = (newteam);
    }

    public void SetTeamPolitics(int team, bool[] politics)
    {
        BloqueDiccionario newteam;
        newteam.unidades = RecursosPersistentes.instancia.diccionarioEquipos[team].unidades;
        newteam.isAlive = RecursosPersistentes.instancia.diccionarioEquipos[team].isAlive;
        newteam.points = RecursosPersistentes.instancia.diccionarioEquipos[team].points;
        newteam.nombreEquipo = RecursosPersistentes.instancia.diccionarioEquipos[team].nombreEquipo;
        newteam.myCards = RecursosPersistentes.instancia.diccionarioEquipos[team].myCards;
        newteam.isPlayer = RecursosPersistentes.instancia.diccionarioEquipos[team].isPlayer;
        newteam.myKingdom = RecursosPersistentes.instancia.diccionarioEquipos[team].myKingdom;
        newteam.alais = politics;
        RecursosPersistentes.instancia.diccionarioEquipos[team] = (newteam);
    }

}

public interface ITranslate{
    public void Translate();
}
