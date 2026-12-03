using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sprint : Tecnica
{
    public PathTrio _pf = new PathTrio();

    public Tile[] freeTiles;
    public Vector3 stepsTimes;
    public float moveSpeed;
    public Tile[] invalidTiles;


    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        /*List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe == null) myTrueNeigbours.Add(nei);
        }
        HexTyle[] regreso = myTrueNeigbours.ToArray();

        user.chosenSkill = this;

        return regreso;*/

        user.chosenSkill = this;
        
        if (CanUseMe(user))
        {
            return _pf.CheckRangeBFS(user.myTile, 1, freeTiles, invalidTiles).ToArray();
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
            user.myTile.objectOverMe = null;
            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            //user.transform.LookAt(objetivos.transform.position + new Vector3(0, 0.3f, 0));
            user.MoveMe((objetivos), moveSpeed, stepsTimes);
            //user.transform.position = objetivos.transform.position + new Vector3(0, 0.3f, 0);
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            user.myTile = objetivos;
            objetivos.objectOverMe = user;
            objetivos.GetCatched(user.team, moveSpeed);
        }

            
        


    }

    public override LenguageTexts[] DevolverTexto(FichaEnMapa user)
    {
        LenguageTexts[] asisterForm = new LenguageTexts[2];
        string asistente = "";
        foreach (Tile i in freeTiles)
        {
            if (asistente != "") asistente += $", ";
            asistente += $"{i.ReturnName(Lenguage.Espaniol)}";
        }

        asisterForm[0].lenguage = Lenguage.Espaniol;
        asisterForm[0].description = $"Consume <b><color=#39DBEC><u>{Cost} AP</u></color></b> para moverse a un casillero. los casilleros que se encuentren en <b>la siguiente lista extienden el alcance ({asistente})</b>.";

        asistente = "";
        foreach (Tile i in freeTiles)
        {
            if (asistente != "") asistente += $", ";
            asistente += $"{i.ReturnName(Lenguage.inglish)}";
        }
        asisterForm[1].lenguage = Lenguage.inglish;
        asisterForm[1].description = $"consume <b><color=#39DBEC><u>{Cost} AP</u></color></b> and move to a tile. the tiles ({asistente}) extende the range</b>.";

        //if ((int)RecursosPersistentes.instancia.myLenguage == 0)
        //{

        //    return $"Consume <b>{Cost} puntos de acci�n</b> para moverse a un casillero. los casilleros que se encuentren en <b>la siguiente lista extienden el alcance ({asistente})</b>.";
        //}
        //else if ((int)RecursosPersistentes.instancia.myLenguage == 1)
        //{
        //    return $"consume <b>{Cost} Action points</b> and move to a tile. the tiles ({asistente}) extende the range</b>.";
        //}
        //return $"Consume <b>{Cost} puntos de acci�n</b> para moverse a un casillero. los casilleros que se encuentren en <b>la siguiente lista extienden el alcance ({asistente})</b>.";
        return asisterForm;
    }

    public override LenguageTexts[] GeneralDescription()
    {
        return DevolverTexto(null);
    }

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    string texto;
    //    if (user.myStats.puntosDeAccionActual > 1)
    //    {
    //        texto = $"{skillName}";
    //    }
    //    else
    //    {
    //        texto = $"{skillName}";
    //    }
    //    return texto;
    //}

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {


        List<HexTyle> aistente = new List<HexTyle>();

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
