using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Rendering;

[System.Serializable]
public struct ExpBlock
{
    public Faction[] factions;
    public float expMultiplier;
}

[System.Serializable]
public struct SkillKind
{
    public bool move;
    public bool atack;
    public bool randomiced;
}

public abstract class Tecnica : MonoBehaviour
{
    public int Cost;
    public string Descripcion;
    public string skillName;
    public GameObject particles;
    public Sprite myIcon;
    public Sprite iconoBoton;
    public string soundName;
    public Sprite defaulTSprite;
    public int IAValue;

    public float BasicExp;

    public ExpBlock[] expBlocks;

    public float efectcMultiplier;
    /*public Faction[] LowExpFactions;
    public float LowExp;
    public Faction[] HighExpFactions;
    public float HighExp;*/

    public LenguageTexts[] descriptionGame;

    public LenguageTexts[] descriptionSelector;

    public LenguageTexts[] skillTranslatedName;

    public SkillKind skillKind;


    public int MultiplyEfect(int origin)
    {
        if ((int)((float)origin * (float)efectcMultiplier / 100f) > 0)
        {
            return (int)((float)origin * (float)efectcMultiplier / 100f);
            
        }
        else
        {
            return 1;
        }    
    }

    public void SendToFiller(float max, float actual, FichaEnMapa user ,PrevievFill targetPlace, HexTyle[] targetPositions){
        if(targetPlace){
            float rise = ExpCounter(targetPositions, user);

            targetPlace.ExpDisplay(max, actual, rise);
        }
    }

    public abstract float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user);
    public abstract HexTyle[] HabilidadCheck(FichaEnMapa user);

    public abstract void Habilidad(FichaEnMapa user, HexTyle objetivos);

    public virtual LenguageTexts[] DevolverTexto(FichaEnMapa user) {
        LenguageTexts[] asister = (LenguageTexts[])descriptionGame.Clone();
        for (int i = 0; i < asister.Length; i++)
        {
            asister[i].description = ReplaceFuntion(asister[i].description);
            asister[i].description = ReplaceFuntion(asister[i].description, user);
        }
        return asister;
    }

    public virtual LenguageTexts[] GeneralDescription()
    {
        LenguageTexts[] asister = descriptionSelector;
        for(int i = 0; i <  asister.Length; i++)
        {
            asister[i].description = ReplaceFuntion(asister[i].description);
        }
        return asister;
    }

    public virtual LenguageTexts[] ReturnName()
    {
        return skillTranslatedName;
    }

    public virtual string ReplaceFuntion(string targetText)
    {
        targetText = targetText.Replace("-cost-", $"{Cost}");
        targetText = targetText.Replace("-%-", $"{efectcMultiplier}");

        return targetText;
    }

    public virtual string ReplaceFuntion(string targetText, FichaEnMapa unit)
    {
        if (!unit) return targetText;
        targetText = targetText.Replace("-unitHeal-", $"{MultiplyEfect(unit.myStats.magiaActual)}");
        targetText = targetText.Replace("-unitDamage-", $"{MultiplyEfect(unit.myStats.fuerzaActual)}");
        targetText = targetText.Replace("-unitHP-", $"{unit.myStats.HPActual}");
        targetText = targetText.Replace("-unitAP-", $"{unit.myStats.puntosDeAccionActual}");
        targetText = targetText.Replace("-unitMHP-", $"{unit.myStats.HPMaximaActual}");
        targetText = targetText.Replace("-unitMAP-", $"{unit.myStats.puntosDeAccionMaximos}");

        return targetText;
    }

    public virtual Sprite DevolverImagen()
    {
        return myIcon;
    }

    public virtual LenguageTexts[] DevolverNombre(FichaEnMapa user) {
        return ReturnName();
    }

    public virtual bool CanUseMe(FichaEnMapa user)
    {
        return (user.myStats.puntosDeAccionActual >= Cost);
    }

    public abstract int IAHabilityCheck(FichaEnMapa user);

    public abstract void IAHability(FichaEnMapa user);

    public virtual string DevolverCosto(FichaEnMapa user)
    {
        return $"{Cost}";
    }

    public virtual Sprite ReturnButtonSprite()
    {
        return iconoBoton;
    }

    public virtual Tuple<Sprite, LenguageTexts[], string> DevolverCaracteristicas(FichaEnMapa user)
    {
        return Tuple.Create(iconoBoton, DevolverNombre(user), DevolverCosto(user));//IA2-LINQ
    }

    public virtual (bool, bool, bool) ReturnDisplayers()
    {
        return (true, false, false);
    }

    public virtual (Sprite, string) ReturnBasiCost(FichaEnMapa usar)
    {
        return (defaulTSprite, DevolverCosto(usar));
    }
    public virtual (Sprite, string) ReturnSpecialCost(FichaEnMapa usar)
    {
        return (defaulTSprite, null);
    }

    public virtual (Sprite, string, Color) ReturnshowEfectValue(FichaEnMapa usar)
    {
        return (defaulTSprite, null, Color.white);
    }

    public virtual HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {
        return new HexTyle[0];
    }

    public virtual bool IsAlai(int myteam, int alaiTeam)
    {
        if (myteam == alaiTeam) return true;
        if (!RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(myteam)) return false;
        if (alaiTeam <= 0 || alaiTeam > RecursosPersistentes.instancia.diccionarioEquipos[myteam].alais.Length) return false;
        return (RecursosPersistentes.instancia.diccionarioEquipos[myteam].alais[alaiTeam - 1]);
    }

    public bool CheckArrayInArray(Faction[] tested, Faction[] origin)
    {
        foreach (Faction f in origin)
        {
            if (Array.IndexOf(tested, f) != -1) return true;
        }
        return false;
    }

    public virtual int GetExpAmount(int ValueOrigin, EstadisticasFichasBase ExperenceChecker){
        foreach (ExpBlock e in expBlocks)
        {
            if(CheckArrayInArray(ExperenceChecker.myFactions, e.factions))
            {
                if ((int)((float)ValueOrigin * (float)e.expMultiplier / 100f) > 0)
                {
                    return ((int)((float)ValueOrigin * (float)e.expMultiplier / 100f));
                }
                else
                {
                    return 1;
                }
            }
        }
        
        if ((int)((float)ValueOrigin * (float)BasicExp / 100f) > 0)
        {
            return((int)((float)ValueOrigin * (float)BasicExp / 100f));
        }
        else
        {
            return 1;
        }
    }

    public virtual void GiveExp(int ValueOrigin, FichaEnMapa targetToExp, EstadisticasFichasBase ExperenceChecker)
    {
        targetToExp.GetEXP(GetExpAmount(ValueOrigin, ExperenceChecker));
        // foreach (ExpBlock e in expBlocks)
        // {
        //     if(CheckArrayInArray(ExperenceChecker.myFactions, e.factions))
        //     {
        //         if ((int)((float)ValueOrigin * (float)e.expMultiplier / 100f) > 0)
        //         {
        //             targetToExp.GetEXP((int)((float)ValueOrigin * (float)e.expMultiplier / 100f));
        //         }
        //         else
        //         {
        //             targetToExp.GetEXP(1);
        //         }
        //         return;
        //     }
        // }
        
        // if ((int)((float)ValueOrigin * (float)BasicExp / 100f) > 0)
        // {
        //     targetToExp.GetEXP((int)((float)ValueOrigin * (float)BasicExp / 100f));
        // }
        // else
        // {
        //     targetToExp.GetEXP(1);
        // }
        // return;
    }

}
