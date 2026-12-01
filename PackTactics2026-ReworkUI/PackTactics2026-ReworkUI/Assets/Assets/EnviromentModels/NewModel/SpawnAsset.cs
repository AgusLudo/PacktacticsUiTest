using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

[Serializable]
public struct DecorationManagement
{
    public GameObject[] posibleDecorations;
    public Transform spawnPosition;
}

public class SpawnAsset : MonoBehaviour
{

    public DecorationManagement[] decorationList;
    // Start is called before the first frame update
    public virtual void Start()
    {
        foreach (DecorationManagement current in decorationList)
        {
            GameObject[] asistentArray;
            if (current.spawnPosition)
            {
                asistentArray = current.posibleDecorations.Where(x => x).ToArray();
                if (asistentArray.Any())
                {
                    int value = UnityEngine.Random.Range(0, asistentArray.Length);
                    GameObject b = Instantiate(asistentArray[value], current.spawnPosition.position, current.spawnPosition.rotation);
                    if (b) b.transform.SetParent(current.spawnPosition);
                }
            }
            
        }
    }
}
