using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PathTrio
{
    //Este codigo es en su totalidad provicional hasta tener el funcionamiento el codigo para el PathFinding que evalue la condicion de los Tiles correspondientes
    public List<HexTyle> CheckRangeBFS(HexTyle startingNode, int distancia, Tile[] freePass, Tile[] blockTile)
    {
        List<HexTyle> frontier = new List<HexTyle>();
        foreach (HexTyle i in startingNode.neigbours)
        {
            if (i != null)
            frontier.Add(i);
        }
        List<HexTyle> checkList = new List<HexTyle>();
        List<HexTyle> validList = new List<HexTyle>();
        List<HexTyle> lateCheck = new List<HexTyle>();
        bool repite = false;

        while (distancia > 0)
        {
            List<HexTyle> aistente = new List<HexTyle>();
            foreach (HexTyle i in frontier)
            {
                if (!i.objectOverMe && Array.IndexOf(blockTile, i.tileType) == -1)
                {
                    if (!checkList.Contains(i))
                    {
                        if (Array.IndexOf(freePass, i.tileType) != -1)
                        {
                            validList.Add(i);
                            checkList.Add(i);
                            repite = true;
                            foreach(HexTyle h in i.neigbours)
                            {
                                if (h != null)
                                    aistente.Add(h);
                            }
                        }
                        else
                        {
                            validList.Add(i);
                            checkList.Add(i);
                            foreach (HexTyle h in i.neigbours)
                            {
                                if (h != null)
                                    lateCheck.Add(h);
                            }
                        }
                    
                    }
                }
            }
            if (repite)
            {
                frontier = aistente;
                repite = false;
            }
            else
            {
                frontier = lateCheck;
                lateCheck = new List<HexTyle>();
                distancia -= 1;
            }
        }
        return validList;
    }

    public (List<HexTyle>, int) DestinoBFS(HexTyle startingNode, HexTyle destino, Tile[] freePass, Tile[] blockTile)
    {
        Dictionary<HexTyle, HexTyle> cameFrom = new Dictionary<HexTyle, HexTyle>();
        List<HexTyle> frontier = new List<HexTyle>();
        foreach (HexTyle i in startingNode.neigbours)
        {
            if (i != null)
            {


                cameFrom.Add(i, startingNode);
                frontier.Add(i);
            }
        }
        List<HexTyle> checkList = new List<HexTyle>();
        List<HexTyle> validList = new List<HexTyle>();
        List<HexTyle> lateCheck = new List<HexTyle>();
        List<HexTyle> aistente = new List<HexTyle>();
        List<HexTyle> priorityAistente = new List<HexTyle>();
        bool repite = false;

        
        
        cameFrom.Add(startingNode, null);
        int costo = 0;
        int asistToCut = 0;
        while (asistToCut < 10)
        {
            
            foreach (HexTyle i in frontier)
            {
                HexTyle current = i;
                if (current == destino)
                {
                    List<HexTyle> path = new List<HexTyle>();
                    while (current != startingNode)
                    {
                        path.Add(current);
                        current = cameFrom[current];
                        
                        //Debug.Log(asistToCut);
                    }
                    //if (Array.IndexOf(freePass, destino.tileType) != -1) costo -= 1;
                    path.Reverse();
                    return (path, costo +1);
                }
                if (!i.objectOverMe && Array.IndexOf(blockTile, i.tileType) == -1)
                {
                    if (!checkList.Contains(i))
                    {
                        if (Array.IndexOf(freePass, i.tileType) != -1)
                        {
                            validList.Add(i);
                            checkList.Add(i);
                            repite = true;
                            foreach (HexTyle h in i.neigbours)
                            {
                                if (h != null)
                                {


                                    if (Array.IndexOf(freePass, h.tileType) != -1)
                                    {
                                        if (!cameFrom.ContainsKey(h))
                                        {
                                            cameFrom.Add(h, i);
                                            priorityAistente.Add(h);
                                        }

                                    }
                                    else
                                    {
                                        if (!cameFrom.ContainsKey(h))
                                        {
                                            cameFrom.Add(h, i);
                                            aistente.Add(h);
                                        }
                                    }
                                }
                                
                                    
                            }
                        }
                        else
                        {
                            validList.Add(i);
                            checkList.Add(i);
                            foreach (HexTyle h in i.neigbours)
                            {
                                if (h != null)
                                    if (!cameFrom.ContainsKey(h))
                                {
                                    cameFrom.Add(h, i);
                                    lateCheck.Add(h);
                                }
                            }

                        }

                    }
                }
            }
            if (priorityAistente.Count > 0)
            {
                frontier = priorityAistente;
                priorityAistente = new List<HexTyle>();
            }
            else if(repite)
            {
                frontier = aistente;
                aistente = new List<HexTyle>();
                repite = false;
            }
            else
            {
                frontier = lateCheck;
                lateCheck = new List<HexTyle>();
                costo += 1;
                asistToCut += 1;
            }
            //Debug.Log(asistToCut);
        }


        
        return (validList, costo);
    }

    public List<HexTyle> CheckRangePlano(HexTyle startingNode, int distancia, Tile[] freePass, Tile[] blockTile)
    {
        List<HexTyle> frontier = new List<HexTyle>();
        foreach (HexTyle i in startingNode.neigbours)
        {
            if (i != null)
                frontier.Add(i);
        }
        List<HexTyle> checkList = new List<HexTyle>();
        List<HexTyle> validList = new List<HexTyle>();
        List<HexTyle> seeList = new List<HexTyle>();
        List<HexTyle> lateCheck = new List<HexTyle>();
        bool repite = false;

        while (distancia > 0)
        {
            List<HexTyle> aistente = new List<HexTyle>();
            foreach (HexTyle i in frontier)
            {
                    if (!checkList.Contains(i))
                    {
                        if (Array.IndexOf(freePass, i.tileType) != -1)
                        {
                            if (!i.objectOverMe && Array.IndexOf(blockTile, i.tileType) == -1) validList.Add(i);
                            checkList.Add(i);
                            
                            repite = true;
                            foreach (HexTyle h in i.neigbours)
                            {
                            if (h != null)
                                aistente.Add(h);
                            }
                        }
                        else
                        {

                            if (!i.objectOverMe && Array.IndexOf(blockTile, i.tileType) == -1) validList.Add(i);
                            checkList.Add(i);
                            foreach (HexTyle h in i.neigbours)
                            {
                            if (h != null)
                                lateCheck.Add(h);
                            }
                        }

                    }
            }
            if (repite)
            {
                frontier = aistente;
                repite = false;
            }
            else
            {
                frontier = lateCheck;
                lateCheck = new List<HexTyle>();
                distancia -= 1;
            }
        }
        return validList;
    }

    public (List<HexTyle>, int) DestinoBFSPlano(HexTyle startingNode, HexTyle destino, Tile[] freePass, Tile[] blockTile)
    {
        Dictionary<HexTyle, HexTyle> cameFrom = new Dictionary<HexTyle, HexTyle>();
        List<HexTyle> frontier = new List<HexTyle>();
        foreach (HexTyle i in startingNode.neigbours)
        {
            if (i != null)
            {
                cameFrom.Add(i, startingNode);
                frontier.Add(i);
            }
        }
        List<HexTyle> checkList = new List<HexTyle>();
        List<HexTyle> validList = new List<HexTyle>();
        List<HexTyle> lateCheck = new List<HexTyle>();
        List<HexTyle> aistente = new List<HexTyle>();
        List<HexTyle> priorityAistente = new List<HexTyle>();
        bool repite = false;



        cameFrom.Add(startingNode, null);
        int costo = 0;
        int asistToCut = 0;
        while (asistToCut < 10)
        {

            foreach (HexTyle i in frontier)
            {
                HexTyle current = i;
                if (current == destino)
                {
                    List<HexTyle> path = new List<HexTyle>();
                    while (current != startingNode)
                    {
                        path.Add(current);
                        current = cameFrom[current];

                        //Debug.Log(asistToCut);
                    }
                    //if (Array.IndexOf(freePass, destino.tileType) != -1) costo -= 1;
                    path.Reverse();
                    return (path, costo + 1);
                }

                    if (!checkList.Contains(i))
                    {
                        if (Array.IndexOf(freePass, i.tileType) != -1)
                        {
                            validList.Add(i);
                            checkList.Add(i);
                            repite = true;
                            foreach (HexTyle h in i.neigbours)
                            {
                            if (h != null)
                            {
                                if (Array.IndexOf(freePass, h.tileType) != -1)
                                {
                                    if (!cameFrom.ContainsKey(h))
                                    {
                                        cameFrom.Add(h, i);
                                        priorityAistente.Add(h);
                                    }

                                }
                                else
                                {
                                    if (!cameFrom.ContainsKey(h))
                                    {
                                        cameFrom.Add(h, i);
                                        aistente.Add(h);
                                    }
                                }
                            }


                            }
                        }
                        else
                        {
                            validList.Add(i);
                            checkList.Add(i);
                            foreach (HexTyle h in i.neigbours)
                            {
                            if (h != null)
                                if (!cameFrom.ContainsKey(h))
                                {
                                    cameFrom.Add(h, i);
                                    lateCheck.Add(h);
                                }
                            }

                        }

                    }

            }
            if (priorityAistente.Count > 0)
            {
                frontier = priorityAistente;
                priorityAistente = new List<HexTyle>();
            }
            else if (repite)
            {
                frontier = aistente;
                aistente = new List<HexTyle>();
                repite = false;
            }
            else
            {
                frontier = lateCheck;
                lateCheck = new List<HexTyle>();
                costo += 1;
                asistToCut += 1;
            }
            Debug.Log(asistToCut);
        }



        return (validList, costo);
    }

    public List<HexTyle> CheckRangeSalto(HexTyle startingNode, int distancia, Tile[] freePass, Tile[] blockTile)
    {
        List<HexTyle> frontier = new List<HexTyle>();
        foreach (HexTyle i in startingNode.neigbours)
        {
            if (i != null)
                frontier.Add(i);
        }
        List<HexTyle> checkList = new List<HexTyle>();
        List<HexTyle> validList = new List<HexTyle>();
        List<HexTyle> seeList = new List<HexTyle>();
        List<HexTyle> lateCheck = new List<HexTyle>();
        bool repite = false;

        while (distancia > 0)
        {
            List<HexTyle> aistente = new List<HexTyle>();
            foreach (HexTyle i in frontier)
            {
                if (!checkList.Contains(i))
                {
                    if (Array.IndexOf(freePass, i.tileType) != -1)
                    {
                        if (i.objectOverMe && i.objectOverMe != startingNode.objectOverMe) 
                        {
                            bool asistente = false;
                            foreach (HexTyle x in i.neigbours)
                            {
                                if (x != null)
                                    if (!x.objectOverMe && Array.IndexOf(blockTile, i.tileType) == -1) asistente = true;
                            }
                            if (asistente) validList.Add(i);
                        }
                        
                        checkList.Add(i);

                        repite = true;
                        foreach (HexTyle h in i.neigbours)
                        {
                            if (h != null)
                                aistente.Add(h);
                        }
                    }
                    else
                    {

                        if (i.objectOverMe && i.objectOverMe != startingNode.objectOverMe)
                        {
                            bool asistente = false;
                            foreach (HexTyle x in i.neigbours)
                            {
                                if (x != null)
                                    if (!x.objectOverMe && Array.IndexOf(blockTile, i.tileType) == -1) asistente = true;
                            }
                            if (asistente) validList.Add(i);
                        }
                        checkList.Add(i);
                        foreach (HexTyle h in i.neigbours)
                        {
                            if (h != null)
                                lateCheck.Add(h);
                        }
                    }

                }
            }
            if (repite)
            {
                frontier = aistente;
                repite = false;
            }
            else
            {
                frontier = lateCheck;
                lateCheck = new List<HexTyle>();
                distancia -= 1;
            }
        }
        return validList;
    }
}
