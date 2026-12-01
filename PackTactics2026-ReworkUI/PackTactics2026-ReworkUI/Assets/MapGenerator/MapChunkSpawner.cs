using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapChunkSpawner : MonoBehaviour
{

    [Header("Map Settings")]
    public Vector2Int mapSize;
    public GameObject[] chunks;
    public int chunkSize;
    

    /*void OnEnable()
    {
        LayoutGrid();
    }*/

    // Update is called once per frame
    /*public void Update()
    {
        if (Input.GetKeyDown("B"))
        {
            LayoutGrid();
        }
    }*/


    public void LayoutGrid()
    {
        Clear();
        for (int y = 0; y < mapSize.y; y++)
        {
            for (int x = 0; x < mapSize.x; x++)
            {
                GameObject chunk = GameObject.Instantiate(chunks[Random.Range(0, chunks.Length)]);
                chunk.name = $"chunk (C{x}, R{y}";
                chunk.transform.position = UtilytiClass.GetPositionFromHexFromCordinate(chunkSize * x, chunkSize* y);
                chunk.transform.SetParent(transform, true);

                Vector2Int chunkCornerCoordinate = new Vector2Int(chunkSize * x, chunkSize * y);
                foreach(Transform child in chunk.transform)
                {
                    HexTyle tile = child.gameObject.GetComponent<HexTyle>();
                    tile.offSetCoordinate += new Vector2Int(chunkCornerCoordinate.x, chunkCornerCoordinate.y);

                    tile.cubeCoordinate = UtilytiClass.offSetToCube(tile.offSetCoordinate);
                    tile.gameObject.name = $"Hex (C{tile.offSetCoordinate.x}, R{tile.offSetCoordinate.y}";
                }
            }
        }
        
    }

    public void Clear()
    {
        List<GameObject> children = new List<GameObject>();

        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject child = transform.GetChild(i).gameObject;
            children.Add(child);
        }

        foreach (GameObject child in children)
        {
            DestroyImmediate(child, true);
        }
    }
}
