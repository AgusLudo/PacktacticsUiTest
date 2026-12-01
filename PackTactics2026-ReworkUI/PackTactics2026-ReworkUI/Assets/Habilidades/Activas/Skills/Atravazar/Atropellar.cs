using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
public class Atropellar : Tecnica
{
    public PathTrio _pf = new PathTrio();
    public Vector3 stepsTimes;
    public float moveSpeed;
    //public float multiplicadorDeDa�o;
    public Tile[] invalidTiles;

    public int aditionalCost;


    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {



        user.chosenSkill = this;
        
        if (CanUseMe(user))
        {
            return _pf.CheckRangePlano(user.myTile, (user.myStats.puntosDeAccionActual - Cost) /aditionalCost, new Tile[0], invalidTiles).ToArray();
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
            List<EstadisticasFichasBase> asistentToExp = new List<EstadisticasFichasBase>();
            (List<HexTyle> camino, int costo) = _pf.DestinoBFSPlano(user.myTile, objetivos, new Tile[0], invalidTiles);

            //Debug.Log($"costo {costo}");


            user.myTile.objectOverMe = null;
            user.transform.LookAt(new Vector3(objetivos.transform.position.x, user.transform.position.y, objetivos.transform.position.z));
            
            user.ChangeActionPoints(-(costo + ((Cost - 1) * aditionalCost)));
            //user.myStats.puntosDeAccionActual -= (costo +1);
            user.myTile = objetivos;

            List<HexTyle> lista = new List<HexTyle>();
            float coutn = 0;
            int asistentPower = MultiplyEfect(user.myStats.fuerzaActual);
            foreach (HexTyle i in camino)
            {

                if (i.objectOverMe != null)
                {
                    if (i.objectOverMe.team != user.team)
                    {
                        if (!IsAlai(user.team, i.objectOverMe.team))
                        {
                            i.objectOverMe.PlayParticle(particles, user.characterModel.hitDelay);
                            
                            FindObjectOfType<AudioManager>().Play(soundName);
                            asistentToExp.Add(i.objectOverMe.myStats.miOrigen.estadisticaslvl0);
                            i.objectOverMe.TakeDamage(asistentPower, user.characterModel.hitDelay);
                            
                        }
                    }


                }
                if (i.objectOverMe == null) i.GetCatched(user.team, moveSpeed * coutn + (moveSpeed * 1.5f));
                coutn += 1;
                lista.Add(i);
            }
            foreach (EstadisticasFichasBase i in asistentToExp)
            {
                    {
                        GiveExp(asistentPower, user, i);
                    }
            }
            objetivos.objectOverMe = user;
            objetivos.GetCatched(user.team, moveSpeed * coutn + (moveSpeed * 1.5f));


            user.MoveMeMove(lista.ToArray(), moveSpeed, stepsTimes);
        }
    }

//    public override string DevolverTexto(FichaEnMapa user)
//    {
//        return $"Mueve a la unidad a una casilla libre consumiendo <b>-cost- puntos + -acost- puntos de acci�n</b> por cada casillero de distancia y da�ando las unidades en el camino por <b>-unitDamage-</b>.";
//        $"move the unit to a empty space for <b>-cost- AP + -acost- AP</b> for each tile and make <b>-unitDamage-</b> damage to all enemy units in the path.";
//    }
//}

//    public override string GeneralDescription()
//    {
//        return $"Se mueve a una casilla libre consumiendo <b><color=blue> -cost- + -acost-*casilla </color></b> y causando dano por <b><color=red>-%-% fuerza</color><b>";
//        $"move the unit to a empty space for <b><color=blue> -cost- + -acost-*tile </color></b> and make damage for <b><color=red>-%-% streight</color><b>"
//    }

    public override string ReplaceFuntion(string targetText)
    {
        targetText = targetText.Replace("-cost-", $"{Cost}");
        targetText = targetText.Replace("-%-", $"{efectcMultiplier}");
        targetText = targetText.Replace("-acost-", $"{aditionalCost}");

        return targetText;
    }

    //public override string DevolverNombre(FichaEnMapa user)
    //{
    //    /*string texto;
    //    if (user.myStats.puntosDeAccionActual > 2)
    //    {
    //        texto = $"{skillName} (2 - {user.myStats.puntosDeAccionActual})";
    //    }
    //    else
    //    {
    //        texto = $"{skillName} (2)";
    //    }*/
    //    return $"{skillName}";
    //    //return texto;
    //}

