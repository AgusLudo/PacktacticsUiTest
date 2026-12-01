using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node : MonoBehaviour
{
    // Al final no uso este script
    
    public Node parent;
    public HexTyle target;
    public HexTyle destination;
    public HexTyle origin;

    public int baseCost;
    public int costFromOrigin;
    public int costToDestination;
    public int pathCost;
    
    public Node(HexTyle current, HexTyle origin, HexTyle destination, int pathCost)
    {
        parent = null;
        this.target = current;
        this.origin = origin;
        this.destination = destination;

        baseCost = 1;
        costFromOrigin = (int)Vector3Int.Distance(current.cubeCoordinate, origin.cubeCoordinate);
        costToDestination =(int)Vector3Int.Distance(current.cubeCoordinate, destination.cubeCoordinate);

        this.pathCost = pathCost;
    }

    public int GetCost()
    {
        return pathCost + baseCost + costFromOrigin + costToDestination;
    }

    public void SetParent(Node node)
    {
        this.parent = node;
    }
}
