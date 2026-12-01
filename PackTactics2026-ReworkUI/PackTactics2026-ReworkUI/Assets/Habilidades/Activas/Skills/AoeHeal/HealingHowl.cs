using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class HealingHowl : Tecnica
{
    public GameObject particlesInAllies;

    public string sundAlly;
    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        myTrueNeigbours.Add(user.myTile);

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
            user.GetHeal(asistentPower);
            foreach (HexTyle nei in user.myTile.neigbours)
            {
                if (nei != null)if (nei.objectOverMe != null) if (IsAlai(user.team, nei.objectOverMe.team))
                {
                    nei.objectOverMe.GetHeal(asistentPower);
                    

                    Instantiate(particlesInAllies, (nei.objectOverMe.transform.position + new Vector3(0f, .6f, 0f)), nei.objectOverMe.transform.rotation);

                }
            }
            foreach (HexTyle nei in user.myTile.neigbours)
            {
                if (nei) if (nei.objectOverMe) if (IsAlai(user.team, nei.objectOverMe.team))
                        {
                            GiveExp(asistentPower, nei.objectOverMe, nei.objectOverMe.myStats.miOrigen.estadisticaslvl0);
                        }
            }
            GiveExp(asistentPower, user, objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0);
            
            Instantiate(particlesInAllies, user.transform.position, user.transform.rotation);
            Instantiate(particles, user.transform.position, user.transform.rotation);
            FindObjectOfType<AudioManager>().Play(soundName);
            FindObjectOfType<AudioManager>().Play(sundAlly);
            user.transform.position = user.myTile.tile.unitPosition.transform.position;
            user.NewAnimation(2);

        }

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    return $"<b><color=green>Cura</color></b> a las <b>unidades alrededor</b> por <b><color=green>-unitHeal-</color></b> puntos.";
    //    $"<b><color=green>heal</color></b> <b>all ally units arround</b> for <b><color=green>-unitHeal- HP</color></b>."

    //}


    //public override string GeneralDescription()
    //{
    //    return $"gasta <b><color=blue> {Cost} puntos de accion</b></color> y cura <b><color=green>-%-% curacion</color><b> a los aliados alrededor";
    //    $"consume <b><color=blue> {Cost} action points</b></color> to <b><color=green>heal -%-% Heal power</color><b> to all allys arround"
    //}


    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    return ReturnName();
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

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei != null)
            {
                if (nei.objectOverMe != null)
                {
                    aistente.Add(nei);
                }
            }
        }
        aistente.Add(objetivos);
        TileManager t = FindObjectOfType<TileManager>();
        if(t){
            float maxExp = (float)((user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl) + user.myStats.miOrigen.estadisticaslvl0.experienciaBase);
            SendToFiller(user.myStats.exp, maxExp, user, t.manageInterfaz.LvlPreviever ,aistente.ToArray());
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
        return (myTrueNeigbours.Where(u => u.objectOverMe.myStats.HPActual < u.objectOverMe.myStats.HPMaximaActual).Count() * IAValue) ;
    }

    public override void IAHability(FichaEnMapa user)
    {
        Habilidad(user, user.myTile);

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
