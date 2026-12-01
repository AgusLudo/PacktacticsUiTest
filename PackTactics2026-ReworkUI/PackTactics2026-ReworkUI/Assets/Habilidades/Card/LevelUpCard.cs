using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LevelUpCard : Card
{
    public List<HexTyle> targets;
    public int lvlUp;
    public int cost;

    public LenguageTexts[] alternativeCardUse;

    public override void PlayAction(HexTyle hex)
    {
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(false, 0);
        }
        Check();
        float cont = 0;
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(true, cont * .03f);
            cont += 1;
        }
        if (System.Array.IndexOf(targets.ToArray(), hex) != -1)
        {
            if (hex.objectOverMe != null)
            {
                hex.objectOverMe.DirectLevelUp(lvlUp);
                TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, -cost);

                if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
                if (myManager != null)
                {
                    myManager.isPlayingCard = false;
                    myManager.RemoveCard(this, TileManager.instance.currentTurn);
                }
                foreach (HexTyle i in targets)
                {
                    if (i != null) i.tile.CanMove(false,0);
                }

                TileManager.instance.canInteract = true;
            }
        }

    }

    public override LenguageTexts[] GetDescription()
    {
        //string message = "";
        //if (cost <= 0)
        //{
        //    message = $"Aumenta";
        //}else if (cost == 1)
        //{
        //    message = $"Consume <b><color=yellow>{cost} moneda</color></b> para aumentar";
        //}
        //else
        //{
        //    message = $"Consume <b><color=yellow>{cost} monedas</color></b> para aumentar";
        //}

        //if (lvlUp == 1)
        //{
        //    message = $"{message}<b> {lvlUp} nivele </b> a <b>una unidad</b>.";
        //}
        //else
        //{
        //    message = $"{message}<b> {lvlUp} niveles </b> a <b>una unidad</b>.";
        //}
        return FilterText();
    }

    //"Consume <b><color=yellow>-cost- moneda</color></b> para aumentar <b> -lvl- nivel </b> a <b>una unidad</b>."

    //"Spend <b><color=yellow>-cost- coin</color></b> to give <b> -lvl- level </b> to <b>a unit</b>."

    public LenguageTexts[] FilterText()
    {
        LenguageTexts[] asister = new LenguageTexts[cardDesciption.Length];
        for (int i = 0; i< cardDesciption.Length; i++)
        {
            asister[i] = cardDesciption[i];
            asister[i].description = asister[i].description.Replace("-cost-", $"{cost}");
            asister[i].description = asister[i].description.Replace("-lvl-", $"{lvlUp}");
        }
        return asister;
    }

    public bool Check()
    {
        targets = new List<HexTyle>();
        var asister = RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].unidades.Where(ficha => ficha != null);
        foreach (FichaEnMapa x in asister)
        {
            targets.Add(x.myTile);
        }
        


        return targets.Where(ficha => ficha != null).Any();
    }

    public override bool CanUse()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost)CoinDanger();
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost) return false;
        return Check();
    }

    public override bool Warning()
    {
        return false;
    }

    public override LenguageTexts[] CantUseMesage()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost) return cantUseMesage;
        return alternativeCardUse;
    }

    //public override string WarningMesage()
    //{
    //    return $"";
    //}

    public override void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        myManager.isPlayingCard = true;
        while (myManager.isPlayingCard)
        {
            HexTyle hex = targets[Random.Range(0, targets.Count)];
            PlayAction(hex);
        }
    }
}
