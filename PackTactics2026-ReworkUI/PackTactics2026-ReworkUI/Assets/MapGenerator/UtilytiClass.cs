using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UtilytiClass
{
    public static Vector3 GetPositionFromHexFromCordinate(int column, int row, float radius = 1, bool isFlatToped = false)
    {

        float wedth;
        float height;
        float xPosition;
        float yPosition;
        bool shouldOffset;
        float horizontalDistance;
        float verticalDistance;
        float offset;
        float size = radius;

        if (!isFlatToped)
        {
            shouldOffset = (row % 2) == 0;
            wedth = Mathf.Sqrt(3) * size;
            height = 2f * size;

            horizontalDistance = wedth;
            verticalDistance = height * (3f / 4f);

            offset = (shouldOffset) ? wedth / 2 : 0;

            xPosition = (column * (horizontalDistance)) + offset;
            yPosition = (row * verticalDistance);
        }
        else
        {
            shouldOffset = (column % 2) == 0;
            wedth = 2f * size;
            height = Mathf.Sqrt(3f) * size;

            horizontalDistance = wedth * (3f / 4f);
            verticalDistance = height;

            offset = (shouldOffset) ? height / 2 : 0;
            xPosition = column * (horizontalDistance);
            yPosition = (row * (verticalDistance)) - offset;
        }
        return new Vector3(xPosition, 0, -yPosition);
    }

    public static Vector3Int offSetToCube(Vector2Int offset)
    {
        var q = offset.x - (offset.y + (offset.y % 2)) / 2;
        var r = offset.y;
        return new Vector3Int(q, r, -q - r);
    }
}
