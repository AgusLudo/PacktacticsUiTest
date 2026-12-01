using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;


public class Move : Tecnica
{
    public PathTrio _pf = new PathTrio();
    public Vector3 stepsTimes;
    public float moveSpeed;
    public Tile[] invalidTiles;
    public int IAJustSeeEnemies;
    public int IASeeRangeMultiplier;


    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {


        user.chosenSkill = this;
        if (CanUseMe(user))
        {
            return _pf.CheckRangeBFS(user.myTile, user.myStats.puntosDeAccionActual/ Cost, new Tile[0], invalidTiles).ToArray();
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
            (List<HexTyle> camino, int costo) = _pf.DestinoBFS(user.myTile, objetivos, new Tile[0], invalidTiles);

            user.myTile.objectOverMe = null;
            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));

            user.ChangeActionPoints(-(costo * Cost));

            user.myTile = objetivos;
            objetivos.objectOverMe = user;
            List<HexTyle> lista = new List<HexTyle>();
            float coutn = 0;
            foreach (HexTyle i in camino)
            {
                i.GetCatched(user.team, moveSpeed * coutn + (moveSpeed * 1.5f));
                coutn += 1;
                lista.Add(i);



            }


            user.MoveMeMove(lista.ToArray(), moveSpeed, stepsTimes);
        }
    }

    //public override string DevolverTexto(FichaEnMapa user)
    //{
    //    return $"Mueve a la unidad a una casilla libre consumiendo <color=blue><b>-cost- puntos de acci�n por cada casillero de distancia</b></color>.";
    //    "move the unit to a free space <color=blue><b>-cost- for tile</b></color>."
    //}

    //public override string GeneralDescription()
    //{
    //    return DevolverTexto(null);
    //}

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

    public override string DevolverCosto(FichaEnMapa user)
    {
        if (user.myStats.puntosDeAccionActual/Cost > 1)
        {
            return $"{Cost}-{user.myStats.puntosDeAccionActual/Cost}";
        }
        else
        {
            return $"{Cost}";
        }
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {
        (List<HexTyle> camino, int costo) = _pf.DestinoBFS(user.myTile, objetivos, new Tile[0], invalidTiles);
        return camino.ToArray();
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        if (!CanUseMe(user)) return 0;
        if (user.myTile.neigbours.Where(x => x.ownewr != 0).Where(x => !IsAlai(user.team, x.ownewr)).Where(x => x.objectOverMe).Any()) return 0;
        if (!_pf.CheckRangeBFS(user.myTile, (user.myStats.puntosDeAccionActual / Cost), new Tile[0], invalidTiles).Any()) return 0;
        if (_pf.CheckRangeBFS(user.myTile, (user.myStats.puntosDeAccionActual / Cost), new Tile[0], invalidTiles).Where(x => x.neigbours.Where(y => y.objectOverMe).Where(y => y.ownewr != 0).Where(y => !IsAlai(user.team, y.ownewr)).Any()).Any()) return IAValue;
        if (_pf.CheckRangeBFS(user.myTile, (user.myStats.puntosDeAccionActual / Cost) * IASeeRangeMultiplier, new Tile[0], invalidTiles).Where(x => x.neigbours.Where(y => y.objectOverMe).Where(y => y.ownewr != 0).Where(y => !IsAlai(user.team, y.ownewr)).Any()).Any()) return IAJustSeeEnemies;
        return 2;
    }

    public override void IAHability(FichaEnMapa user)
    {
        HexTyle[] area = _pf.CheckRangeBFS(user.myTile, (user.myStats.puntosDeAccionActual / Cost) * IASeeRangeMultiplier, new Tile[0], invalidTiles).Where(x=> x.neigbours.Where(y => y.objectOverMe).Where(y => y.ownewr != 0).Where(y => !IsAlai(user.team, y.ownewr)).Any()).ToArray();
        if (area.Any())
        {
            (List<HexTyle> asistWay, int asistCost) = _pf.DestinoBFS(user.myTile, area.First(), new Tile[0], invalidTiles);
            (List<HexTyle> asistWay2, int asistCost2) = (new List<HexTyle>(), 0);
            foreach (HexTyle a in area)
            {
                (asistWay2, asistCost2) = _pf.DestinoBFS(user.myTile, a, new Tile[0], invalidTiles);
                if (asistCost > asistCost2) (asistWay, asistCost) = (asistWay2, asistCost2);
            }
            if (asistCost * Cost <= user.myStats.puntosDeAccionActual)
            {
                Habilidad(user, asistWay.Last());
            }
            else
            {
                Habilidad(user, asistWay.Skip((user.myStats.puntosDeAccionActual / Cost) - 1).First());
            }
        }
        else
        {
            area = _pf.CheckRangeBFS(user.myTile, (user.myStats.puntosDeAccionActual / Cost) * IASeeRangeMultiplier, new Tile[0], invalidTiles).Where(x => x.neigbours.Where(y => y.objectOverMe).Where(y => !IsAlai(user.team, y.ownewr)).Any()).ToArray();
            if (area.Any())
            {
                (List<HexTyle> asistWay, int asistCost) = _pf.DestinoBFS(user.myTile, area.First(), new Tile[0], invalidTiles);
                (List<HexTyle> asistWay2, int asistCost2) = (new List<HexTyle>(), 0);
                foreach (HexTyle a in area)
                {
                    (asistWay2, asistCost2) = _pf.DestinoBFS(user.myTile, a, new Tile[0], invalidTiles);
                    if (asistCost > asistCost2) (asistWay, asistCost) = (asistWay2, asistCost2);
                }
                if (asistCost * Cost <= user.myStats.puntosDeAccionActual)
                {
                    Habilidad(user, asistWay.Last());
                }
                else
                {
                    Habilidad(user, asistWay.Skip((user.myStats.puntosDeAccionActual / Cost) - 1).First());
                }
            }
            else
            {
                area = _pf.CheckRangeBFS(user.myTile, (user.myStats.puntosDeAccionActual / Cost), new Tile[0], invalidTiles).ToArray();
                Debug.Log(area);
                Habilidad(user, area[Random.Range(0, area.Length)]);
            }
        }
        
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        return 0;
    }
}
