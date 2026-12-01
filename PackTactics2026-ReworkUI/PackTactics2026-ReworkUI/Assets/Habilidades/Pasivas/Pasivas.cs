using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public abstract class Pasivas : MonoBehaviour
{
    public string Descripcion;
    public string skillName;

    public abstract string DevolverTexto(FichaEnMapa user);

    public abstract void Habilidad(FichaEnMapa user, int turno);

    public abstract string DevolverNombre(FichaEnMapa user);

    public virtual Tuple<string, string> DevolverCaracteristicas(FichaEnMapa user)
    {
        return Tuple.Create(DevolverNombre(user), DevolverTexto(user));
    }
}
