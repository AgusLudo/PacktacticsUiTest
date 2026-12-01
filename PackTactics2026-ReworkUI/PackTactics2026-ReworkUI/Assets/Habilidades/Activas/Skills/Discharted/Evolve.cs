using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Evolve : Tecnica
{
    public TiposFichas miNuevaForma;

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
            user.myStats = RecursosPersistentes.instancia.maker.Evolve(miNuevaForma, user.myStats);
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(user.team))
            {
                user.swampSkin(user.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[user.team].myKingdom, null, true);
            }
            else
            {
                user.swampSkin(user.myStats.miOrigen, null, null, true);
            }
            //user.swampSkin(user.myStats.miOrigen);
            //user.myStats.puntosDeAccionActual = 0;
            user.ChangeActionPoints(-user.myStats.puntosDeAccionActual);
        }
        

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    return $"Consume <b>todos los puntos de acci�n</b> de la unidad y le permite mejorar en <b>{miNuevaForma.estadisticaslvl0.razaCriatura}</b>.";
    //}

    //public override string GeneralDescription()
    //{
    //    return $"{DevolverTexto(null)}";
    //}

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    return $"{skillName}";
    //}

    public override string DevolverCosto(FichaEnMapa user)
    {
        return $"{user.myStats.puntosDeAccionActual}";
        
    }

    public override bool CanUseMe(FichaEnMapa user)
    {
        return (user.myStats.puntosDeAccionActual >= Cost && user.myStats.puntosDeAccionActual == user.myStats.puntosDeAccionMaximos);
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {


        List<HexTyle> aistente = new List<HexTyle>();

        aistente.Add(objetivos);

        return aistente.ToArray();
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        if (user.CanEvolve(user)) { return IAValue; } else { return 0; };
    }

    public override void IAHability(FichaEnMapa user)
    {
        Habilidad(user, user.myTile);
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        return 0;
    }
}
