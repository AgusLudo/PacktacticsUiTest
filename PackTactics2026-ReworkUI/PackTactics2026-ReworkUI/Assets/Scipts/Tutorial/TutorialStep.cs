using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;
using UnityEngine.UI;

[System.Serializable]
public struct MorficStep
{
    public Vector2Int coordinates;
    public int owner;
    public int lvl;
    public TiposFichas unit;
    public string specialName;
    public Tile tileTipe;
    public bool register;
    public AnimationManageSistem specialSkin;
}

[System.Serializable]
public struct TilesMorfer
{
    public Vector2Int firstCoordinates;
    public Vector2Int secondCcoordinates;
    public bool changeOwner;
    public int owner;
    public Tile tileTipe;
}

[System.Serializable]
public struct UnitePlace
{
    public Vector2Int coordinates;
    public int owner;
    public int lvl;
    public TiposFichas unit;
    public string specialName;
    public bool register;
    public AnimationManageSistem specialSkin;
}

[System.Serializable]
public struct DecorationForTutorial
{
    public Vector2Int firstCoordinates;
    public Vector2Int secondCcoordinates;
    public int lvl;
    public TiposFichas unit;
    public string specialName;
    public bool register;
    public AnimationManageSistem specialSkin;
}

[System.Serializable]
public struct CampainMesage
{
    public Sprite imageRigth;
    public Sprite imageLeft;
    public LenguageTexts[] translatedMesage;
    public string mesage;
    public string speaker;
}

[System.Serializable]
public struct SpecialTutorialCardMarket
{
    public CurrentCard card;
    public bool avail;
    public Color pullColor;
}

[System.Serializable]
public struct BeginingCards
{
    public Card card;
    public int team;
}

[System.Serializable]
public struct FactionChanger
{
    public bool changeByName;
    public bool changeByTeam;
    public bool changeByRace;
    public bool changeByTag;
    public Faction haveThisFaction;
    public string targetName;
    public int originTeam;
    public TiposFichas origenRace;
    public int newTeam;
    public bool killThem;
    public bool setHP;
    public bool FullHeal;
    public int HPSeted;
    public bool giveExp;
    public int exp;
    public bool changeName;
    public string newName;


}

[System.Serializable]
public struct AndCondition
{
    public OrCondition[] AndCondi;
    public string ConditionDescription;
    public LenguageTexts[] translatedDescription;

    public (LenguageTexts[], string) ReturnConditionDescrition()
    {
        return (translatedDescription, ConditionDescription);
    }
}

[System.Serializable]
public struct OrCondition
{
    public CampainCondition[] OrCondi;
}

[System.Serializable]
public struct TutorialTransition
{
    public bool inverter;
    public bool win;
    public bool lose;
    public bool openScreenCover;
    public AndCondition[] Conditions;
    public TutorialStep nextStep;
}

[System.Serializable]
public struct MovingCamera
{
    public bool haveMovingCamera;
    public Vector2Int coordenates;
}

[System.Serializable]
public struct StarsChalenge
{
    public AndCondition[] Conditions;
    public Vector2Int chapterName;
    public int[] prise;
    public int MaxStars;
}

[System.Serializable]
public struct ShowerImage
{
    public Sprite image;
    public string texto;
    public LenguageTexts[] textTranslate;
    public string title;
    public LenguageTexts[] titleTranslate;
}


public class TutorialStep : MonoBehaviour
{
    public bool unlimitedStamine;

    public ShowerImage[] tutorialProg;
    public bool PreopenTutorial = true;

    public bool firstEndTurn = true;
    public List<CampainMesage> beginingText;
    public List<CampainMesage> halfwayText;
    public List<CampainMesage> failsText;
    public List<CampainMesage> winMesage;
    public MorficStep[] begining;

    public TilesMorfer[] beginingTiles;
    public UnitePlace[] beginingUnits;
    public DecorationForTutorial[] Decorations;

    //public bool firstTime = true;
    public int cardSlots = 3;
    public SpecialTutorialCardMarket[] customMarket;
    public BeginingCards[] cards;
    public Vector2Int points;

    public int currenttry = 0;
    public int maxTry;

    public bool[] diplomaticT1;
    public bool[] diplomaticT2;
    public bool[] diplomaticT3;
    public bool[] diplomaticT4;

    public bool resetMap;
    public bool resetPoints;
    public bool resetCards;
    public bool resetTurns;

    public bool[] haveIA;

    //public FactionChanger[] changeFactions;

    public FactionChanger[] changeBeginin;

    public TutorialScriptManage savedManager;

    public bool checkeingChange = false;

