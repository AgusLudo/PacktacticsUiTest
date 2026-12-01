using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FillDescriptionsPull : MonoBehaviour
{
    public List<EfectDescription> efectsPull;
    public EfectDescription defaultValue;
    public Transform fatherObjet;
    public void LoadPull(Efects[] factions)
    {
        int asister = factions.Length;
        if (asister < efectsPull.Count) asister = efectsPull.Count;
        for (int i = 0; i < asister; i++)
        {
            if (efectsPull.Count <= i)
            {
                AddLast();
            }
            if (!efectsPull[i])
            {
                AddExistent(i);
            }
            if (efectsPull[i])
            {
                if (i < factions.Length)
                {
                    efectsPull[i].LoadEfects(factions[i].myEfects);
                }
                else
                {
                    efectsPull[i].DisableGroup();
                }
            }
        }
    }

    public void AddExistent(int id)
    {
        if (!fatherObjet) return;
        if (!defaultValue) return;
        efectsPull[id] = (Instantiate(defaultValue, fatherObjet));
        efectsPull[id].transform.SetParent(fatherObjet);
    }

    public void AddLast()
    {
        if (!fatherObjet) return;
        if (!defaultValue) return;
        efectsPull.Add(Instantiate(defaultValue, fatherObjet));
        efectsPull[efectsPull.Count - 1].transform.SetParent(fatherObjet);
    }
}
