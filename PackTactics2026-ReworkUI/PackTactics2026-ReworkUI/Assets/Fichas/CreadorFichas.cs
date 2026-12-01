using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public struct FichitaStruc
{
    public int FichaID;
    public int minLvl;
    public int maxLvl;
}


public class CreadorFichas : MonoBehaviour
{
    

    DexFichas dex;

    public EstadisticasFichasEspecificas MakeEnemy(TiposFichas IDFicha, int lvl)
    {
        //dex = RecursosPersistentes.instancia.fichasDex;
        EstadisticasFichasEspecificas ficha;
        //Debug.Log(IDFicha);
        //Debug.Log(dex);
        
        EstadisticasFichasBase asist = IDFicha.estadisticaslvl0;

        ficha.miOrigen = IDFicha;
        if (asist.posiblesNombresCriatura.Length > 0)
        {
            ficha.name = asist.posiblesNombresCriatura[Random.Range(0, asist.posiblesNombresCriatura.Length)];
        }
        else
        {
            ficha.name = asist.razaCriatura;
        }

        ficha.misHabilidades = SetSkills(asist);
        ficha.myPasiva = asist.myPasiva;

        ficha.lvl = lvl;
        ficha.exp = 0;
        ficha.fuerzaActual = 0;
        ficha.magiaActual = 0;
        ficha.destrezaActual = 0;
        ficha.puntosDeAccionMaximos = 0;
        ficha.puntosDeAccionActual = 0;
        ficha.HPMaximaActual = 0;
        ficha.HPActual = 0;

        ficha.fuerzaBuff = new List<Vector2Int>();
        ficha.magiaBuff = new List<Vector2Int>();
        ficha.destrezaBuff = new List<Vector2Int>();
        ficha.puntosDeBuff = new List<Vector2Int>();

        ficha = lvlStats(ficha, lvl);

        ficha.HPActual = ficha.HPMaximaActual;
        ficha.puntosDeAccionActual = ficha.puntosDeAccionMaximos;
        

        return ficha;
    }
    
    public Tecnica[] SetSkills(EstadisticasFichasBase asist)
    {
        
        Tecnica[] myArray = asist.movimientosGenerales;

        return myArray;
    }

    public EstadisticasFichasEspecificas lvlStats(EstadisticasFichasEspecificas ficha, int lvl)
    {
        dex = RecursosPersistentes.instancia.fichasDex;
        EstadisticasFichasBase asist = ficha.miOrigen.estadisticaslvl0;
        int i = FromBuffToInt(ficha.fuerzaBuff);
        
        ficha.fuerzaActual = asist.fuerzaBasica + (int)(asist.fuerzaPorNivel * (lvl - 1)) + i;

        i = FromBuffToInt(ficha.magiaBuff);

        ficha.magiaActual = asist.magiaBasica + (int)(asist.magiaPorNivel * (lvl - 1)) + i;

        i = FromBuffToInt(ficha.destrezaBuff);

        ficha.destrezaActual = asist.destrezaBasica + (int)(asist.destrezaPorNivel * (lvl - 1)) + i;

        i = FromBuffToInt(ficha.puntosDeBuff);

        int ActionAsist = ficha.puntosDeAccionActual - ficha.puntosDeAccionMaximos;
        //(asist.puntosDeAccion + (int)(asist.puntosDeAccionPorNivel * (lvl - 1))) - ficha.puntosDeAccionMaximos;
        ficha.puntosDeAccionMaximos = asist.puntosDeAccion + (int)(asist.puntosDeAccionPorNivel * (lvl - 1)) + i;

        int HPAsist = (asist.HPbase + (int)(asist.HPPorNivel * (lvl - 1))) - ficha.HPMaximaActual;
        ficha.HPMaximaActual = asist.HPbase + (int)(asist.HPPorNivel * (lvl - 1));

        ficha = VerifyMinimun(ficha);

        ficha.puntosDeAccionActual = ficha.puntosDeAccionMaximos + ActionAsist;
        if (ficha.puntosDeAccionActual < 0) ficha.puntosDeAccionActual = 0;
        ficha.HPActual = ficha.HPActual + HPAsist;

        return ficha;
    }

    public EstadisticasFichasEspecificas VerifyMinimun(EstadisticasFichasEspecificas ficha)
    {
        if (ficha.fuerzaActual < 1) ficha.fuerzaActual = 1;
        if (ficha.magiaActual < 1) ficha.magiaActual = 1;
        if (ficha.destrezaActual < 1) ficha.destrezaActual = 1;
        if (ficha.puntosDeAccionMaximos < 10) ficha.puntosDeAccionMaximos = 10;
        if (ficha.HPMaximaActual < 1) ficha.HPMaximaActual = 1;
        return ficha;
    }

    public int FromBuffToInt(List<Vector2Int> list)
    {
        int i = 0;
        foreach (Vector2Int slot in list)
        {
            i += slot.x;
        }
        return i;
    }

    public EstadisticasFichasEspecificas Evolve(TiposFichas nuevaID, EstadisticasFichasEspecificas IDFichaOriginal)
    {
        EstadisticasFichasEspecificas ficha = IDFichaOriginal;
        EstadisticasFichasBase asist = nuevaID.estadisticaslvl0;
        float asistenteHP = (float)ficha.HPActual / (float)ficha.HPMaximaActual;
        int puntosAccionFaltante = ficha.puntosDeAccionMaximos - ficha.puntosDeAccionActual;
        ficha.miOrigen = nuevaID;
        ficha.misHabilidades = SetSkills(ficha.miOrigen.estadisticaslvl0);
        ficha = lvlStats(ficha, ficha.lvl);
        ficha.HPActual = (int)(ficha.HPActual * asistenteHP);
        ficha.puntosDeAccionActual = ficha.puntosDeAccionMaximos - puntosAccionFaltante;
        return ficha;
    }
}
