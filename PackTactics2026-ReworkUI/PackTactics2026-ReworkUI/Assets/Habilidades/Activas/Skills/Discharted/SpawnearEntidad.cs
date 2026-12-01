using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class SpawnearEntidad : Tecnica
{
    public Tile[] tilesIcanSpawn;
    public FichaEnMapa baseParaFicha;
    public TiposFichas unidadASpawnear;
    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe == null && Array.IndexOf(tilesIcanSpawn, nei.tileType) != -1) myTrueNeigbours.Add(nei);
        }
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
            //user.transform.LookAt(objetivos.transform.position + new Vector3(0, 0.3f, 0));
            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            FichaEnMapa f;
            if (DecorationPlace.instance != null)
            {
                if (DecorationPlace.instance.AskIfHave(unidadASpawnear))
                {

                    f = DecorationPlace.instance.GetToken(unidadASpawnear);
                    f.MoveMe(objetivos, 1, new Vector3(1, 7, 4));
                    if(f)if(f.baseFicha)f.baseFicha.EnableDisableBars(true);
                }
                else
                {
                    f = Instantiate(baseParaFicha, objetivos.transform.position + new Vector3(0, 0.3f, 0), transform.rotation);
                }
            }
            else
            {
                f = Instantiate(baseParaFicha, objetivos.transform.position + new Vector3(0, 0.3f, 0), transform.rotation);
            }
            //GameObject b = Instantiate(baseParaFicha.gameObject, objetivos.transform.position + new Vector3(0, 0.3f, 0), transform.rotation);
            //FichaEnMapa f = b.GetComponent<FichaEnMapa>();
            f.myTile = objetivos;
            f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(unidadASpawnear, 1);
            f.team = user.team;
            if (RecursosPersistentes.instancia.diccionarioEquipos.ContainsKey(user.team))
            {
                f.swampSkin(f.myStats.miOrigen, RecursosPersistentes.instancia.diccionarioEquipos[user.team].myKingdom, null, false);
            }
            else
            {
                f.swampSkin(f.myStats.miOrigen, null, null, false);
            }
            f.SwampModelBase(f.myStats.miOrigen /*, RecursosPersistentes.instancia.coloresEquipos[user.team].myterial*/);
            f.myStats.puntosDeAccionActual = 0;
            f.ChangeActionPoints(0);
            objetivos.objectOverMe = f;
            objetivos.GetCatched(user.team, 0);
            RecursosPersistentes.instancia.diccionarioEquipos[user.team].unidades.Add(f);
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            objetivos.objectOverMe.transform.LookAt(new Vector3(user.transform.position.x, objetivos.transform.position.y + 0.3f, user.transform.position.z));
            Instantiate(particles, objetivos.transform.position, objetivos.transform.rotation);
            Vector3 asister = user.myTile.transform.position + new Vector3 (0, 0.3f, 0);
            if (user.myTile.tile.unitPosition) asister = user.myTile.tile.unitPosition.position;
            user.MoveMeDown(asister, 0.5f);
            FindObjectOfType<AudioManager>().Play(soundName);
        }

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    string asistente = "";
    //    foreach (Tile i in tilesIcanSpawn)
    //    {
    //        if (asistente != "") asistente += $", ";
    //        asistente += $"{i.tileName}";
    //    }
    //    return $"Invoca un <b>{unidadASpawnear.estadisticaslvl0.razaCriatura}</b> en un casillero de (<b>{asistente}</b>).";
    //}

    //public override string GeneralDescription()
    //{
    //    return $"{DevolverTexto(null)}";
    //}

    public override Sprite DevolverImagen()
    {
        return unidadASpawnear.estadisticaslvl0.icono;
    }

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    return $"{skillName}";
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
