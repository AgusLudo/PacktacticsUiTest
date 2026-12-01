using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class HealOneUnit : Tecnica
{
    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        myTrueNeigbours.Add(user.myTile);

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe != null) if (IsAlai(user.team, nei.objectOverMe.team)) myTrueNeigbours.Add(nei);
        }

        HexTyle[] regreso = myTrueNeigbours.ToArray();

        user.chosenSkill = this;

        if (CanUseMe(user))
        {
            return regreso;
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
            int asistentPower = MultiplyEfect(user.myStats.magiaActual);
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;

            Instantiate(particles, objetivos.objectOverMe.transform.position, objetivos.objectOverMe.transform.rotation);
            FindObjectOfType<AudioManager>().Play(soundName);

            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            
            objetivos.objectOverMe.GetHeal(asistentPower);
            user.transform.position = user.myTile.tile.unitPosition.transform.position;
            user.NewAnimation(3);
            GiveExp(asistentPower, user, objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0);
            GiveExp(asistentPower, objetivos.objectOverMe, objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0);
        }


    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    return $"Cura a <b>un aliado</b> por <b>-unitHeal-</b> puntos.";
    //    "heal <b>a ally</b> for <b>-unitHeal-</b> points.";
    //}

    //public override string GeneralDescription()
    //{
    //    return $"gasta <b><color=blue> -cost- puntos de accion</color></b> y cura <b><color=green>-%-% curacion</color><b> a un aliado";
    //    $"use <b><color=blue> -cost- action points</color></b> and <b><color=green>heal for -%-% Heal</color><b> to a unit";
    //}

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    return $"{skillName}";
    //}

    public override (bool, bool, bool) ReturnDisplayers()
    {
        return (true, false, true);
    }


    public override (Sprite, string, Color) ReturnshowEfectValue(FichaEnMapa usar)
    {
        return (defaulTSprite, $"{MultiplyEfect(usar.myStats.magiaActual)}", Color.green);
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {


        List<HexTyle> aistente = new List<HexTyle>();

        aistente.Add(objetivos);
        TileManager t = FindObjectOfType<TileManager>();
        if(t){
            HexTyle[] h = aistente.Where(x => x.ownewr != user.team).Where(x=> x.objectOverMe).ToArray();
            float maxExp = (float)((user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl) + user.myStats.miOrigen.estadisticaslvl0.experienciaBase);
            SendToFiller(maxExp, user.myStats.exp, user, t.manageInterfaz.LvlPreviever ,h);
            t.manageInterfaz.LvlPreviever.Activate(true);
        }

        return aistente.ToArray();
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        if (!CanUseMe(user)) return 0;
        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        myTrueNeigbours.Add(user.myTile);

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe != null) if (IsAlai(user.team, nei.objectOverMe.team)) myTrueNeigbours.Add(nei);
        }
        if (myTrueNeigbours.Where(u => u.objectOverMe.myStats.HPActual < u.objectOverMe.myStats.HPMaximaActual).Any()) { return IAValue; } else { return 0; };
    }

    public override void IAHability(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        myTrueNeigbours.Add(user.myTile);

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe) if (IsAlai(user.team, nei.objectOverMe.team)) if (nei.objectOverMe.myStats.HPActual < nei.objectOverMe.myStats.HPMaximaActual) myTrueNeigbours.Add(nei);
        }


        HexTyle target = myTrueNeigbours[Random.Range(0, myTrueNeigbours.Count)];

        Habilidad(user, target);
        
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        float returnerValue = 0;
        int asistentPower = MultiplyEfect(user.myStats.magiaActual);
        foreach (HexTyle h in targetPositions){
            if (h.objectOverMe){
                returnerValue += GetExpAmount(asistentPower, h.objectOverMe.myStats.miOrigen.estadisticaslvl0);
            }
        }
        return returnerValue;
    }
}