    //public AndCondition[] OrConditionsWining;
    //public AndCondition[] OrConditionsDailing;

    public bool movingCheck;
    public bool killCheck;
    //public string chalengeDescription;
    public StarsChalenge newChalengeDescription;

    public TutorialTransition[] transitionListi;

    public StarsChalenge chalenge;

    public MovingCamera cameraPositioner;

    



    public (TutorialStep, bool, bool, bool) EvaluateTransition(TutorialScriptManage manager)
    {
        if (!transitionListi.Any()) return (null, true, true, false);
        foreach (TutorialTransition t in transitionListi)
        {
            if(CheckConditions(manager, t.Conditions) != t.inverter)
            {
                return (t.nextStep, t.win, t.openScreenCover, true);
            }
        }
        return (null, false, false, false);
    }

    public bool CheckConditions(TutorialScriptManage manager, AndCondition[] condition)
    {
        //bool check = true;
        if (!savedManager) savedManager = manager;
        if (!condition.Any()) {return true; }
        foreach (AndCondition orCondi in condition)
        {
            //if(!orCondi.AndCondi.Any()) { if (changing) ChangeAllUnitsFactions(manager); return true; }
            bool asistent = true;
            foreach (OrCondition ander in orCondi.AndCondi)
            {
                bool asistentOr = false;
                foreach (CampainCondition CC in ander.OrCondi)
                {
                    if (CC) if (CC.CheckCondition(manager)) asistentOr = true;
                }
                if (!asistentOr) asistent = false;
            }
            if (asistent) {return true;}
        }
        return false;
    }

    public void ChangeFaction(FichaEnMapa ficha, int faction)
    {
        ficha.RemoverDelDiccionario();
        ficha.team = faction;
        ficha.myTile.GetCatched(faction, 0);
        ficha.SwampModelBase(ficha.myStats.miOrigen);
        ficha.AddToDiccionario();
    }

    public bool CheckArrayInArray(Faction[] tested, Faction[] origin)
    {
        foreach (Faction f in origin)
        {
            if (Array.IndexOf(tested, f) != -1) return true;
        }
        return false;
    }

    public void ChangeAllUnitsFactions(TutorialScriptManage manager, FactionChanger[] arrayChanges)
    {
        if(manager)foreach (FactionChanger c in arrayChanges)
        {
                if (!savedManager) savedManager = manager;
                HexTyle[] asistent = manager.tiles.Values.Where(x => x).Where(x => x.objectOverMe).ToArray();
                if (c.changeByTeam)
                {
                    asistent = asistent.Where(x => x.objectOverMe.team == c.originTeam).ToArray();
                }
                if (c.changeByRace)
                {
                    asistent = asistent.Where(x => x.objectOverMe.myStats.miOrigen == c.origenRace).ToArray();
                }
                if (c.changeByName)
                {
                    asistent = asistent.Where(x => x.objectOverMe.myStats.name == c.targetName).ToArray();
                }
                if (c.changeByTag)
                {
                    asistent = asistent.Where(x => Array.IndexOf(x.objectOverMe.myStats.miOrigen.estadisticaslvl0.myFactions, c.haveThisFaction) != -1).ToArray();
                }
                foreach (HexTyle h in asistent)
                {
                    if (c.killThem)
                    {
                        h.objectOverMe.GetDestoy(0);
                    }
                    else if(c.setHP)
                    {
                        
                        if (c.FullHeal)
                        {
                            h.objectOverMe.SetHP(h.objectOverMe.myStats.HPMaximaActual);
                        }
                        else
                        {
                            Debug.Log(h.objectOverMe.myStats.name);
                            h.objectOverMe.SetHP(c.HPSeted);
                        }
                        
                    }
                    else if (c.giveExp)
                    {
                        h.objectOverMe.GetEXP(c.exp);
                    }
                    else if (c.changeName)
                    {
                        h.objectOverMe.myStats.name = c.newName;
                    }
                    else
                    {
                        ChangeFaction(h.objectOverMe, c.newTeam);
                    }
                    
                }
            }
    }

    public virtual List<CampainMesage> WinMesage(TutorialScriptManage manager)
    {
        return winMesage;
    }

    public virtual List<CampainMesage> FailMesage(TutorialScriptManage manager)
    {
        manager.canInteract = false;
        manager.weFail = true;
        return failsText;
    }

