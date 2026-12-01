using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BeCarchedArround : Pasivas
{
    public override string DevolverTexto(FichaEnMapa user)
    {
        return $"es capturado al terminar un turno rodeado por tiles del mismo equipo";
    }

    public override void Habilidad(FichaEnMapa user, int turno)
    {
        var hex = user.myTile.neigbours.Where(tile => tile != null);
        if (hex.Any())
        {
            if (!hex.Where(tile => tile.ownewr != hex.First().ownewr).Any())
            {
                user.RemoverDelDiccionario();
                
                user.team = hex.First().ownewr;
                user.myTile.GetCatched(hex.First().ownewr, 0);
                user.SwampModelBase(user.myStats.miOrigen);
                user.AddToDiccionario();
            }
        }
    }

    public override string DevolverNombre(FichaEnMapa user)
    {
        return skillName;
    }
}
