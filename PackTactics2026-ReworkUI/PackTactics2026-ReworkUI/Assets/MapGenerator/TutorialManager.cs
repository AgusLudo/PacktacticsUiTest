using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using System.Linq;


[Serializable]
public struct CasillaCambio
{
    public Tile eTile;
    public Vector3Int cordenadas;
}

[Serializable]
public struct SpawnObstaculos
{
    public TiposFichas ficha;
    public Vector3Int[] posiciones;
}

public class TutorialManager : SpecialManagers
{

    public List<CasillaCambio> coordenadas;
    public Vector3Int casillaInicio;
    public SpawnObstaculos enemigos;
    public SpawnObstaculos decoraciones;
    public TiposFichas fichaInicio;
    public static TutorialManager insta;
    public GameObject highlight;
    public GameObject bloqueExplicacion;
    public FichaEnMapa chosenOne;
    public InfoDisplayer manageInterfaz;
    public float upDawnTime;
    public GenelarTextTranslader skillsDescription;
    public TileInfoDisplayer tiler;

    public override void Start()
    {
        insta = this;
        base.Start();
    }

    public override void GenerarMapa()
    {
        instance = this;
        tiles = new Dictionary<Vector3Int, HexTyle>();
        HexTyle[] hexTyles = GetComponentsInChildren<HexTyle>();
        //Debug.Log(transform.childCount);
        foreach (HexTyle hexTyle in hexTyles)
        {

            RegisterTile(hexTyle);
            SpawnTutorialGround(hexTyle.cubeCoordinate, specialTile);
        }

        foreach (HexTyle hexTyle in hexTyles)
        {
            List<HexTyle> neighborgs = GetNeighboregs(hexTyle);
            hexTyle.neigbours = neighborgs;
        }
        foreach(CasillaCambio casilla in coordenadas)
        {
            SpawnTutorialGround(casilla.cordenadas, casilla.eTile);
        }
        SpawnearInicio();
    }

    public void SpawnTutorialGround(Vector3Int pos, Tile casillaACambiar)
    {
        tiles[pos].updateTile(casillaACambiar);
    }

    public void SpawnearInicio()
    {
        TutorialSpawn(casillaInicio, RecursosPersistentes.instancia.coloresEquipos[1].myterial, 1, fichaInicio, 1, 0);
        foreach (Vector3Int i in enemigos.posiciones)
        {
            TutorialSpawn(i, RecursosPersistentes.instancia.coloresEquipos[2].myterial, 2, enemigos.ficha, 1, 0);
        }
        foreach (Vector3Int i in decoraciones.posiciones)
        {
            TutorialSpawn(i, RecursosPersistentes.instancia.coloresEquipos[0].myterial, 0, decoraciones.ficha, 1, 0);
        }
    }

    public void ChangeIcon(HexTyle tile)
    {
        if (tile.objectOverMe != null)
        {
            manageInterfaz.ActivateData(tile.objectOverMe, true);
        }
    }

