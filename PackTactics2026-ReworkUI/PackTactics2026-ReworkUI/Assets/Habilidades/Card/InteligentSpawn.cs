using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class InteligentSpawn : MonoBehaviour
{

    public Dictionary<GetCatchedActionBlock, int> dictionary = new Dictionary<GetCatchedActionBlock, int>();
    public int basicRouletValue = 5;

    public int priorityTurnOwner = 5;
    public int priorityNearOwner = 4;
    public int priorityMidel = 3;
    public int priorityNearEnemy = 2;
    public int priorityEnemy = 1;

    public int basicPriority = 1;
    public int growPriority = 2;

    // Start is called before the first frame update
    public void AddToMyDictionary(GetCatchedActionBlock newaction)
    {
        if (!dictionary.ContainsKey(newaction))
        {
            dictionary[newaction] = 0;
        }
        dictionary[newaction] += 2;
    }

    public int CheckFromDictionary(GetCatchedActionBlock newaction)
    {
        if (!dictionary.ContainsKey(newaction))
        {
            dictionary[newaction] = 0;
        }
        return dictionary[newaction];
    }

    public void SubstractToMyDictionary(GetCatchedActionBlock newaction)
    {
        if (!dictionary.ContainsKey(newaction))
        {
            dictionary[newaction] = 1;
        }
        dictionary[newaction] -= 1;
        if (dictionary[newaction] < 0) dictionary[newaction] = 0;
    }

    // Update is called once per frame
    public GetCatchedActionBlock ChoseSlot(GetCatchedActionBlock[] actionList)
    {
        return Roulet(actionList);
    }

    public GetCatchedActionBlock Roulet(GetCatchedActionBlock[] actionList)
    {
        int fullRoulet = 0;
        foreach (GetCatchedActionBlock action in actionList)
        {
            if (action)
            {
                int asister = basicRouletValue - CheckFromDictionary(action);
                if (asister <= 0) asister = 1;
                fullRoulet += asister;
            }
        }
        if (fullRoulet == 0) return null;

        int rouletValue = Random.Range(0, fullRoulet);
        foreach (GetCatchedActionBlock action in actionList)
        {
            if (action)
            {
                int asister = basicRouletValue - CheckFromDictionary(action);
                if (asister <= 0) asister = 1;
                rouletValue -= asister;
                if (rouletValue <= 0)
                {
                    AddToMyDictionary(action);
                    foreach (GetCatchedActionBlock act in actionList)
                    {
                        if (act)
                        {
                            if (act != action)
                            {
                                SubstractToMyDictionary(act);
                            }
                        }
                    }
                    return action;
                }
            }
        }
        return null;
    }

    public HexTyle ChoseTile(List<HexTyle> hexList)
    {
        int ruletTop = 0;
        foreach (HexTyle h in hexList)
        {
            h.logicValue = 0;
        }

        List<HexTyle> asistent = hexList.Where(h => h.ownewr == TileManager.instance.currentTurn).ToList();
        foreach (HexTyle a in asistent)
        {
            a.logicValue = priorityTurnOwner;
        }

        asistent = hexList.Where(h => h.logicValue == 0).Where(h => h.ownewr == 0).ToList();
        foreach (HexTyle a in asistent)
        {
            bool check = false;
            foreach (HexTyle n in a.neigbours)
            {
                if (n.ownewr == TileManager.instance.currentTurn) check = true;
            }
            if (check)a.logicValue = priorityNearOwner;
        }

        asistent = hexList.Where(h => h.logicValue == 0).Where(h => h.ownewr == 0).ToList();
        foreach (HexTyle a in asistent)
        {
            bool check = false;
            foreach (HexTyle n in a.neigbours)
            {
                if (n.ownewr != TileManager.instance.currentTurn && n.ownewr != 0) check = true;
            }
            if (check) a.logicValue = priorityNearEnemy;
        }

        asistent = hexList.Where(h => h.logicValue == 0).Where(h => h.ownewr == 0).ToList();
        foreach (HexTyle a in asistent)
        {
            a.logicValue = priorityMidel;
        }

        asistent = hexList.Where(h => h.logicValue == 0).ToList();
        foreach (HexTyle a in asistent)
        {
            a.logicValue = priorityEnemy;
        }

        foreach (HexTyle h in hexList)
        {
            ruletTop += h.logicValue;
        }

        int ruletValue = Random.Range(0, ruletTop);

        foreach (HexTyle h in hexList)
        {
            ruletValue -= h.logicValue;
            if (ruletValue <= 0) return h;
        }
        return hexList.FirstOrDefault();
    }

    public HexTyle PlaseForDecoration(List<HexTyle> hexList)
    {
        int ruletTop = 0;
        foreach (HexTyle h in hexList)
        {
            h.logicValue = basicPriority;
            foreach (HexTyle n in h.neigbours.Where(x => x == true))
            {
                if (n) if (n.objectOverMe == null) h.logicValue += growPriority;
            }
            //Debug.Log(h.logicValue);
        }
        foreach (HexTyle h in hexList)
        {
            ruletTop += h.logicValue;
        }
        int ruletValue = Random.Range(0, ruletTop);
        foreach (HexTyle h in hexList)
        {
            ruletValue -= h.logicValue;
            if (ruletValue <= 0) return h;
        }
        return hexList.FirstOrDefault();
    }
}