    public override string DevolverCosto(FichaEnMapa user)
    {
        if (user.myStats.puntosDeAccionActual > 2)
        {
            return $"{Cost}-{user.myStats.puntosDeAccionActual}";
        }
        else
        {
            return $"{Cost}";
        }
    }
    public override (bool, bool, bool) ReturnDisplayers()
    {
        return (true, false, true);
    }



    public override (Sprite, string, Color) ReturnshowEfectValue(FichaEnMapa usar)
    {
        return (defaulTSprite, $"{(MultiplyEfect(usar.myStats.fuerzaActual))}", Color.red);
    }

    public override HexTyle[] ReturnWay(FichaEnMapa user, HexTyle objetivos)
    {
        (List<HexTyle> camino, int costo) = _pf.DestinoBFSPlano(user.myTile, objetivos, new Tile[0], invalidTiles);
        TileManager t = FindObjectOfType<TileManager>();
        if(t){
            HexTyle[] h = camino.Where(x => x.ownewr != user.team).Where(x=> x.objectOverMe).ToArray();
            float maxExp = (float)((user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl) + user.myStats.miOrigen.estadisticaslvl0.experienciaBase);
            SendToFiller(maxExp, user.myStats.exp, user, t.manageInterfaz.LvlPreviever ,h);
            t.manageInterfaz.LvlPreviever.Activate(true);
        }
        return camino.ToArray();
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        if (!CanUseMe(user)) return 0;
        if (!_pf.CheckRangePlano(user.myTile, (user.myStats.puntosDeAccionActual - Cost) / aditionalCost, new Tile[0], invalidTiles).Any()) return 0;
        HexTyle[] asist = _pf.CheckRangePlano(user.myTile, (user.myStats.puntosDeAccionActual - Cost) / aditionalCost, new Tile[0], invalidTiles).ToArray();
        int getHiteds = 0;
        (List<HexTyle> savedWais, int forNoting) = _pf.DestinoBFSPlano(user.myTile, asist.FirstOrDefault(), new Tile[0], invalidTiles);
        List<HexTyle> testingWais;
        forNoting = 0;
        foreach (HexTyle h in asist)
        {
            (testingWais, forNoting) = _pf.DestinoBFSPlano(user.myTile, h, new Tile[0], invalidTiles);
            forNoting = testingWais.Where(x => x.objectOverMe).Where(x => x.ownewr != 0).Where(x => !IsAlai(user.team, x.ownewr)).Count();
            if (forNoting >= getHiteds)
            {
                getHiteds = forNoting;
                savedWais = testingWais;
            }
        }
        if (getHiteds > 0) return IAValue * getHiteds;
        return 1;
    }

    

    public override void IAHability(FichaEnMapa user)
    {
        HexTyle[] asist = _pf.CheckRangePlano(user.myTile, (user.myStats.puntosDeAccionActual - Cost) / aditionalCost, new Tile[0], invalidTiles).ToArray();
        int getHiteds = 0;
        (List<HexTyle> savedWais, int forNoting) = _pf.DestinoBFSPlano(user.myTile, asist.FirstOrDefault(), new Tile[0], invalidTiles);
        List<HexTyle> testingWais;
        forNoting = 0;
        foreach (HexTyle h in asist)
        {
            (testingWais, forNoting) = _pf.DestinoBFSPlano(user.myTile, h, new Tile[0], invalidTiles);
            forNoting = testingWais.Where(x => x.objectOverMe).Where(x => x.ownewr != 0).Where(x => !IsAlai(user.team, x.ownewr)).Count();
            if (forNoting >= getHiteds)
            {
                getHiteds = forNoting;
                savedWais = testingWais;
            }
        }
        if(getHiteds > 0)
        {
            Habilidad(user, savedWais.Last());
        }
        else
        {
            foreach (HexTyle h in asist)
            {
                (testingWais, forNoting) = _pf.DestinoBFSPlano(user.myTile, h, new Tile[0], invalidTiles);
                forNoting = testingWais.Where(x => x.objectOverMe).Where(x => !IsAlai(user.team, x.ownewr)).Count();
                if (forNoting >= getHiteds)
                {
                    getHiteds = forNoting;
                    savedWais = testingWais;
                }
            }
        }
        if (getHiteds > 0)
        {
            Habilidad(user, savedWais.Last());
        }
        else
        {
            Habilidad(user, asist.Last());
        }
        //Habilidad(user, user.myTile);
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        float returnerValue = 0;
        int asistentPower = MultiplyEfect(user.myStats.fuerzaActual);
        foreach (HexTyle h in targetPositions){
            if (h.objectOverMe){
                returnerValue += GetExpAmount(asistentPower, h.objectOverMe.myStats.miOrigen.estadisticaslvl0);
            }
        }
        return returnerValue;
    }
}
