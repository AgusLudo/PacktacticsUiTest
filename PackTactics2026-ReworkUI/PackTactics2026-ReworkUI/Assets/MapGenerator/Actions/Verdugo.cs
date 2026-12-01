using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Verdugo : GetCatchedAction
{
    public GameObject particlesInAllies;
    override public bool Ejecutar(HexTyle my)
    {
        FichaEnMapa[] contados = new FichaEnMapa[0];
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            if (i != my.ownewr) contados = contados.Concat(RecursosPersistentes.instancia.diccionarioEquipos[i].unidades).ToArray();
        }

        if (contados.Where(ficha => ficha != null).Any())
        {
            FichaEnMapa asist = contados.Where(ficha => ficha != null).OrderBy(ficha => ficha.myStats.HPActual)
                .FirstOrDefault();
            if (particlesInAllies != null) Instantiate(particlesInAllies, asist.transform.position, asist.transform.rotation);
            asist.TakeDamage(asist.myStats.HPActual, 0);
            //Cambio(my);
            return destoyOnExecute;
        }

        return false;
    }

    override public string ReturnText()
    {
        return $"ejecuta a la unidad enemiga con menos HP";
    }
}
