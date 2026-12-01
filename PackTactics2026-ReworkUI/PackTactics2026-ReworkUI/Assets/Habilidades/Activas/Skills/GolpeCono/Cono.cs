using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class Cono : Tecnica
{
    public int IADestroyDecoration;
    public Vector3 stepsTimes;
    public float moveSpeed;

    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe != null) if (!IsAlai(user.team, nei.objectOverMe.team)) myTrueNeigbours.Add(nei);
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
            int asistentPower = MultiplyEfect(user.myStats.fuerzaActual);
            List<EstadisticasFichasBase> asistentToExp = new List<EstadisticasFichasBase>();
            HexTyle[] asis = user.myTile.neigbours.ToArray();
            List<HexTyle> aistente = new List<HexTyle>();
            foreach (HexTyle i in objetivos.neigbours)
            {
                if (i != null)
                    if (Array.IndexOf(asis, i) != -1)
                {
                    if(i.objectOverMe!= null) if(!IsAlai(user.team, i.objectOverMe.team)) aistente.Add(i);
                    
                }
            }
            user.Jumper(objetivos.objectOverMe);
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            objetivos.objectOverMe.PlayParticle(particles, user.characterModel.hitDelay);
            
            FindObjectOfType<AudioManager>().Play(soundName);
            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            objetivos.objectOverMe.transform.LookAt(new Vector3(user.transform.position.x, objetivos.transform.position.y + 0.3f, user.transform.position.z));
            asistentToExp.Add(objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0);
            objetivos.objectOverMe.TakeDamage(asistentPower, user.characterModel.hitDelay);
            foreach (HexTyle i in aistente)
            {
                i.objectOverMe.PlayParticle(particles, user.characterModel.hitDelay);
                i.objectOverMe.transform.LookAt(new Vector3(user.transform.position.x, i.transform.position.y + 0.3f, user.transform.position.z));
                asistentToExp.Add(i.objectOverMe.myStats.miOrigen.estadisticaslvl0);
                i.objectOverMe.TakeDamage(asistentPower, user.characterModel.hitDelay);
            }
            foreach (EstadisticasFichasBase i in asistentToExp)
            {
                {
                    GiveExp(asistentPower, user, i);
                }
            }
            List<HexTyle> lista = new List<HexTyle>();

            lista.Add(objetivos);
            lista.Add(user.myTile);

            user.transform.position = user.myTile.tile.unitPosition.transform.position;
            user.NewAnimation(0);
            //user.MoveMeMove(lista.ToArray(), moveSpeed, stepsTimes);

        }

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    return $"Causa <b> -unitDamage- puntos de da�o </b> a <b>un enemigo</b> y las <b>unidades junto a esta</b>.";
    //    "make -unitDamage- damage points to a enemy and the units arround him"
    //}

    //public override string GeneralDescription()
    //{
    //    return $"gasta <b><color=blue> -cost- puntos de accion</color></b> y causando dano por <b><color=red>-%-% fuerza</color><b> a las unidades junto al objetivo";
    //    "use <b><color=blue> -cost- action points</color></b> and deal <b><color=red>-%-% streight</color><b> points of damage to a unit and the units arround him"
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
        return (defaulTSprite, $"{MultiplyEfect(usar.myStats.fuerzaActual)}", Color.red);
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {

        HexTyle[] asis = user.myTile.neigbours.ToArray();
        List<HexTyle> aistente = new List<HexTyle>();
        foreach (HexTyle i in objetivos.neigbours)
        {
            if (i != null)
                if (Array.IndexOf(asis, i) != -1)
                {
                    if (i.objectOverMe != null) if (!IsAlai(user.team, i.objectOverMe.team)) aistente.Add(i);

                }
        }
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
        if (!CanUseMe(user)) return (0);
        HexTyle[] asis = user.myTile.neigbours.ToArray();
        int asitentCount;
        int savedCount = 0;
        HexTyle chosen = null;
        foreach (HexTyle h in user.myTile.neigbours)
        {
            asitentCount = 0;
            foreach (HexTyle i in h.neigbours)
            {
                if (i != null)
                    if (Array.IndexOf(asis, i) != -1)
                    {
                        if (i.objectOverMe != null)
                        {
                            if (user.team != 0 && i.objectOverMe.team == 0)
                            {
                                asitentCount += IADestroyDecoration;
                            }
                            else if (!IsAlai(user.team, i.objectOverMe.team))
                            {
                                asitentCount += IAValue;
                            }
                        } 
                    }
                if (savedCount < asitentCount) savedCount = asitentCount;
            }
        }
        

        return savedCount;
    }

    public override void IAHability(FichaEnMapa user)
    {
        /*HexTyle[] asister = user.myTile.neigbours.Where(x => x.objectOverMe).Where(x => x.ownewr != user.team).ToArray();
        HexTyle target;
        HexTyle[] seconAsist = asister.Where(x => x.ownewr != 0).ToArray();

        if (seconAsist.Any())
        {
            target = seconAsist.First();
            foreach (HexTyle h in seconAsist)
            {
                if (target.objectOverMe.myStats.HPActual > h.objectOverMe.myStats.HPActual)
                {
                    target = h;
                }
            }
            Habilidad(user, target);
        }
        else
        {
            if (asister.Any())
            {
                target = asister.First();
                foreach (HexTyle h in asister)
                {
                    if (target.objectOverMe.myStats.HPActual > h.objectOverMe.myStats.HPActual)
                    {
                        target = h;
                    }
                }
                Habilidad(user, target);
            }
        }*/
        HexTyle[] asis = user.myTile.neigbours.ToArray();
        int asitentCount;
        int savedCount = 0;
        HexTyle chosen = null;
        foreach (HexTyle h in user.myTile.neigbours)
        {
            asitentCount = 0;
            foreach (HexTyle i in h.neigbours)
            {
                if (i != null)
                    if (Array.IndexOf(asis, i) != -1)
                    {
                        if (i.objectOverMe != null)
                        {
                            if (user.team != 0 && i.objectOverMe.team == 0)
                            {
                                asitentCount += IADestroyDecoration;
                            }
                            else if (!IsAlai(user.team, i.objectOverMe.team))
                            {
                                asitentCount += IAValue;
                            }
                        }
                    }
                if (savedCount < asitentCount) { savedCount = asitentCount; chosen = i; };
            }
        }if (chosen) Habilidad(user, chosen);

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
