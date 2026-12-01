using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EverReload : Pasivas
{
    public override string DevolverTexto(FichaEnMapa user)
    {
        return $"siempre recarga puntos de accion";
    }

    public override void Habilidad(FichaEnMapa user, int turno)
    {
        if (user.myStats.puntosDeAccionActual < user.myStats.puntosDeAccionMaximos)
        {
            user.ChangeActionPoints(user.myStats.puntosDeAccionMaximos - user.myStats.puntosDeAccionActual);
        }
    }

    public override string DevolverNombre(FichaEnMapa user)
    {
        return skillName;
    }

    
}
