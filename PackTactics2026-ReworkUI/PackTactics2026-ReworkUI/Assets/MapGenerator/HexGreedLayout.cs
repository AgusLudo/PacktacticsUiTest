using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HexGreedLayout : MonoBehaviour
{
    [Header("Grid Settings")]
    public Vector2Int gridSize;

    [Header("Tile Settings")]
    public float outerSize = 1f;
    public float innerSize = 0f;
    public float height = 1f;
    public bool isFlatToped;
    public Material material;

    private void OnEnable()
    {
        LayautGrid();
    }

    /*public void OnValidate()
    {
        if (Application.isPlaying)
        {
            LayautGrid();
        }
    }*/

    void LayautGrid()
    {
        for (int y = 0; y <gridSize.y; y++)
        {
            for (int x = 0; x < gridSize.x; x++)
            {
                GameObject tile = new GameObject($"Hex {x}, {y}", typeof(HexRenderer));
                tile.transform.position = GetPositionFromHexFromCordinate(new Vector2Int(x, y));
                HexRenderer hexRenderer = tile.GetComponent<HexRenderer>();
                hexRenderer.isFlatTopped = isFlatToped;
                hexRenderer.outterSize = outerSize;
                hexRenderer.innerSize = innerSize;
                hexRenderer.height = height;
                hexRenderer.SetMaterial(material);
                hexRenderer.DrawMesh();
                tile.transform.SetParent(this.transform);
                //tile.SetParent(transform, true);
            }
        }
    }

    public Vector3 GetPositionFromHexFromCordinate(Vector2Int coordinate)
    {
        int columm = coordinate.y;
        int row = coordinate.x;
        float wedth;
        float height;
        float xPosition;
        float yPosition;
        bool shouldOffset;
        float horizontalDistance;
        float verticalDistance;
        float offset;
        float size = outerSize;

        if (!isFlatToped)
        {
            shouldOffset = (row % 2) == 0;
            wedth = Mathf.Sqrt(3) * size;
            height = 2f * size;

            horizontalDistance = wedth;
            verticalDistance = height * (3f / 4f);

            offset = (shouldOffset) ? wedth / 2 : 0;

            xPosition = (columm * (horizontalDistance)) + offset;
            yPosition = (row * verticalDistance);
        }
        else
        {
            shouldOffset = (columm % 2) == 0;
            wedth = 2f * size;
            height = Mathf.Sqrt(3f) * size;

            horizontalDistance = wedth * (3f / 4f);
            verticalDistance = height;

            offset = (shouldOffset) ? height / 2 : 0;
            xPosition = columm * (horizontalDistance);
            yPosition = (row * (verticalDistance)) - offset;
        }
        return new Vector3(xPosition, 0, -yPosition);
    }
}
