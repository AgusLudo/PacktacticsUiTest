using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


[Serializable]
public class SaveSkin
{
    [SerializeField] public SavedDisain[] disains;

    public SaveSkin()
    {
        disains = new SavedDisain[0];
    }
}

[Serializable]
public class SavedDisain
{
    [SerializeField] public bool[] color;

    public SavedDisain()
    {
        color = new bool[0];
    }
}

[Serializable]
public class chapters
{
    [SerializeField] public int[] stars;

    public chapters()
    {
        stars = new int[0];
    }
}

[Serializable]
public class Data
{

    [SerializeField] public bool[] buyedUnits;

    [SerializeField] public SaveSkin[] skins;

    [SerializeField] public chapters[] campainStars;

    [SerializeField] public int money;

    [SerializeField] public bool[] buyedFactions;

    [SerializeField] public bool[] buyedTiles;

    [SerializeField] public bool[] buyedEvents;

    [SerializeField] public bool[] buyedDecorations;
}

[Serializable]
public class Teams
{

    [SerializeField] public int[] myUnits;

    [SerializeField] public SaveSkin[] skins;

    [SerializeField] public int chosenFaction;

    [SerializeField] public int color;

    [SerializeField] public int icon;

    [SerializeField] public string name;

}

[Serializable]
public class SaveTeams
{
    [SerializeField] public Teams[] savedTeams;
}

[Serializable]
public class Container
{
    [SerializeField] public int amounts;
    [SerializeField] public bool have;

    public Container()
    {
        amounts = 2;
        have = false;
    }

}

[Serializable]
public class SaveMapComposition
{
    [SerializeField] public Vector2Int mapSize;
    [SerializeField] public int maxCards;
    [SerializeField] public int spawnCardsRate;
    [SerializeField] public int monedasMaximas;
    [SerializeField] public int specialPoints;
    [SerializeField] public int obstacles;
    [SerializeField] public int eventRate;
    [SerializeField] public int players;
    [SerializeField] public Container[] eventCountain;
    [SerializeField] public int decorationRate;
    [SerializeField] public Container[] decorationCountain;
    [SerializeField] public Container[] tileCountain;


}

public class PlayerResourses : MonoBehaviour
{
    public Data myData;
    public SaveTeams registerTeams;
    public SaveMapComposition mapComposition;

    [SerializeField] private SaveLoadScript saveManager;

    void Awake()
    {
        
        if(!saveManager) saveManager = gameObject.AddComponent<SaveLoadScript>();
    }

    public void LoadData()
    {
        if (!saveManager) saveManager = gameObject.AddComponent<SaveLoadScript>();
        myData = saveManager.LoadData<Data>(myData, "saveGame.json");
        registerTeams = saveManager.LoadData<SaveTeams>(registerTeams, "teams.json");
        mapComposition = saveManager.LoadData<SaveMapComposition>(mapComposition, "maps.json");
        if (RecursosPersistentes.instancia) RecursosPersistentes.instancia.myLenguage = saveManager.LoadData<Lenguage>(Lenguage.Espaniol, "lenguage.json");

    }

    public void UpdateLenguage(Lenguage l)
    {
        saveManager.SaveData<Lenguage>(l, "lenguage.json");
    }

    public void UpdateUnits(int id, bool newState)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        myData.buyedUnits = RepearArray<bool>(myData.buyedUnits, id, false);
        myData.buyedUnits[id] = newState;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public void UpdateFactions(int id, bool newState)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        myData.buyedFactions = RepearArray<bool>(myData.buyedFactions, id, false);
        myData.buyedFactions[id] = newState;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public void UpdateTiles(int id, bool newState)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        myData.buyedTiles = RepearArray<bool>(myData.buyedTiles, id, false);
        myData.buyedTiles[id] = newState;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public void UpdateEvents(int id, bool newState)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        myData.buyedEvents = RepearArray<bool>(myData.buyedEvents, id, false);
        myData.buyedEvents[id] = newState;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public void UpdateDecorations(int id, bool newState)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        myData.buyedDecorations = RepearArray<bool>(myData.buyedDecorations, id, false);
        myData.buyedDecorations[id] = newState;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public bool GetUnitCheck(int id)
    {
        if (myData.buyedUnits.Length <= id)
        {
            return false;
        }
        else
        {
            return myData.buyedUnits[id];
        }
    }

    public bool GetFactionCheck(int id)
    {
        if (myData.buyedFactions.Length <= id)
        {
            return false;
        }
        else
        {
            return myData.buyedFactions[id];
        }
    }

    public bool GetTileCheck(int id)
    {
        if (myData.buyedTiles.Length <= id)
        {
            return false;
        }
        else
        {
            return myData.buyedTiles[id];
        }
    }

