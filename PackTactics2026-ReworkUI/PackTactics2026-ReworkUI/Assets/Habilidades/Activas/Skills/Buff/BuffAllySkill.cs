using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffAllySkill : Tecnica
{
    public GameObject particlesInAllies;

    public string sundAlly;

    public Vector3Int streight;
    public Vector3Int dextery;
    public Vector3Int magic;
    public Vector3Int actionPoints;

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
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            user.GetBuffedLimitedBuff(streight, dextery, magic, actionPoints);
            //user.GetHeal(user.myStats.magiaActual);
            foreach (HexTyle nei in user.myTile.neigbours)
            {
                if (nei != null)
                {
                    if (nei.objectOverMe != null)
                    {
                        if (IsAlai(user.team, nei.ownewr))
                        {
                            nei.objectOverMe.GetBuffedLimitedBuff(streight, dextery, magic, actionPoints);
                            Instantiate(particlesInAllies, (nei.objectOverMe.transform.position + new Vector3(0f, .6f, 0f)), nei.objectOverMe.transform.rotation);

                        }
                    }
                }
            }
            Instantiate(particlesInAllies, user.transform.position, user.transform.rotation);
            Instantiate(particles, user.transform.position, user.transform.rotation);
            FindObjectOfType<AudioManager>().Play(soundName);
            FindObjectOfType<AudioManager>().Play(sundAlly);
            user.transform.position = user.myTile.tile.unitPosition.transform.position;
            user.NewAnimation(2);

        }

    }

    public override LenguageTexts[] DevolverTexto(FichaEnMapa user)
    {
        LenguageTexts[] asisterForm = new LenguageTexts[2];
        string asist = "";
        asist = $"Aumenta";
        if (streight.x > 0)
        {
            asist = $"{asist} (<b>Fuerza en +{streight.x} m�ximo  +{streight.y}</b>, por <b>{streight.z} turnos<b>)";
        }
        if (dextery.x > 0)
        {
            asist = $"{asist} (<b>Destreza en +{dextery.x} m�ximo  +{dextery.y}</b>, por <b>{dextery.z} turnos<b>)";
        }
        if (magic.x > 0)
        {
            asist = $"{asist} (<b>Curaci�n en +{magic.x} m�ximo  +{magic.y}</b>, por <b>{magic.z} turnos<b>)";
        }
        if (actionPoints.x > 0)
        {
            asist = $"{asist} (<b><color=#39DBEC><u>+{actionPoints.x} AP</u></color> (máximo <color=#39DBEC><u>+{actionPoints.y} AP</u></color>)</b>, por <b>{actionPoints.z} turnos<b>)";
        }

        asist = $"{asist} de los aliados.";
        asisterForm[0].lenguage = Lenguage.Espaniol;
        asisterForm[0].description = asist;

        asist = $"Rise";
        if (streight.x > 0)
        {
            asist = $"{asist} (<b>streigh in +{streight.x} max  +{streight.y}</b> for <b>{streight.z} turns<b>)";
        }
        if (dextery.x > 0)
        {
            asist = $"{asist} (<b>dextery en +{dextery.x} max  +{dextery.y}</b>, for <b>{dextery.z} turns<b>)";
        }
        if (magic.x > 0)
        {
            asist = $"{asist} (<b>MaxHP in +{magic.x} max  +{magic.y}</b>, for <b>{magic.z} turns<b>)";
        }
        if (actionPoints.x > 0)
        {
            asist = $"{asist} (<b><color=#39DBEC><u>+{actionPoints.x} AP</u></color> (max <color=#39DBEC><u>+{actionPoints.y} AP</u></color>)</b>, for <b>{actionPoints.z} turns<b>)";
        }

        asist = $"{asist} allys arround.";

        asisterForm[1].lenguage = Lenguage.inglish;
        asisterForm[1].description = asist;

        //if ((int)RecursosPersistentes.instancia.myLenguage == 0)
        //{
        //    asist = $"Aumenta";
        //    if (streight.x > 0)
        //    {
        //        asist = $"{asist} (<b>Fuerza en +{streight.x} m�ximo  +{streight.y}</b>, por <b>{streight.z} turnos<b>)";
        //    }
        //    if (dextery.x > 0)
        //    {
        //        asist = $"{asist} (<b>Destreza en +{dextery.x} m�ximo  +{dextery.y}</b>, por <b>{dextery.z} turnos<b>)";
        //    }
        //    if (magic.x > 0)
        //    {
        //        asist = $"{asist} (<b>Curaci�n en +{magic.x} m�ximo  +{magic.y}</b>, por <b>{magic.z} turnos<b>)";
        //    }
        //    if (actionPoints.x > 0)
        //    {
        //        asist = $"{asist} (<b>Puntos de acci�n m�ximos en +{actionPoints.x} m�ximo +{actionPoints.y}</b>, por <b>{actionPoints.z} turnos<b>)";
        //    }

        //    asist = $"{asist} de los aliados.";
        //}
        //else if((int)RecursosPersistentes.instancia.myLenguage == 1)
        //{
        //    asist = $"Rise";
        //    if (streight.x > 0)
        //    {
        //        asist = $"{asist} (<b>streigh in +{streight.x} max  +{streight.y}</b> for <b>{streight.z} turns<b>)";
        //    }
        //    if (dextery.x > 0)
        //    {
        //        asist = $"{asist} (<b>dextery en +{dextery.x} max  +{dextery.y}</b>, for <b>{dextery.z} turns<b>)";
        //    }
        //    if (magic.x > 0)
        //    {
        //        asist = $"{asist} (<b>MaxHP in +{magic.x} max  +{magic.y}</b>, for <b>{magic.z} turns<b>)";
        //    }
        //    if (actionPoints.x > 0)
        //    {
        //        asist = $"{asist} (<b><color=#39DBEC><u>+{actionPoints.x} AP</u></color> (max <color=#39DBEC><u>+{actionPoints.y} AP</u></color>)</b>, for <b>{actionPoints.z} turns<b>)";
        //    }

        //    asist = $"{asist} allys arround.";
        //}

        return asisterForm;
    }

    public override LenguageTexts[] GeneralDescription()
    {
        return DevolverTexto(null);
    }

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    return $"{skillName}";
    //}

    public override (bool, bool, bool) ReturnDisplayers()
    {
        return (true, false, false);
    }


    public override (Sprite, string, Color) ReturnshowEfectValue(FichaEnMapa usar)
    {
        return (defaulTSprite, $"{((int)(usar.myStats.magiaActual))}", Color.green);
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {
        List<HexTyle> aistente = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei != null)
            {
                if (nei.objectOverMe != null)
                {
                    if (IsAlai(user.team, nei.objectOverMe.team))
                    {

                        aistente.Add(nei);
                        

                    }
                }
            }
        }
        aistente.Add(objetivos);

        return aistente.ToArray();
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        return 0;
    }

    public override void IAHability(FichaEnMapa user)
    {
        //Habilidad(user, user.myTile);
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        return 0;
    }
}
