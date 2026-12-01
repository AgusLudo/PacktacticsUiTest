using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Pathfinding
{

    public List<HexTyle> StartAStar (HexTyle StartingNode, HexTyle GoalNode)
    {
        
        PriorityQueue<HexTyle> frontier = new PriorityQueue<HexTyle>();
        frontier.Put(StartingNode, 0);

        Dictionary<HexTyle, HexTyle> cameFrom = new Dictionary<HexTyle, HexTyle>();
        cameFrom.Add(StartingNode, null);

        Dictionary<HexTyle, int> costSoFar = new Dictionary<HexTyle, int>();
        costSoFar.Add(StartingNode, 0);


        while (frontier.Count > 0)
        {
            HexTyle current = frontier.Get();

            if (current == GoalNode)
            {
                List<HexTyle> path = new List<HexTyle>();
                HexTyle nodeToAdd = current;
                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (HexTyle next in current.GetNeighbors())
            {
                int newCost = costSoFar[current] + next.cost;
                if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next])
                {
                    if (costSoFar.ContainsKey(next))
                    {
                        costSoFar[next] = newCost;
                        cameFrom[next] = current;
                    }
                    else //if (newCost < costSoFar[next])
                    {
                        cameFrom.Add(next, current);
                        costSoFar.Add(next, newCost);
                    }
                    float priority = newCost + Vector3.Distance(next.transform.position, GoalNode.transform.position);
                    frontier.Put(next, priority);
                }
            }
        }
        return new List<HexTyle>();   
    }


    // IMPORTANTE: Si se va a utilizar algunas de los pathfinding, remplazar Node con lo que vayas a usar en el video
    
    public List<HexTyle> BFS(HexTyle startingNode, HexTyle goalNode)
    {
        Queue<HexTyle> frontier = new Queue<HexTyle>();
        frontier.Enqueue(startingNode);

        Dictionary<HexTyle, HexTyle> cameFrom = new Dictionary<HexTyle, HexTyle>();
        cameFrom.Add(startingNode, null);

        while (frontier.Count > 0)
        {
            HexTyle current = frontier.Dequeue();


            //current = goal 
            if (current == goalNode)
            {
                List<HexTyle> path = new List<HexTyle>();
                while (current != startingNode)
                {
                    path.Add(current);
                    current = cameFrom[current];
                }
                //path.append(start) # optional
                path.Reverse();
                return path;
            }

            foreach (var next in current.GetNeighbors())
            {
                if (next.objectOverMe != null) continue;

                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Enqueue(next);
                    cameFrom.Add(next, current);
                }
            }

        }

        return new List<HexTyle>();
    }

    public List<HexTyle> CheckTilesWithBFS(HexTyle startingNode, int MaxNumber)
    {
        Queue<HexTyle> frontier = new Queue<HexTyle>();
        frontier.Enqueue(startingNode);

        Dictionary<HexTyle, HexTyle> cameFrom = new Dictionary<HexTyle, HexTyle>();
        cameFrom.Add(startingNode, null);

        int MinNumber = 0;

        while (frontier.Count > 0)
        {
            HexTyle current = frontier.Dequeue();


/*
            //current = goal 
            if (current == goalNode)
            {
                List<HexTyle> path = new List<HexTyle>();
                while (current != startingNode)
                {
                    path.Add(current);
                    current = cameFrom[current];
                }
                //path.append(start) # optional
                path.Reverse();
                return path;
            }
*/
    

            

            TestBfs.instance.ChangeObjectColor(current.gameObject, Color.blue);
            foreach (var next in current.GetNeighbors())
            {
                if (next.objectOverMe != null) continue;

                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Enqueue(next);
                    cameFrom.Add(next, current);
                }
            }
            MinNumber += 1;

            if(MinNumber >= MaxNumber)
            {
                break;

            }

        }

        return new List<HexTyle>();
    }




}
