using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct TileChangeRelation
{
    public Tile origin;
    public Tile newTile;
    public int rate;
}

public class Tile : MonoBehaviour
{
    public Renderer myOwnewColor;
    public int pointsGiven;
    public HexTyle myHex;
    public GameObject canMove;

    public string tileName;

    public Sprite myIcon;

    public ParticleSystem myParticles;

    public string mySound;

    public SpecialParticleSpawnSistem particulaTriel;

    public TiposFichas[] posiblesMercados;

    public EndTurnActionTile[] accionesFinTurno;

    public GetCatchedAction[] accionesCaptura;

    public Tile[] posiblesTransformaciones;

    public GetCatchedActionBlock[] reactiveActions;

    public bool theyCanCome = false;

    public GameObject wayObject;

    public Tile BegineTile;

    public Transform unitPosition;

    public Transform ParticlePosition;

    public LenguageTexts[] names;

    virtual public int EndTurnAction()
    {

        int asist = 0;
        foreach (EndTurnActionTile i in accionesFinTurno)
        {
            if (i) asist += i.Ejecutar(this);
        }
        return asist;

    }

    public void CanMove(bool can, float diley)
    {
        theyCanCome = can;
        if (canMove != null)
        {

            if (can)
            {
                StartCoroutine(Wait(diley));
                //if (canMove.GetComponent<displayMove>() != null) canMove.GetComponent<displayMove>().Animate(diley);
            }
            else
            {
                canMove.SetActive(theyCanCome);
            }

        }
    }


    public IEnumerator Wait(float timer)
    {
        yield return new WaitForSeconds(timer);
        canMove.SetActive(theyCanCome);
        if (theyCanCome) if (canMove.GetComponent<displayMove>() != null) canMove.GetComponent<displayMove>().Animate(0);
    }


    virtual public void TheyCatchMe()
    {
        foreach (GetCatchedAction i in accionesCaptura)
        {
            //if (i != null) i.Ejecutar(this);
        }
    }

    public void PlayParticles()
    {
        if (myParticles != null) myParticles.Play();
    }
    virtual public void EverAction()
    {

    }

    virtual public Efects[] GetMyDescription()
    {
        string asist = "";

        Efects[] asister = new Efects[accionesFinTurno.Length];
        for (int i = 0; i < accionesFinTurno.Length; i++)
        {
            asister[i] = accionesFinTurno[i].DevolverTexto(this);
        }
        //foreach (EndTurnActionTile i in accionesFinTurno)
        //{
            
        //    if (i != null) asist += i.DevolverTexto(this);
        //}

        /*foreach (GetCatchedAction i in accionesCaptura)
        {
            if (i != null) asist += i.DevolverTexto(this);
        }*/

        //foreach (GetCatchedActionBlock i in myHex.accionesCaptura)
        //{
        //    if (i != null) asist += i.ReturnDescription();
        //}

        return asister;

        //return $"Esta casilla otorga {pointsGiven} puntos al inicio del turno.";
    }

    public IEnumerator Shine(float timer)
    {
        //RecursosPersistentes.instancia.glowingMaterial.SetColor("_ColorTeam", RecursosPersistentes.instancia.coloresEquipos[myHex.ownewr].myColor);
        myOwnewColor.material = RecursosPersistentes.instancia.glowingMaterial;
        yield return new WaitForSeconds(timer);
        myOwnewColor.material = RecursosPersistentes.instancia.coloresEquipos[myHex.ownewr].myterial;
    }

    public int wayUpdate(bool isActive)
    {
        if (wayObject)
        {
            wayObject.SetActive(isActive);
        }
        if(myHex) if(myHex.accionesCaptura.Count > 0) return 1;
        return 0;
    }

    /*public void BegineAction()
    {
        if (BegineTile)
        {

        }
    }*/

    public string ReturnName(Lenguage targetLenguage)
    {
        foreach (LenguageTexts l in names)
        {
            if (l.lenguage == targetLenguage)
            {
                return l.description;
            }
        }
        return tileName;
    }

    public LenguageTexts[] ReturnName()
    {
        return names;
    }

    virtual public void MakeSpecial()
    {

    }

    virtual public void CatchedAnimation()
    {

    }
}
