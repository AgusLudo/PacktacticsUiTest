using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BuffAlly : Pasivas
{
    public Vector3Int buffFuerza;
    public Vector3Int buffDestreza;
    public Vector3Int buffMagia;
    public Vector3Int buffPuntosDeAccion;
    public int heal;
    public override string DevolverTexto(FichaEnMapa user)
    {
        return $"mejoraAliados";
    }

    public override void Habilidad(FichaEnMapa user, int turno)
    {
        var hex = user.myTile.neigbours.Where(tile => tile != null).Where(tile => tile.ownewr == user.team);
        foreach (HexTyle i in hex)
        {
            if (i.objectOverMe != null)
            {
                i.objectOverMe.GetBuffedLimitedBuff(buffFuerza, buffDestreza, buffMagia, buffPuntosDeAccion);
                /*i.objectOverMe.myStats.fuerzaBuff += buffFuerza;
                i.objectOverMe.myStats.destrezaBuff += buffDestreza;
                i.objectOverMe.myStats.magiaBuff += buffMagia;
                i.objectOverMe.myStats.puntosDeBuff += buffPuntosDeAccion;*/
                if (user.team == turno)
                {
                    i.objectOverMe.GetHeal(heal);
                }
                i.objectOverMe.myStats = RecursosPersistentes.instancia.maker.lvlStats(i.objectOverMe.myStats, i.objectOverMe.myStats.lvl);
                i.objectOverMe.baseFicha.UpdateLife(i.objectOverMe.myStats.HPActual, i.objectOverMe.myStats.HPMaximaActual);
            }
        }
    }

    public override string DevolverNombre(FichaEnMapa user)
    {
        return skillName;
    }
}
