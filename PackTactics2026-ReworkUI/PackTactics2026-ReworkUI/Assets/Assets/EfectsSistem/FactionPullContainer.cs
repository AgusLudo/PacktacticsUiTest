using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FactionPullContainer : MonoBehaviour
{
    public List<FactionIconContainer> factionPull;
    public FactionIconContainer defaultValue;
    public Transform fatherObjet;
    public void LoadPull(Faction[] factions)
    {
        if (factions == null) factions = new Faction[0];
        int asister = factions.Length;
        if(asister < factionPull.Count) asister = factionPull.Count;
        for (int i = 0; i < asister; i++)
        {
            if(factionPull.Count <= i)
            {
                AddLast();
            }
            if (!factionPull[i])
            {
                AddExistent(i);
            }
            if (factionPull[i])
            {
                if(i < factions.Length)
                {
                    factionPull[i].UpdateIcon(factions[i]);
                }
                else
                {
                    factionPull[i].Disactivate();
                }
            }
        }
    }

    public void AddExistent(int id)
    {
        if (!fatherObjet) return;
        if (!defaultValue) return;
        factionPull[id] = (Instantiate(defaultValue, fatherObjet));
        factionPull[id].transform.SetParent(fatherObjet);
    }

    public void AddLast()
    {
        if (!fatherObjet) return;
        if (!defaultValue) return;
        factionPull.Add(Instantiate(defaultValue, fatherObjet));
        factionPull[factionPull.Count - 1].transform.SetParent(fatherObjet);
    }
}
