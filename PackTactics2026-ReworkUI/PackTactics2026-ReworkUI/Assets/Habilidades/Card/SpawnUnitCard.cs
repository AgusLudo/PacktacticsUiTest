using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Drawing;
using System;
using System.Diagnostics;

public class SpawnUnitCard : Card
{
    public List<HexTyle> targets;
    public int cost;
    public int spawnCount;
    public FichaEnMapa unitToken;
    public TiposFichas unit;
    public int UnitLvlv;
    public bool payed;
    public string specialName;

    public LenguageTexts[] alternativeMesage;

    public override void PlayAction(HexTyle hex)
    {
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(false,0);
        }
        UpdateList();
        float cont = 0;
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(true, cont * .03f);
            cont += 1;
        }
        if (System.Array.IndexOf(targets.ToArray(), hex) != -1)
        {
            if (hex.objectOverMe == null)
            {
                Spawn(hex);

                foreach (HexTyle i in targets)
                {
                    if (i != null) i.tile.CanMove(false, 0);
                }
                UpdateList();
                foreach (HexTyle i in targets)
                {
                    if (i != null) i.tile.CanMove(true, cont * .03f);
                    cont += 1;
                }

                if (!targets.Any() || spawnCount <= 0)
                {
                    TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, -cost);
                    EndAction();
                }
            }
        }

    }

    public void EndAction()
    {
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null)
        {
            myManager.isPlayingCard = false;
            myManager.RemoveCard(this, TileManager.instance.currentTurn);
        }
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(false, 0);
        }

        TileManager.instance.canInteract = true;
    }

    public void Spawn(HexTyle hex)
    {
        FichaEnMapa f;
        if (DecorationPlace.instance != null)
        {
            if (DecorationPlace.instance.AskIfHave(unit))
            {
                
                f = DecorationPlace.instance.GetToken(unit);
                f.MoveMe(hex, 1, new Vector3(1, 7, 4));
                if(f)if(f.baseFicha)f.baseFicha.EnableDisableBars(true);
            }
            else
            {
                f = Instantiate(unitToken, hex.tile.unitPosition.position, transform.rotation);
            }
        }
        else
        {
            f = Instantiate(unitToken, hex.tile.unitPosition.position, transform.rotation);
        }

        
        f.myTile = hex;
        f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(unit, UnitLvlv);
        f.team = TileManager.instance.currentTurn;
        if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(TileManager.instance.currentTurn))
        {
            f.swampSkin(f.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].myKingdom, null, false);
        }
        else
        {
            f.swampSkin(f.myStats.miOrigen, null, null, false);
        }
        f.SwampModelBase(f.myStats.miOrigen);
        f.ChangeActionPoints(-f.myStats.puntosDeAccionActual);
        if (specialName != "") f.myStats.name = specialName;
        hex.objectOverMe = f;
        hex.GetCatched(f.team, 0);
        RecursosPersistentes.instancia.diccionarioEquipos[f.team].unidades.Add(f);
        spawnCount -= 1;
    }

    public override LenguageTexts[] GetDescription()
    {
        //if (specialName != "") return $"Invoca al poderoso <b>{unit.estadisticaslvl0.razaCriatura} {specialName}</b> a cambio de <b><color=yellow>{cost} monedas</color></b>.";
        //if (spawnCount < 1) return $"Invoca <b>{spawnCount} {unit.estadisticaslvl0.razaCriatura}</b> a cambio de <b><color=yellow>{cost} monedas</color></b>.";
        return FilterText();
    }

    //Consume <b><color=yellow>-cost- monedas</color></b> para invocar <b>-amount- -race-</b>.
    //Spend <b><color= yellow > -cost - coins </ color ></ b > to sumon <b>-amount- -race-</b>.

    //Consume<b><color= yellow > -cost - monedas </ color ></ b > para invocar a <b>-name- el -race-</b>.
    //Spend<b><color= yellow > -cost - coins </ color ></ b > to sumon <b>-name- the -race-</b>.

    public LenguageTexts[] FilterText()
    {
        LenguageTexts[] asister = new LenguageTexts[cardDesciption.Length];
        for (int i = 0; i < cardDesciption.Length; i++)
        {
            asister[i] = cardDesciption[i];
            asister[i].description = asister[i].description.Replace("-cost-", $"{cost}");
            asister[i].description = asister[i].description.Replace("-name-", $"{specialName}");
            asister[i].description = asister[i].description.Replace("-amount-", $"{spawnCount}");
            asister[i].description = asister[i].description.Replace("-race-", $"{unit.estadisticaslvl0.ReturnRace(asister[i].lenguage)}");
        }
        return asister;
    }

    public void UpdateList()
    {
        targets = new List<HexTyle>();
        targets = TileManager.instance.tiles.Values.Where(token => token.ownewr == TileManager.instance.currentTurn).Where(token => token.objectOverMe == null).ToList();
    }

    public bool Check()
    {
        return (targets.Any() && RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= cost);
    }

    public override bool CanUse()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost)CoinDanger();
        UpdateList();
        return Check();
    }

    public override bool Warning()
    {
        UpdateList();
        return targets.Count < spawnCount;
    }

    public override LenguageTexts[] CantUseMesage()
    {
        string asist = $"No hay casilleros libres.";
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost) return cantUseMesage;
        return alternativeMesage;
    }

    //public override string WarningMesage()
    //{
    //    return $"No posees suficientes casilleros para todas las unidades, las sobrantes ser�n descartadas.";
    //}

    public override void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        
        myManager.isPlayingCard = true;
        while (myManager.isPlayingCard)
        {
            HexTyle hex = targets[UnityEngine.Random.Range(0, targets.Count)];
            PlayAction(hex);
        }
    }
}