    public void OnHighlightTile(HexTyle tile)
    {
        highlight.transform.position = tile.transform.position;
        bloqueExplicacion.SetActive(false);
        if (tile.objectOverMe != null)
        {
            if (chosenOne == null)
            {

                ChangeIcon(tile);
                if (tile.objectOverMe.team == 1)
                {
                    chosenOne = tile.objectOverMe;

                    if (chosenOne != null) SendHimUp(chosenOne);//chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.6f, 0);
                    manageInterfaz.ActiveSkillWindow(chosenOne, true);
                }
                else
                {
                    if (chosenOne != null)
                    {
                        Vector3 asister = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                        if (chosenOne.myTile.tile.unitPosition) asister = chosenOne.myTile.tile.unitPosition.position;
                        chosenOne.MoveMeDown(asister, upDawnTime);

                    }
                    //chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                    manageInterfaz.ActiveSkillWindow(chosenOne, false);
                }

            }
            else
            {
                foreach (HexTyle i in chosenOne.destinosDisponibles)
                {
                    i.tile.canMove.SetActive(false);
                }

                {
                    Vector3 asister = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                    if (chosenOne.myTile.tile.unitPosition) asister = chosenOne.myTile.tile.unitPosition.position;
                    chosenOne.MoveMeDown(asister, upDawnTime);

                } //chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);

                if (System.Array.IndexOf(chosenOne.destinosDisponibles, tile) != -1)
                {


                    chosenOne.chosenSkill.Habilidad(chosenOne, tile);
                    manageInterfaz.ActivateData(chosenOne, true);
                }
                else
                {
                    chosenOne.chosenSkill = null;
                    ChangeIcon(tile);

                    if (tile.objectOverMe.team == 1)
                    {
                        chosenOne = tile.objectOverMe;
                        if (chosenOne != null) SendHimUp(chosenOne);// chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.6f, 0);
                        manageInterfaz.ActiveSkillWindow(chosenOne, true);
                    }
                    else
                    {
                        chosenOne = null;
                        //if (chosenOne != null) chosenOne.MoveMe((chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0)), 0.5f);// chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                        manageInterfaz.ActiveSkillWindow(chosenOne, false);
                    }


                }
                if (chosenOne != null)
                {
                    chosenOne.destinosDisponibles = new HexTyle[0];
                    manageInterfaz.ActivateData(chosenOne, true);
                    if (chosenOne.chosenSkill != null)
                    {
                        if (chosenOne.chosenSkill.CanUseMe(chosenOne))
                        {
                            chosenOne.destinosDisponibles = chosenOne.chosenSkill.HabilidadCheck(chosenOne);
                            foreach (HexTyle i in chosenOne.destinosDisponibles)
                            {
                                i.tile.canMove.SetActive(true);
                            }
                            skillsDescription.LoadOptions(chosenOne.chosenSkill.DevolverTexto(chosenOne), "");
                            bloqueExplicacion.SetActive(true);
                        }//if (chosenOne.myStats.puntosDeAccionActual <= 0) chosenOne.particulaEnergia.SetActive(false);
                    }

                }
            }

        }
        else
        {
            if (chosenOne != null)
            {
                foreach (HexTyle i in chosenOne.destinosDisponibles)
                {
                    i.tile.canMove.SetActive(false);
                }
                if (System.Array.IndexOf(chosenOne.destinosDisponibles, tile) != -1)
                {

                    //if (chosenOne != null) StartCoroutine(chosenOne.MoveToTarget((chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0)), 0.5f));//chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                    chosenOne.chosenSkill.Habilidad(chosenOne, tile);
                    chosenOne.destinosDisponibles = new HexTyle[0];

                }
                else
                {
                    chosenOne.chosenSkill = null;
                    {
                        Vector3 asister = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);
                        if (chosenOne.myTile.tile.unitPosition) asister = chosenOne.myTile.tile.unitPosition.position;
                        chosenOne.MoveMeDown(asister, upDawnTime);

                    }
                    chosenOne.destinosDisponibles = new HexTyle[0];
                    chosenOne = null;
                }

                //if (chosenOne != null) StartCoroutine(chosenOne.MoveToTarget((chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0)), 0.5f));//chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.3f, 0);

                manageInterfaz.ActiveSkillWindow(chosenOne, false);
            }
            manageInterfaz.ActivateData(chosenOne, false);
        }
        tiler.GetCalled(tile);
        if (chosenOne != null)
        {
            //chosenOne.destinosDisponibles = new HexTyle[0];
            manageInterfaz.ActivateData(chosenOne, true);
            if (chosenOne.chosenSkill != null)
            {
                if (chosenOne.chosenSkill.CanUseMe(chosenOne))
                {
                    chosenOne.destinosDisponibles = chosenOne.chosenSkill.HabilidadCheck(chosenOne);
                    foreach (HexTyle i in chosenOne.destinosDisponibles)
                    {
                        i.tile.canMove.SetActive(true);
                    }
                    skillsDescription.LoadOptions(chosenOne.chosenSkill.DevolverTexto(chosenOne), "");
                    bloqueExplicacion.SetActive(true);
                }
            }
            if (chosenOne.myStats.puntosDeAccionActual <= 0) if (chosenOne.baseFicha) chosenOne.baseFicha.ActiveHaveStamina(false);

        }
    }

    public void testSkill(int tested)
    {
        foreach (HexTyle i in chosenOne.destinosDisponibles)
        {
            i.tile.canMove.SetActive(false);
        }
        chosenOne.destinosDisponibles = chosenOne.myStats.misHabilidades[tested].HabilidadCheck(chosenOne);
        foreach (HexTyle i in chosenOne.destinosDisponibles)
        {
            i.tile.canMove.SetActive(true);
        }
        skillsDescription.LoadOptions(chosenOne.myStats.misHabilidades[tested].DevolverTexto(chosenOne), "");
        bloqueExplicacion.SetActive(true);
    }

    public void EndTurn()
    {
        tiler.gameObject.SetActive(false);
        bloqueExplicacion.SetActive(false);
        if (chosenOne != null)
        {
            foreach (HexTyle i in chosenOne.destinosDisponibles)
            {
                i.tile.canMove.SetActive(false);
            }
            if (chosenOne != null) chosenOne.transform.position = chosenOne.myTile.tile.unitPosition.position;
            chosenOne = null;
        }

        {
            manageInterfaz.ActiveSkillWindow(chosenOne, false);
        }

        foreach (HexTyle tile in tiles.Values)
        {
            if (tile.ownewr == 1)
            {
                tile.tile.EndTurnAction();
                if (tile.objectOverMe != null)
                {
                    tile.objectOverMe.myStats.puntosDeAccionActual = tile.objectOverMe.myStats.puntosDeAccionMaximos;
                }
            }
        }
    }

    public void SendHimUp(FichaEnMapa unit)
    {
        {
            Vector3 vector = unit.transform.position;
            if (unit.myTile.tile.unitPosition) { vector = unit.myTile.tile.unitPosition.position; }
            unit.MoveMeUP(vector, upDawnTime);
        }
    }
}
