using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System;

[ExecuteInEditMode]
public class HexTyle : MonoBehaviour
{
    public HexGenerationSetings settings;

    public Tile tileType;

    public Tile tile;

    public GameObject fow;

    public Vector2Int offSetCoordinate;

    public Vector3Int cubeCoordinate;

    public List<HexTyle> neigbours;

    public bool isDirty = false;

    public FichaEnMapa objectOverMe;

    public int timer = 0;

    public int ownewr = 0;

    public int cost = 1;

    public int logicValue = 0;

    public TileManager sceneManager;
    public TutorialManager tutorial;
    public bool updating = false;

    public List<GetCatchedActionBlock> accionesCaptura = new List<GetCatchedActionBlock>();

    public event Action<int> OnTileCaptured;

    

    public void Awake()
    {
        sceneManager = FindObjectOfType<TileManager>();
        tutorial = FindObjectOfType<TutorialManager>();
        //updateTile(tileType);
    }

    public void OnHighlightTile()
    {
        if (sceneManager != null)
            TileManager.instance.OnHighlightTile(this);
        else if (tutorial != null) TutorialManager.insta.OnHighlightTile(this);
    }

    public void OnSelectTile()
    {
        if (sceneManager != null)
            TileManager.instance.OnSelectTile(this);
    }


    public void updateTile(Tile newTile)
    {
        Destroy(tile.gameObject);
        updating = true;
        tileType = newTile;
        AddTile();
    }

    public void RollTileType()
    {
        if (RecursosPersistentes.instancia.posiblesTilesParaPartido.Length > 0)
        {
            int asister = 0;
            foreach (MakeTileRate rat in RecursosPersistentes.instancia.posiblesTilesParaPartido)
            {
                if (rat.tile && rat.rate > 0)
                {
                    asister += rat.rate;
                }
            }
            if (asister > 0)
            {
                asister = UnityEngine.Random.Range(0, asister+1);
                foreach (MakeTileRate rat in RecursosPersistentes.instancia.posiblesTilesParaPartido)
                {
                    if (rat.tile && rat.rate > 0)
                    {
                        asister -= rat.rate;
                        if (asister <= 0)
                        {
                            tileType = rat.tile;
                            return;
                        }
                    }
                    
                }
            }

            //tileType = RecursosPersistentes.instancia.posiblesTilesParaPartido[Random.Range( 0, RecursosPersistentes.instancia.posiblesTilesParaPartido.Length)];
        }
    }

    public void AddCatcheddAction(GetCatchedActionBlock newAction)
    {
        //Debug.Log(tile.tileName);
        bool process = true;
        for (int i = 0; i < accionesCaptura.Count; i++)
        {
            //Debug.Log("2");
            if (process) if (accionesCaptura[i] == null)
                {
                    //GameObject g = Instantiate(newAction.gameObject, transform);
                    accionesCaptura[i] = newAction.SpawnMe(this.transform);
                    process = false;
                    //accionesCaptura[i].SpawnMe(this.transform);
                }
        }
        if (process)
        {
            //Debug.Log("3");
            //GameObject g = Instantiate(newAction.gameObject, transform);
            accionesCaptura.Add(newAction.SpawnMe(this.transform));
            //accionesCaptura[accionesCaptura.Count -1].SpawnMe(this.transform);
        }
    }

    public void RemoveCatchedAction(List<int> listIndex)
    {
        HashSet<int> unicNumbers = new HashSet<int>();
        foreach (int i in listIndex)
        {
            unicNumbers.Add(i);
        }
        var sortedAndFilterList = unicNumbers.Where(value => value < accionesCaptura.Count).Where(value => value >= 0).OrderByDescending(value => value);
        foreach (int i in sortedAndFilterList)
        {
            accionesCaptura[i].GetRemoved();
            accionesCaptura.RemoveAt(i);
        }
    }

    public void PlayActions()
    {
        List<int> list = new List<int>();
        for (int i = 0; i < accionesCaptura.Count; i++)
        {
            bool destroy = false;
            if (accionesCaptura[i] != null)
            {
                destroy = accionesCaptura[i].PlayerPrefsFuntins(this);
            }
            if (destroy) list.Add(i);
        }
        RemoveCatchedAction(list);
    }

    public void AddTile()
    {
        GameObject g = GameObject.Instantiate(tileType.gameObject);
        tile = g.GetComponent<Tile>();

        if (this)
        {
            if (!gameObject.GetComponent<MeshCollider>())
            {
                MeshCollider collider = gameObject.AddComponent<MeshCollider>();

                collider.sharedMesh = tile.GetComponent<MeshCollider>().sharedMesh;

            }
            tile.transform.SetParent(transform);
            GetCatched(ownewr, 0);
            tile.myHex = this;
        }
    }

    public void AllTurnAction()
    {

    }

    public void SpawnerAction()
    {
        if (tile.BegineTile) if(ownewr != 0) updateTile(tile.BegineTile);
    }



    public void GetCatched(int newTeam, float timer)
    {
        //timer = 0;
        bool tileIsCatched = (ownewr != newTeam);
        ownewr = newTeam;
        StartCoroutine(changeMyColor(timer));
        if (ownewr != 0) tile.CatchedAnimation();
        if (!updating) PlayActions();
        if(newTeam == 1)
        {

            if(objectOverMe == null) tile.MakeSpecial();
        }
        OnTileCaptured?.Invoke(newTeam);
        updating = false;
    }

    public IEnumerator changeMyColor(float time)
    {
        float glowTime = .05f;
        //Debug.Log(time);
        yield return new WaitForSeconds(time);
        //tile.myParticles.startColor = RecursosPersistentes.instancia.coloresEquipos[ownewr].myColor;
        //tile.myParticles.startColor 
        if (ownewr != 0)tile.PlayParticles();
        if (tile.mySound != "" && ownewr != 0) FindObjectOfType<AudioManager>().Play(tile.mySound);
        if (ownewr != 0)
        {
            for (int i = 0; i < 5; i++)
            {
                tile.myOwnewColor.material = RecursosPersistentes.instancia.glowingMaterial;
                yield return new WaitForSeconds(glowTime);
                tile.myOwnewColor.material = RecursosPersistentes.instancia.coloresEquipos[ownewr].myterial;
                yield return new WaitForSeconds(glowTime);
            }
        }
        else
        {
            tile.myOwnewColor.material = RecursosPersistentes.instancia.coloresEquipos[ownewr].myterial;
        }

    }


    public List<HexTyle> GetNeighbors()    
    {
        return neigbours;
    }

    public void OnDrawGizmosSelected()
    {
        foreach (HexTyle neighbour in neigbours)
        {
            if (neighbour != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(transform.position, 0.1f);
                Gizmos.color = Color.white;
                Gizmos.DrawLine(transform.position, neighbour.transform.position);
            }
            
        }
    }

    public void ClearNeighboars()
    {
        List<HexTyle> asister = neigbours;
        neigbours = new List<HexTyle>();
        //neigbours = neigbours.Where(x => x).ToList();
        foreach (HexTyle h in asister)
        {
            if (h.name != "Borde")
            {
                neigbours.Add(h);
            }
            //Debug.Log(h.name);
        }
        
    }
}
