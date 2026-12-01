using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct EstadisticasFichasEspecificas
{
    public TiposFichas miOrigen;
    public string name;
    public int lvl;
    public int exp;

    public Tecnica[] misHabilidades;
    public Pasivas[] myPasiva;
    public int fuerzaActual;
    public int magiaActual;
    public int destrezaActual;
    public int puntosDeAccionActual;
    public int puntosDeAccionMaximos;
    public int HPMaximaActual;
    public int HPActual;

    public List<Vector2Int> fuerzaBuff;
    public List<Vector2Int> magiaBuff;
    public List<Vector2Int> destrezaBuff;
    public List<Vector2Int> puntosDeBuff;

    public void AddBuffStreight(Vector2Int buff)
    {
        
        fuerzaBuff.Add(buff);
    }

    public void AddBuffMagic(Vector2Int buff)
    {
        magiaBuff.Add(buff);
    }

    public void AddBuffDestery(Vector2Int buff)
    {
        destrezaBuff.Add(buff);
    }

    public void AddBuffStamine(Vector2Int buff)
    {
        puntosDeBuff.Add(buff);
    }

    public void RemoveBuffStreight(int i)
    {
        if(fuerzaBuff.Count > i)
        {
            fuerzaBuff.RemoveAt(i);
        }
    }

    public void RemoveBuffMagic(int i)
    {
        if (magiaBuff.Count > i)
        {
            magiaBuff.RemoveAt(i);
        }
    }

    public void RemoveBuffDestery(int i)
    {
        if (destrezaBuff.Count > i)
        {
            destrezaBuff.RemoveAt(i);
        }
    }

    public void RemoveBuffStamine(int i)
    {
        if (puntosDeBuff.Count > i)
        {
            puntosDeBuff.RemoveAt(i);
        }
    }

    public void UpdateStreighBuff()
    {
        Vector2Int asister = new Vector2Int(0, 0);

        for (int i = fuerzaBuff.Count - 1; i >= 0; i -= 1)
        {
            asister = fuerzaBuff[i];
            asister.y -= 1;
            fuerzaBuff[i] = asister;
            if (fuerzaBuff[i].y <= 0) RemoveBuffStreight(i);
        }
    }

    public void UpdateDexteryBuff()
    {
        Vector2Int asister = new Vector2Int(0, 0);

        for (int i = destrezaBuff.Count - 1; i >= 0; i -= 1)
        {
            asister = destrezaBuff[i];
            asister.y -= 1;
            destrezaBuff[i] = asister;
            if (destrezaBuff[i].y <= 0) RemoveBuffDestery(i);
        }
    }

    public void UpdateMagicBuff()
    {
        Vector2Int asister = new Vector2Int(0, 0);

        for (int i = magiaBuff.Count - 1; i >= 0; i -= 1)
        {
            asister = magiaBuff[i];
            asister.y -= 1;
            magiaBuff[i] = asister;
            if (magiaBuff[i].y <= 0) RemoveBuffMagic(i);
        }
    }

    public void UpdateStamineBuff()
    {
        Vector2Int asister = new Vector2Int(0, 0);

        for (int i = puntosDeBuff.Count - 1; i >= 0; i -= 1)
        {
            asister = puntosDeBuff[i];
            asister.y -= 1;
            puntosDeBuff[i] = asister;
            if (puntosDeBuff[i].y <= 0) RemoveBuffStamine(i);
        }
    }

    public void UpdateAllBuff()
    {
        UpdateStreighBuff();
        UpdateDexteryBuff();
        UpdateMagicBuff();
        UpdateStamineBuff();
    }
}
