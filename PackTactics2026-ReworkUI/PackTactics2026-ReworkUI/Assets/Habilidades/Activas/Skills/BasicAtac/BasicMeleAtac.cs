using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BasicMeleAtac : Tecnica
{
    public int IABreakDecoration;
    public Vector3 stepsTimes;
    public float moveSpeed;

    


    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe != null) if(!IsAlai(user.team, nei.objectOverMe.team)) myTrueNeigbours.Add(nei);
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
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            objetivos.objectOverMe.PlayParticle(particles, user.characterModel.hitDelay);
            
            FindObjectOfType<AudioManager>().Play(soundName);

            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            objetivos.objectOverMe.transform.LookAt(new Vector3(user.transform.position.x, objetivos.objectOverMe.transform.position.y, user.transform.position.z));
            EstadisticasFichasBase asistentToExp;
            asistentToExp = objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0;
            user.Jumper(objetivos.objectOverMe);
            objetivos.objectOverMe.TakeDamage(MultiplyEfect(user.myStats.fuerzaActual), user.characterModel.hitDelay);
            GiveExp(MultiplyEfect(user.myStats.fuerzaActual), user, asistentToExp);
            /*if (CheckArrayInArray(objetivos.objectOverMe.myStats.miOrigen.estadisticaslvl0.myFactions, LowExpFactions))
            {
                if ((int)(user.myStats.fuerzaActual / 5) > 0)
                {
                    user.GetEXP((int)(user.myStats.fuerzaActual / 5));
                }
                else
                {
                    user.GetEXP(1);
                }
            }*/
            
            List<HexTyle> lista = new List<HexTyle>();

            //lista.Add(objetivos);
            lista.Add(user.myTile);
            user.transform.position = user.myTile.tile.unitPosition.transform.position;
            user.NewAnimation(0);
            //user.MoveMeDown(user.myTile.tile.unitPosition.position, 0.2f);
            //user.MoveMeMove(lista.ToArray(), moveSpeed, stepsTimes);

        }

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    return $"Causa <b>-unitDamage- puntos de da�o</b>.";
    //    "make <b>-unitDamage- damage points to a enemy"
    //}

    //public override string GeneralDescription()
    //{
    //    return $"gasta <b><color=blue> -cost- puntos de accion</color></b> y causando dano por <b><color=red>-%-% fuerza</color><b>";
    //    "use <b><color=blue> -cost- AP</color></b> and deal <b><color=red>-%-% fuerza</color><b> point of damage to a enemy"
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
        HexTyle[] asister = user.myTile.neigbours.Where(x => x.objectOverMe).Where(x => !IsAlai(user.team, x.ownewr)).ToArray();
        if (asister.Where(x => x.ownewr != 0).Any()) return IAValue;
        if (asister.Any()) return IABreakDecoration;
        return 0;
    }

    public override void IAHability(FichaEnMapa user)
    {
        HexTyle[] asister = user.myTile.neigbours.Where(x => x.objectOverMe).Where(x => !IsAlai(user.team, x.ownewr)).ToArray();
        HexTyle target;
        HexTyle[] seconAsist = asister.Where(x => x.ownewr != 0).ToArray();

        if (seconAsist.Any())
        {
            target = seconAsist.First();
            int asistentPower = MultiplyEfect(user.myStats.fuerzaActual);
            foreach (HexTyle h in seconAsist)
            {
                if (target.objectOverMe.myStats.HPActual <= asistentPower && h.objectOverMe.myStats.HPActual <= asistentPower)
                {
                    if (target.objectOverMe.myStats.HPActual < h.objectOverMe.myStats.HPActual)
                    {
                        target = h;
                    }
                }
                else
                {
                    if (target.objectOverMe.myStats.HPActual > h.objectOverMe.myStats.HPActual)
                    {
                        target = h;
                    }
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
        }
        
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
