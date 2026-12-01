using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

public class JumpAtack : Tecnica
{
    public int IADistanceBonus;
    public PathTrio _pf = new PathTrio();

    public Tile[] freeTiles;
    public Vector3 stepsTimes;
    public float moveSpeed;
    public int rangoSalto;
    public Tile[] invalidTiles;


    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {


        user.chosenSkill = this;
        if (CanUseMe(user))
        {
            return _pf.CheckRangeSalto(user.myTile, rangoSalto, freeTiles, invalidTiles).Where(espacio => !IsAlai(user.team, espacio.objectOverMe.team)).ToArray();
        }
        else
        {
            return new HexTyle[0];
        }
    }

    public override void Habilidad(FichaEnMapa user, HexTyle objetivos)
    {
        if (CanUseMe(user))
        {
            int asistentPower = MultiplyEfect(user.myStats.fuerzaActual);
            List<HexTyle> aistente = new List<HexTyle>();
            foreach (HexTyle i in objetivos.neigbours)
            {
                if (i != null)
                    if (i.objectOverMe == null && Array.IndexOf(invalidTiles, i.tileType) == -1) aistente.Add(i);
            }
            HexTyle helper = aistente[UnityEngine.Random.Range(0, aistente.Count)];

            user.Jumper(objetivos.objectOverMe);
            
            FindObjectOfType<AudioManager>().Play(soundName);

            user.myTile.objectOverMe = null;
            user.transform.LookAt(new Vector3(helper.transform.position.x, user.transform.position.y, helper.transform.position.z));
            //user.transform.LookAt(objetivos.transform.position + new Vector3(0, 0.3f, 0));
            List<HexTyle> lista = new List<HexTyle>();

            lista.Add(objetivos);
            lista.Add(helper);
            objetivos.objectOverMe.PlayParticle(particles, user.characterModel.hitDelay);
            user.MoveMeMove(lista.ToArray(), moveSpeed, stepsTimes);
            //user.MoveMe((helper), moveSpeed, stepsTimes);
            //user.transform.position = objetivos.transform.position + new Vector3(0, 0.3f, 0);
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            user.myTile = helper;
            helper.objectOverMe = user;
            helper.GetCatched(user.team, moveSpeed);
            EstadisticasFichasBase asistentToExp;
            asistentToExp = objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0;
            objetivos.objectOverMe.TakeDamage(asistentPower, user.characterModel.hitDelay);
            GiveExp(asistentPower, user, asistentToExp);
        }
        

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    string asistente = "";
    //    foreach (Tile i in freeTiles)
    //    {
    //        asistente += $"{i.tileName}, ";
    //    }
    //    return $"Consume <b>-cost- puntos de acci�n</b> para saltar a <b>un objetivo, causando -unitDamage- puntos de daño</b> y quedar en una <b>casilla libre junto a este</b>.";
    //    "use <b>-cost- action points</b> jump to <b>enemy target, making -unitDamage- points of damage</b> and resting in a tile arround the target."
    //}

    //public override string GeneralDescription()
    //{
    //    return $"gasta <b><color=blue> -cost- puntos de accion</color></b> y causando dano por <b><color=red>-%-% fuerza</color><b> a una unidad a <b>un rango de -range- casillas</b> y quedandose en una casilla junto a esta";
    //    "spend <b><color=blue> -cost- Action Points</color></b> and deal <b><color=red>-%-% streight</color><b> points of damage to a unit at a range of <b>-range- tiles</b>, to rest in a adjacent tile"
    //}


    public override string ReplaceFuntion(string targetText)
    {
        targetText = targetText.Replace("-cost-", $"{Cost}");
        targetText = targetText.Replace("-%-", $"{efectcMultiplier}");
        targetText = targetText.Replace("-range-", $"{rangoSalto}");

        return targetText;
    }

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    string texto;
    //    if (user.myStats.puntosDeAccionActual > 1)
    //    {
    //        texto = $"{skillName}";
    //    }
    //    else
    //    {
    //        texto = $"{skillName}";
    //    }
    //    return texto;
    //}

    public override (bool, bool, bool) ReturnDisplayers()
    {
        return (true, false, true);
    }


    public override (Sprite, string, Color) ReturnshowEfectValue(FichaEnMapa usar)
    {
        return (defaulTSprite, $"{MultiplyEfect(usar.myStats.fuerzaActual)}", Color.red);
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {

        List<HexTyle> aistente = new List<HexTyle>();
        foreach (HexTyle i in objetivos.neigbours)
        {
            if (i != null)
                if (i.objectOverMe == null) aistente.Add(i);
        }

        TileManager t = FindObjectOfType<TileManager>();
        List<HexTyle> a = new List<HexTyle>();
        a.Add(objetivos);
        if(t){
            HexTyle[] h = a.Where(x => x.ownewr != user.team).Where(x=> x.objectOverMe).ToArray();
            float maxExp = (float)((user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl) + user.myStats.miOrigen.estadisticaslvl0.experienciaBase);
            SendToFiller(maxExp, user.myStats.exp, user, t.manageInterfaz.LvlPreviever ,h);
            t.manageInterfaz.LvlPreviever.Activate(true);
        }

        return aistente.ToArray();
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        if (!CanUseMe(user)) return 0;
        if (user.myTile.neigbours.Where(x => x.ownewr != 0).Where(x => !IsAlai(user.team, x.ownewr)).Where(x => x.objectOverMe).Any()) return 0;
        if (HabilidadCheck(user).Where(x => x.ownewr != 0).Any()) { return IAValue; } else { return 0; }
    }

    public override void IAHability(FichaEnMapa user)
    {
        HexTyle[] asist = HabilidadCheck(user).Where(x => x.ownewr != 0).ToArray();
        HexTyle chosen = asist[UnityEngine.Random.Range(0, asist.Length)];
        Habilidad(user, chosen);
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        float returnerValue = 0;
        int asistentPower = MultiplyEfect(user.myStats.fuerzaActual);
        foreach (HexTyle h in targetPositions){
            if (h.objectOverMe){
                returnerValue += GetExpAmount(asistentPower, h.objectOverMe.myStats.miOrigen.estadisticaslvl0);
            }
        }
        return returnerValue;
    }
}
