using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LighniggCatch : GetCatchedAction
{
    public int damage;
    public GameObject particlesInAllies;
    override public bool Ejecutar(HexTyle my)
    {
        FichaEnMapa[] contados = new FichaEnMapa[0];
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            if (i != my.ownewr ) contados = contados.Concat(RecursosPersistentes.instancia.diccionarioEquipos[i].unidades).ToArray();
        }

        if (contados.Where(ficha => ficha != null).Any())
        {
            FichaEnMapa asist = contados.Where(ficha => ficha != null).OrderByDescending(ficha => ficha.myStats.HPActual)
                .FirstOrDefault();
            if (particlesInAllies != null) Instantiate(particlesInAllies, asist.transform.position, asist.transform.rotation);
            asist.TakeDamage(damage, 0);
            //Cambio(my);
            return destoyOnExecute;
        }
        return false;
    }

    override public string ReturnText()
    {
        return $"lanza un ataque a la unidad enemiga con mas HP y le causa {damage}";
    }
}