    public virtual List<CampainMesage> Begine(TutorialScriptManage manager) 
    {
        if (manager.ChalengeInformer) manager.ChalengeInformer.LoadMesage(newChalengeDescription);
        firstEndTurn = true;
        if(resetMap)manager.ResetMap();
        if (resetTurns) manager.ResetTimer();
        manager.myMarket.UpdateSpecificCards(customMarket);
        RecursosPersistentes.instancia.mercados = cardSlots;

        for (int i = 1; i <= RecursosPersistentes.instancia.equiposTraspaso.Length; i++)
        {
            if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(i))
            {
                if(i>0 && RecursosPersistentes.instancia.equiposTraspaso.Length >= i)
                RecursosPersistentes.instancia.MakeTeam(i, (i == 1));
            }

        }
        if (resetPoints) manager.ResetPoints();
        if (resetCards) manager.ResetCards();
        SetPolitics();

        OldMakeTerrain(manager);
        MakeTerrain(manager);


        manager.cardManager.TutorialBegine(cards, resetCards);
        RecursosPersistentes.instancia.maxPoints = points.y;
        for (int i = 0; i <=5; i++)
        {
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(i))
            {
                TileManager.instance.UpdatePoints(i, -RecursosPersistentes.instancia.diccionarioEquipos[i].points);
                TileManager.instance.UpdatePoints(i, points.x);
            }
            
        }
        manager.ShowPoints();
        currenttry += 1;
        ChangeAllUnitsFactions(manager, changeBeginin);
        foreach (HexTyle hex in manager.tiles.Values)
        {
            if (hex.objectOverMe) hex.objectOverMe.MyturnAction();
        }
        if(cameraPositioner.haveMovingCamera) manager.MoveCameraToCoordinates(cameraPositioner.coordenates);
        checkeingChange = false;
        if (currenttry == 1) { return beginingText; } else { if (currenttry >= maxTry) { currenttry = 1; firstEndTurn = true; return failsText; } else { return new List<CampainMesage>(); }; }
        
    }

    public void OldMakeTerrain(TutorialScriptManage manager)
    {
        foreach (MorficStep m in begining)
        {
            Vector3Int pos = UtilytiClass.offSetToCube(m.coordinates);
            if (manager.tiles.ContainsKey(pos))
            {
                if (m.tileTipe) manager.tiles[pos].updateTile(m.tileTipe);
                if (m.unit)
                {
                    if (!manager.tiles[pos].objectOverMe)
                    {
                        SpawnUnit(pos, m.owner, m.unit, manager, m.register, m.lvl, m.specialName, m.specialSkin);

                    }
                }
                else
                {
                    if (!manager.tiles[pos].objectOverMe)
                    {
                        manager.tiles[pos].GetCatched(m.owner, 0);
                    }
                }
            }
        }
    }

    public (Vector2Int, Vector2Int) SetCoordinateParameters(Vector2Int firstVector, Vector2Int secondVector)
    {
        Vector2Int x = MaxMin(new Vector2Int(firstVector.x, secondVector.x));
        Vector2Int y = MaxMin(new Vector2Int(firstVector.y, secondVector.y));
        return (new Vector2Int(x.x, y.x), new Vector2Int(x.y, y.y));
    }

    public Vector2Int MaxMin(Vector2Int origins)
    {
        if(origins.x >= origins.y)
        {
            return origins;
        }
        else
        {
            return new Vector2Int(origins.y, origins.x);
        }
    }

    public void MakeTerrain(TutorialScriptManage manager)
    {
        PlaceTiles(manager);
        PlaceUnits(manager);
        PlaceDecorations(manager);
    }


    public void PlaceTiles(TutorialScriptManage manager)
    {
        foreach (TilesMorfer x in beginingTiles)
        {
            (Vector2Int maximus, Vector2Int minimus) = SetCoordinateParameters(x.firstCoordinates, x.secondCcoordinates);
            for (int i = minimus.x; i <= maximus.x; i++)
            {
                for (int j = minimus.y; j <= maximus.y; j++)
                {
                    Vector3Int pos = UtilytiClass.offSetToCube(new Vector2Int(i, j));
                    if (manager.tiles.ContainsKey(pos))
                    {
                        if (x.tileTipe) manager.tiles[pos].updateTile(x.tileTipe);
                        if (x.changeOwner) manager.tiles[pos].GetCatched(x.owner, 0);
                    }
                }
            }
            
        }
    }

    public void PlaceUnits(TutorialScriptManage manager)
    {
        foreach (UnitePlace x in beginingUnits)
        {
            Vector3Int pos = UtilytiClass.offSetToCube(x.coordinates);
            if (manager.tiles.ContainsKey(pos))
            {
                if (x.unit)
                {
                    if (!manager.tiles[pos].objectOverMe)
                    {
                        SpawnUnit(pos, x.owner, x.unit, manager, x.register, x.lvl, x.specialName, x.specialSkin);

                    }
                }
            }
        }
    }

    public void PlaceDecorations(TutorialScriptManage manager)
    {
        foreach (DecorationForTutorial x in Decorations)
        {

            (Vector2Int maximus, Vector2Int minimus) = SetCoordinateParameters(x.firstCoordinates, x.secondCcoordinates);
            for (int i = minimus.x; i <= maximus.x; i++)
            {
                for (int j = minimus.y; j <= maximus.y; j++)
                {
                    Vector3Int pos = UtilytiClass.offSetToCube(new Vector2Int(i, j));
                    if (manager.tiles.ContainsKey(pos))
                    {
                        if (x.unit)
                        {
                            if (!manager.tiles[pos].objectOverMe)
                            {
                                if (x.register)
                                {
                                    SpawnUnit(pos, manager.tiles[pos].ownewr, x.unit, manager, false, x.lvl, x.specialName, x.specialSkin);
                                }
                                else
                                {
                                    SpawnUnit(pos, 0, x.unit, manager, false, x.lvl, x.specialName, x.specialSkin);
                                }
                            }
                        }
                    }
                }
            }

            
        }
    }

    public void NextTunrAction(TutorialScriptManage manager)
    {
        if (!manager) return;
        manager.PlayActions(0);
        foreach (HexTyle hex in manager.tiles.Values)
        {
            if (hex.objectOverMe) hex.objectOverMe.MyturnAction();
        }
        foreach (int k in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            if ( k >= 0 && k < haveIA.Length)if (k != 1 && haveIA[k])
            {
                    manager.PlayActions(k); manager.checkAllPlatPoints(k); manager.PlayBeginingAction(k);
                    foreach (FichaEnMapa unit in RecursosPersistentes.instancia.diccionarioEquipos[k].unidades)
                {
                        unit.IAWorking();
                }
            }
        }
        manager.PlayActions(1); manager.checkAllPlatPoints(1); manager.PlayBeginingAction(1);
        manager.timer += 1;
    }
    
    public void SpawnUnit(Vector3Int casilla, int team, TiposFichas thisToken, TileManager manager, bool register, int lvl, string specialName, AnimationManageSistem specialSkin)
    {
        if (register) if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team) && team <= RecursosPersistentes.instancia.equiposTraspaso.Length && team > 0)
        {
            RecursosPersistentes.instancia.MakeTeam(team, (team ==1));

        }
        //Vector3Int pos = UtilytiClass.offSetToCube(casilla);
        GameObject b = manager.SpawnToken(manager.tiles[casilla], thisToken);
        

        FichaEnMapa f = b.GetComponent<FichaEnMapa>();
        f.myTile = manager.tiles[casilla];
        f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(thisToken, lvl);
        f.team = team;
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team))
        {
            f.swampSkin(f.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[team].myKingdom, specialSkin, false);
        }
        else
        {
            f.swampSkin(f.myStats.miOrigen, null, specialSkin, false);
        }
        f.SwampModelBase(f.myStats.miOrigen/*, myterial*/);
        if (specialName != "") f.myStats.name = specialName;
        f.UpdateMyBars();
        manager.tiles[casilla].objectOverMe = f;
        manager.tiles[casilla].GetCatched(team, 0);

        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(team) && register) RecursosPersistentes.instancia.diccionarioEquipos[team].unidades.Add(f);
    }

    public void SetPolitics()
    {
        RecursosPersistentes.instancia.SetTeamPolitics(1, diplomaticT1);
        RecursosPersistentes.instancia.SetTeamPolitics(2, diplomaticT2);
        RecursosPersistentes.instancia.SetTeamPolitics(3, diplomaticT3);
        RecursosPersistentes.instancia.SetTeamPolitics(4, diplomaticT4);
    }


    private void Start()
    {
        if (!savedManager) savedManager = FindObjectOfType<TutorialScriptManage>();
        // Suscribirse al evento en la inicialización
        if (savedManager)
        {
            if (movingCheck)
            {
                foreach (HexTyle h in savedManager.tiles.Values)
                {
                    RegisterOnTile(h);
                    //h.OnTileCaptured += HandleTileCaptured;
                }
            }
            if (killCheck)
            {
                foreach(int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
                {
                    foreach(FichaEnMapa f in RecursosPersistentes.instancia.diccionarioEquipos[i].unidades)
                    {
                        RegisterOnUnit(f);
                    }
                }
            }
        }
    }

    public void RegisterOnTile(HexTyle h)
    {
        h.OnTileCaptured += HandleTileCaptured;
    }

    public void RegisterOnUnit(FichaEnMapa f)
    {
        f.OnDeath += HandleUnitKill;
    }

    private void OnDestroy()
    {
        if (!savedManager) savedManager = FindObjectOfType<TutorialScriptManage>();
        // Suscribirse al evento en la inicialización
        if (savedManager)
        {
            if (movingCheck) foreach (HexTyle h in savedManager.tiles.Values)
                {
                    h.OnTileCaptured -= HandleTileCaptured;
                }
            if (killCheck)
            {
                foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
                {
                    foreach (FichaEnMapa f in RecursosPersistentes.instancia.diccionarioEquipos[i].unidades)
                    {
                        f.OnDeath -= HandleUnitKill;
                    }
                }
            }
        }
    }

    public virtual void HandleUnitKill(FichaEnMapa unit)
    {
        if (!savedManager) savedManager = FindObjectOfType<TutorialScriptManage>();
        // Suscribirse al evento en la inicialización
        if (savedManager)
        {
            if (fastEvaluate(savedManager)) checkeingChange = true;
        }
    }

    public virtual void HandleTileCaptured(int newTeam)
    {
        if (!savedManager) savedManager = FindObjectOfType<TutorialScriptManage>();
        // Suscribirse al evento en la inicialización
        if (savedManager)
        {
            if (fastEvaluate(savedManager)) checkeingChange = true;
        }
    }

    public bool fastEvaluate(TutorialScriptManage manager)
    {
        foreach (TutorialTransition t in transitionListi)
        {
            if (CheckConditions(manager, t.Conditions) != t.inverter) return true;
        }
        return false;
    }

    public StarsChalenge ReturnConditionDescrition()
    {
        return chalenge;
    }

    public void ReturnStars(TutorialScriptManage manager)
    {
        if (!manager) return;

        int stars = CheckChalenges(manager, chalenge.Conditions);

        stars = (chalenge.MaxStars - stars);
        if (stars <= 0)
        {
            stars = 1;
        }
        else if(stars > chalenge.MaxStars)
        {
            stars = chalenge.MaxStars;
        }
        int asist = RecursosPersistentes.instancia.playerGeneralResourses.ReturnStars(chalenge.chapterName.x, chalenge.chapterName.y);
        for (int i = 0; i <  chalenge.prise.Length; i++)
        {
            if (i+1 <= stars)
            {
                if (i+1 > asist)
                {
                    RecursosPersistentes.instancia.playerGeneralResourses.UpdateMoney(chalenge.prise[i]);
                }
                else
                {
                    RecursosPersistentes.instancia.playerGeneralResourses.UpdateMoney(chalenge.prise[i]/4);
                }
            }
        }
        if (RecursosPersistentes.instancia.playerGeneralResourses)
        {
            RecursosPersistentes.instancia.playerGeneralResourses.UpdateStars(chalenge.chapterName.x, chalenge.chapterName.y, stars);
        }
    }

    public (LenguageTexts[],string, bool) ReturnAStar(int ID, TutorialScriptManage manager)
    {
        if (ID < 0) return (new LenguageTexts[0],"",false);
        if(ID >= chalenge.Conditions.Length) return (new LenguageTexts[0], "", false);
        (LenguageTexts[] asisten, string asistText) = chalenge.Conditions[ID].ReturnConditionDescrition();
        bool asistent = true;
        foreach (OrCondition ander in chalenge.Conditions[ID].AndCondi)
        {
            bool asistentOr = false;
            foreach (CampainCondition CC in ander.OrCondi)
            {
                if (CC) if (CC.CheckCondition(manager)) asistentOr = true;
            }
            if (!asistentOr) asistent = false;
        }
        return (asisten, asistText, asistent);

    }

    public int CheckChalenges(TutorialScriptManage manager, AndCondition[] condition)
    {
        //bool check = true;
        int stars = 0;
        if (!savedManager) savedManager = manager;
        if (!condition.Any()) { return stars; }
        foreach (AndCondition orCondi in condition)
        {
            //if(!orCondi.AndCondi.Any()) { if (changing) ChangeAllUnitsFactions(manager); return true; }
            bool asistent = true;
            foreach (OrCondition ander in orCondi.AndCondi)
            {
                bool asistentOr = false;
                foreach (CampainCondition CC in ander.OrCondi)
                {
                    if (CC) if (CC.CheckCondition(manager)) asistentOr = true;
                }
                if (!asistentOr) asistent = false;
            }
            if (!asistent) { stars += 1; }
        }
        return stars;
    }

    public virtual void Update()
    {
        if (checkeingChange && (movingCheck|| killCheck))
        {
            if (savedManager)
            {
                savedManager.EndTurn();
            }
        }
    }

}
