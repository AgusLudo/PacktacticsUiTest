using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BuyUnit : Tecnica
{
    public Tile[] tilesIcanSpawn;
    public FichaEnMapa baseParaFicha;
    public TiposFichas unidadASpawnear;
    public int costoPuntos;
    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {

        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe == null && Array.IndexOf(tilesIcanSpawn, nei.tileType) != -1) myTrueNeigbours.Add(nei);
        }
        HexTyle[] regreso = myTrueNeigbours.ToArray();

        user.chosenSkill = this;

        return regreso;

    }

    public override void Habilidad(FichaEnMapa user, HexTyle objetivos)
    {
        if (user.myStats.puntosDeAccionActual >= Cost)
        {
            
            //user.transform.LookAt(objetivos.transform.position + new Vector3(0, 0.3f, 0));
            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            GameObject b = Instantiate(baseParaFicha.gameObject, objetivos.transform.position + new Vector3(0, 0.3f, 0), transform.rotation);
            FichaEnMapa f = b.GetComponent<FichaEnMapa>();
            f.myTile = objetivos;
            f.myStats = RecursosPersistentes.instancia.maker.MakeEnemy(unidadASpawnear, 1);
            f.team = TileManager.instance.currentTurn;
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
            objetivos.objectOverMe = f;
            objetivos.GetCatched(TileManager.instance.currentTurn, 0);
            RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].unidades.Add(f);
            user.ChangeActionPoints(-Cost);
            //user.myStats.puntosDeAccionActual -= Cost;
            BloqueDiccionario nuevo = RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn];
            nuevo.points -= costoPuntos;
            RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn] = nuevo;
            objetivos.objectOverMe.transform.LookAt(new Vector3(user.transform.position.x, objetivos.transform.position.y + 0.3f, user.transform.position.z));
            Instantiate(particles, objetivos.transform.position, objetivos.transform.rotation);
            Vector3 asister = user.myTile.transform.position + new Vector3(0, 0.3f, 0);
            if (user.myTile.tile.unitPosition) asister = user.myTile.tile.unitPosition.position;
            user.MoveMeDown(asister, 0.5f);
            //FindObjectOfType<AudioManager>().Play(soundName);
            TileManager.instance.ShowPoints();
        }

    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    string asistente = "";
    //    foreach (Tile i in tilesIcanSpawn)
    //    {
    //        asistente += $"{i.tileName}, ";
    //    }
    //    return $"invoca un <b>{unidadASpawnear.estadisticaslvl0.razaCriatura}</b> en un casillero de (<b>{asistente}</b>) por <b>{costoPuntos}</b> puntos";
    //}

    //public override string GeneralDescription()
    //{
    //    return $"{DevolverTexto(null)}"; ;
    //}

    //public override Sprite DevolverImagen()
    //{
    //    return unidadASpawnear.estadisticaslvl0.icono;
    //}

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    return $"{skillName}";
    //}

    public override bool CanUseMe(FichaEnMapa user)
    {

        return (user.myStats.puntosDeAccionActual >= Cost && RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= costoPuntos);

    }

    public override (bool, bool, bool) ReturnDisplayers()
    {
        return (true, true, false);
    }

    public override (Sprite, string) ReturnSpecialCost(FichaEnMapa usar)
    {
        return (defaulTSprite, $"{costoPuntos}");
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        return (0);
    }

    public override void IAHability(FichaEnMapa user)
    {
        //Habilidad(user, user.myTile);
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        return 0;
    }
}
