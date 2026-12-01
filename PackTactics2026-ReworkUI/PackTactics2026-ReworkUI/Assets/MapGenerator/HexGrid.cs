using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class HexGrid : MonoBehaviour
{
    [Header("Grid Settings")]
    public Vector2Int gridSize;
    public float radius = 1f;
    public bool isFlatToped;
    public MeshCollider colition;

    public HexGenerationSetings settings;

    public Tile tileNoTile;

    public ManagerContornos myContornos;

    public void Clear()
    {
        List<GameObject> children = new List<GameObject>();

        for (int i = 0; i<transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            children.Add(child);
        }

        foreach(GameObject child in children)
        {
            DestroyImmediate(child, true);
        }
    }

    //[EditorButton("Layout")]
    /*private void Update()
    {
        if (Input.GetKeyDown("x"))
        {
            LayoutGrid();
        }
    }*/
    public void LayoutGrid()
    {
        gridSize = RecursosPersistentes.instancia.size;
        Clear();
        //Instantiate(myContornos.Equina1, UtilytiClass.GetPositionFromHexFromCordinate(-1, -1, radius, isFlatToped), transform.rotation);
        //Instantiate(myContornos.Equina2, UtilytiClass.GetPositionFromHexFromCordinate(gridSize.x, -1, radius, isFlatToped), transform.rotation);
        for (int x = -1; x <= gridSize.x; x++)
        {
            GameObject tile;
            tile = new GameObject($"Borde");
            tile.transform.position = UtilytiClass.GetPositionFromHexFromCordinate(x, -1, radius, isFlatToped);
            HexTyle hextile = tile.AddComponent<HexTyle>();
            hextile.settings = settings;
            hextile.tileType = tileNoTile;
            hextile.AddTile();
            hextile.offSetCoordinate = new Vector2Int(x, -1);
            hextile.cubeCoordinate = UtilytiClass.offSetToCube(hextile.offSetCoordinate);
            //Transform[] hijos = transform.GetComponentsInChildren<Transform>();
            tile.transform.SetParent(transform, true);
            Destroy(hextile);
        }
        for (int y = 0; y <gridSize.y; y++)
        {

            GameObject tile;
            tile = new GameObject($"Borde");
            tile.transform.position = UtilytiClass.GetPositionFromHexFromCordinate(-1, y, radius, isFlatToped);
            HexTyle hextile = tile.AddComponent<HexTyle>();
            hextile.settings = settings;
            hextile.tileType = tileNoTile;
            hextile.AddTile();
            hextile.offSetCoordinate = new Vector2Int(-1, y);
            hextile.cubeCoordinate = UtilytiClass.offSetToCube(hextile.offSetCoordinate);
            //Transform[] hijos = transform.GetComponentsInChildren<Transform>();
            tile.transform.SetParent(transform, true);
            Destroy(hextile);

            for (int x = 0; x < gridSize.x; x++)
            {
                tile = new GameObject($"Hex C{x}, R{y}");
                tile.transform.position = UtilytiClass.GetPositionFromHexFromCordinate(x, y, radius, isFlatToped);
                
                hextile = tile.AddComponent<HexTyle>();
                hextile.settings = settings;
                hextile.RollTileType();
                hextile.AddTile();

                hextile.offSetCoordinate = new Vector2Int(x, y);

                hextile.cubeCoordinate = UtilytiClass.offSetToCube(hextile.offSetCoordinate);
                Transform[] hijos = transform.GetComponentsInChildren<Transform>();
                


                foreach (Transform hijo in hijos)
                {
                    //hijo.position = new Vector3(0, 0, 0);
                }
                //hextile.gameObject.GetComponent<MeshCollider>().;
                tile.transform.SetParent(transform, true);
            }

            tile = new GameObject($"Borde");
            tile.transform.position = UtilytiClass.GetPositionFromHexFromCordinate(gridSize.x, y, radius, isFlatToped);
            hextile = tile.AddComponent<HexTyle>();
            hextile.settings = settings;
            hextile.tileType = tileNoTile;
            hextile.AddTile();
            hextile.offSetCoordinate = new Vector2Int(gridSize.x, y);
            hextile.cubeCoordinate = UtilytiClass.offSetToCube(hextile.offSetCoordinate);
            //Transform[] hijos = transform.GetComponentsInChildren<Transform>();
            tile.transform.SetParent(transform, true);
            Destroy(hextile);


        }
        for (int x = -1; x <= gridSize.x; x++)
        {
            GameObject tile;
            tile = new GameObject($"Borde");
            tile.transform.position = UtilytiClass.GetPositionFromHexFromCordinate(x, gridSize.y, radius, isFlatToped);
            HexTyle hextile = tile.AddComponent<HexTyle>();
            hextile.settings = settings;
            hextile.tileType = tileNoTile;
            hextile.AddTile();
            hextile.offSetCoordinate = new Vector2Int(x, gridSize.y);
            hextile.cubeCoordinate = UtilytiClass.offSetToCube(hextile.offSetCoordinate);
            //Transform[] hijos = transform.GetComponentsInChildren<Transform>();
            tile.transform.SetParent(transform, true);
            Destroy(hextile);
        }

    }

    
}