    public bool GetEventCheck(int id)
    {
        if (myData.buyedEvents.Length <= id)
        {
            return false;
        }
        else
        {
            return myData.buyedEvents[id];
        }
    }

    public bool GetDecorationCheck(int id)
    {
        if (myData.buyedDecorations.Length <= id)
        {
            return false;
        }
        else
        {
            return myData.buyedDecorations[id];
        }
    }

    public void UpdateSkins(int race, int skin, int color, bool have)
    {
        if (!saveManager) saveManager = gameObject.AddComponent<SaveLoadScript>();

        myData.skins = RepearArray<SaveSkin>(myData.skins, race);
        myData.skins[race].disains = RepearArray<SavedDisain>(myData.skins[race].disains, skin);
        myData.skins[race].disains[skin].color = RepearArray<bool>(myData.skins[race].disains[skin].color, color, false);
        myData.skins[race].disains[skin].color[color] = have;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public bool GetSkinCheck(int race, int skin, int color)
    {
        if (myData.skins.Length <= race)
        {
            return false;
        }

        if (myData.skins[race].disains.Length <= skin)
        {
            return false;
        }

        if (myData.skins[race].disains[skin].color.Length <= color)
        {
            return false;
        }
        return myData.skins[race].disains[skin].color[color];
    }

    public void UpdateStars(int campain, int chapter, int starsNumber)
    {
        if (!saveManager) saveManager = gameObject.AddComponent<SaveLoadScript>();
        myData.campainStars = RepearArray<chapters>(myData.campainStars, campain);
        myData.campainStars[campain].stars = RepearArray<int>(myData.campainStars[campain].stars, chapter, 0);
        if (starsNumber > myData.campainStars[campain].stars[chapter])
        {
            myData.campainStars[campain].stars[chapter] = starsNumber;
            saveManager.SaveData<Data>(myData, "saveGame.json");
        }
    }

    public int ReturnStars(int campain, int chapter)
    {
        if (myData.campainStars.Length <= campain)
        {
            return 0;
        }

        if (myData.campainStars[campain].stars.Length <= chapter)
        {
            return 0;
        }

        return myData.campainStars[campain].stars[chapter];
    }

    public int ReturnAllStars()
    {
        int asister = 0;
        foreach (chapters c in myData.campainStars)
        {
            foreach (int i in c.stars)
            {
                asister += i;
            }
        }

        return asister;
    }

    public void UpdateMoney(int modifyMoney)
    {
        if (!saveManager) saveManager = gameObject.AddComponent<SaveLoadScript>();
        myData.money += modifyMoney;
        saveManager.SaveData<Data>(myData, "saveGame.json");
    }

    public int ReturnMoney()
    {
        return myData.money;
    }

    public Teams MakeAteam(int team)
    {
        Teams newTeam = new Teams();
        newTeam.myUnits = new int[4];
        for (int x = 0; x < newTeam.myUnits.Length; x++)
        {
            newTeam.myUnits[x] = 0;
        }
        newTeam.skins = new SaveSkin[0];
        newTeam.chosenFaction = 0;
        newTeam.color = 0;
        newTeam.icon = 0;
        newTeam.name = $"Equipo {team}";

        return newTeam;
    } 

    public void UpdateTeamUnit(int team, int unitID, int unit)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        if (registerTeams.savedTeams.Length <= team)
        {
            Teams[] asistent = new Teams[team + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < registerTeams.savedTeams.Length)
                {
                    asistent[i] = registerTeams.savedTeams[i];
                }
                else
                {
                    asistent[i] = MakeAteam(i);
                    for (int x = 0; x < asistent[i].myUnits.Length; x++)
                    {
                        if (x == unitID)
                        {
                            if (GetUnitCheck(unit)) { asistent[i].myUnits[x] = unit; } else { asistent[i].myUnits[x] = 0; }
                        }
                        else
                        {
                            asistent[i].myUnits[x] = 0;
                        }
                        
                    }
                }
            }
            registerTeams.savedTeams = asistent;
        }
        else
        {
            if (registerTeams.savedTeams[team].myUnits.Length <= unitID)
            {
                int[] asistent = new int[4];
                for (int i = 0; i < asistent.Length; i++)
                {
                    if (i < registerTeams.savedTeams[team].myUnits.Length)
                    {
                        asistent[i] = registerTeams.savedTeams[team].myUnits[i];
                    }
                    else
                    {
                        asistent[i] = 0;
                    }
                    if (unitID < asistent.Length)
                    {
                        if(GetUnitCheck(unit)) asistent[i] = unit;
                    }
                }
                registerTeams.savedTeams[team].myUnits = asistent;
            }
            else
            {
                if(GetUnitCheck(unit)) registerTeams.savedTeams[team].myUnits[unitID] = unit;
            }
        }
        saveManager.SaveData<SaveTeams>(registerTeams, "teams.json");
    }

    public int ReturnUnit(int team, int unitID)
    {
        if (registerTeams.savedTeams.Length <= team) return 0;
        if (registerTeams.savedTeams[team].myUnits.Length <= unitID) return 0;
        return registerTeams.savedTeams[team].myUnits[unitID];

    }

    public void UpdateTeamSkin(int team, int race, int skin, int color, bool have)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        if (!GetSkinCheck(race, skin, color)) { have = false; }
        if (registerTeams.savedTeams.Length <= team)
        {
            Teams[] asistent = new Teams[team + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < registerTeams.savedTeams.Length)
                {
                    asistent[i] = registerTeams.savedTeams[i];
                }
                else
                {
                    asistent[i] = MakeAteam(i);
                }
            }
            registerTeams.savedTeams = asistent;
        }
        registerTeams.savedTeams[team].skins = RepearArray<SaveSkin>(registerTeams.savedTeams[team].skins, race);
        registerTeams.savedTeams[team].skins[race].disains = RepearArray<SavedDisain>(registerTeams.savedTeams[team].skins[race].disains, skin);
        registerTeams.savedTeams[team].skins[race].disains[skin].color = RepearArray<bool>(registerTeams.savedTeams[team].skins[race].disains[skin].color, color, false);
        registerTeams.savedTeams[team].skins[race].disains[skin].color[color] = have;
        saveManager.SaveData<SaveTeams>(registerTeams, "teams.json");
    }

    public SaveSkin[] ReturnSkinsFaction(int team)
    {
        if (registerTeams.savedTeams.Length <= team) return new SaveSkin[0];
        return registerTeams.savedTeams[team].skins;
    }

    public void UpdateTeamFaction(int team, int newFaction)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        if (registerTeams.savedTeams.Length <= team)
        {
            Teams[] asistent = new Teams[team + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < registerTeams.savedTeams.Length)
                {
                    asistent[i] = registerTeams.savedTeams[i];
                }
                else
                {
                    asistent[i] = MakeAteam(i);
                    asistent[i].chosenFaction = newFaction;
                }
            }
            registerTeams.savedTeams = asistent;
        }
        else
        {
            registerTeams.savedTeams[team].chosenFaction = newFaction;
        }
        saveManager.SaveData<SaveTeams>(registerTeams, "teams.json");
    }

    public int ReturnFaction(int team)
    {
        if (registerTeams.savedTeams.Length <= team) return 0;
        return registerTeams.savedTeams[team].chosenFaction;
    }

    public void UpdateColor(int team, int newColor)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        if (registerTeams.savedTeams.Length <= team)
        {
            Teams[] asistent = new Teams[team + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < registerTeams.savedTeams.Length)
                {
                    asistent[i] = registerTeams.savedTeams[i];
                }
                else
                {
                    asistent[i] = MakeAteam(i);
                    asistent[i].color = newColor;

                }
            }
            registerTeams.savedTeams = asistent;
        }
        else
        {
            registerTeams.savedTeams[team].color = newColor;
        }
        saveManager.SaveData<SaveTeams>(registerTeams, "teams.json");
    }

    public int ReturnColor (int team)
    {
        if (registerTeams.savedTeams.Length <= team) return 0;
        return registerTeams.savedTeams[team].color;
    }

    public void UpdateIcon(int team, int newIcon)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        if (registerTeams.savedTeams.Length <= team)
        {
            Teams[] asistent = new Teams[team + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < registerTeams.savedTeams.Length)
                {
                    asistent[i] = registerTeams.savedTeams[i];
                }
                else
                {
                    asistent[i] = MakeAteam(i);
                    asistent[i].icon = newIcon;

                }
            }
            registerTeams.savedTeams = asistent;
        }
        else
        {
            registerTeams.savedTeams[team].icon = newIcon;
        }
        saveManager.SaveData<SaveTeams>(registerTeams, "teams.json");
    }

    public int ReturnIcon(int team)
    {
        if (registerTeams.savedTeams.Length <= team) return 0;
        return registerTeams.savedTeams[team].icon;
    }

    public void UpdateName(int team, string newName)
    {
        if (!saveManager) saveManager = new SaveLoadScript();
        if (registerTeams.savedTeams.Length <= team)
        {
            Teams[] asistent = new Teams[team + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < registerTeams.savedTeams.Length)
                {
                    asistent[i] = registerTeams.savedTeams[i];
                }
                else
                {
                    asistent[i] = MakeAteam(i);
                    if(i == team)asistent[i].name = newName;

                }
            }
            registerTeams.savedTeams = asistent;
        }
        else
        {
            registerTeams.savedTeams[team].name = newName;
        }
        saveManager.SaveData<SaveTeams>(registerTeams, "teams.json");
    }

    public string ReturnName(int team)
    {
        if (registerTeams.savedTeams.Length <= team) return $"Equipo {team}";
        return registerTeams.savedTeams[team].name;
    }

    public void UpdateMapeSize(int x, int y)
    {
        mapComposition.mapSize.x = x;
        mapComposition.mapSize.y = y;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public Vector2Int ReturnMapSize()
    {
        return mapComposition.mapSize;
    }

    public void UpdateMaxCards(int x)
    {
        mapComposition.maxCards = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnMaxCards()
    {
        return mapComposition.maxCards;
    }

    public void UpdateCardsRate(int x)
    {
        mapComposition.spawnCardsRate = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnCardsRate()
    {
        return mapComposition.spawnCardsRate;
    }

    public void UpdateMaxGold(int x)
    {
        mapComposition.monedasMaximas = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnMaxtGold()
    {
        return mapComposition.monedasMaximas;
    }

    public void UpdateSpecialPoints(int x)
    {
        mapComposition.specialPoints = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnSpecialPoints()
    {
        return mapComposition.specialPoints;
    }

    public void UpdateObstacles(int x)
    {
        mapComposition.obstacles = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnObstacles()
    {
        return mapComposition.obstacles;
    }

    public void UpdateEventRate(int x)
    {
        mapComposition.eventRate = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnEventRate()
    {
        return mapComposition.eventRate;
    }

    public void UpdatePlayersAmount(int x)
    {
        mapComposition.players = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnPlayersAmount()
    {
        return mapComposition.players;
    }

    public void UpdateEventCountain(int id, int amount, bool have)
    {
        if (!GetEventCheck(id)) have = false;
        if (!saveManager) saveManager = new SaveLoadScript();
        mapComposition.eventCountain = RepearArray<Container>(mapComposition.eventCountain, id);
        mapComposition.eventCountain[id].amounts = amount;
        mapComposition.eventCountain[id].have = have;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public Container ReturnEventCountain(int id)
    {
        Container defaultValue = new Container();
        if (mapComposition.eventCountain.Length <= id) return defaultValue;
        return mapComposition.eventCountain[id];
    }

    public void UpdateDecorationRate(int x)
    {
        mapComposition.decorationRate = x;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public int ReturnDecorationRate()
    {
        return mapComposition.decorationRate;
    }

    public void UpdateDecorationCountain(int id, int amount, bool have)
    {
        if (!GetDecorationCheck(id)) have = false;
        if (!saveManager) saveManager = new SaveLoadScript();
        mapComposition.decorationCountain = RepearArray<Container>(mapComposition.decorationCountain, id);
        mapComposition.decorationCountain[id].amounts = amount;
        mapComposition.decorationCountain[id].have = have;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public Container ReturnDecorationCountain(int id)
    {
        Container defaultValue = new Container();
        if (mapComposition.decorationCountain.Length <= id) return defaultValue;
        return mapComposition.decorationCountain[id];
    }

    public void UpdateTileCountain(int id, int amount, bool have)
    {
        if (!GetTileCheck(id)) have = false;
        if (!saveManager) saveManager = new SaveLoadScript();
        mapComposition.tileCountain = RepearArray<Container>(mapComposition.tileCountain, id);
        mapComposition.tileCountain[id].amounts = amount;
        mapComposition.tileCountain[id].have = have;
        saveManager.SaveData<SaveMapComposition>(mapComposition, "maps.json");
    }

    public Container ReturnTileCountain(int id)
    {
        Container defaultValue = new Container();
        if (mapComposition.tileCountain.Length <= id) return defaultValue;
        return mapComposition.tileCountain[id];
    }

    public T[] RepearArray<T>(T[] array, int id) where T : new()
    {

        if (array.Length <= id)
        {
            T[] asistent = new T[id + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < array.Length)
                {
                    asistent[i] = array[i];
                }
                else
                {
                    asistent[i] = new T();
                }
            }
            array = asistent;
        }
        return array;
    }

    public T[] RepearArray<T>(T[] array, int id, T defaultValue) where T : new()
    {

        if (array.Length <= id)
        {
            T[] asistent = new T[id + 1];
            for (int i = 0; i < asistent.Length; i++)
            {
                if (i < array.Length)
                {
                    asistent[i] = array[i];
                }
                else
                {
                    asistent[i] = defaultValue;
                }
            }
            array = asistent;
        }
        return array;
    }
}
