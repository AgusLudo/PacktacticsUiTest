using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct SpawnerStruc
{
    public int creatureID;
    public int minLvl;
    public int maxLvl;
}
public class CreatureSpawner : MonoBehaviour
{
    /*
    public SpawnerStruc[] creaturesToSpawn;
    public List<GameObject> spawnedCreatures;
    public CreatureInMap basicEntity;
    public int maxCreatures;
    public CreatureMaker myMaker;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnedCreatures.Count < maxCreatures)
        {
            Vector3 posicion = new Vector3(transform.position.x + Random.Range(-10, 10), transform.position.y, transform.position.z + Random.Range(-10, 10));
            GameObject b = Instantiate(basicEntity.gameObject, posicion, transform.rotation);
            int randID = Random.Range(0, creaturesToSpawn.Length);
            b.GetComponent<CreatureInMap>().myself = myMaker.MakeCreature(creaturesToSpawn[randID].creatureID, Random.Range(creaturesToSpawn[randID].minLvl, creaturesToSpawn[randID].maxLvl+1));

            b.GetComponent<CreatureInMap>().swampSkin(b.GetComponent<CreatureInMap>().myself.Creatures);
            spawnedCreatures.Add(b);

        }
        for (int i = spawnedCreatures.Count -1; i >= 0; i--)
        {
            if (spawnedCreatures[i] == null) spawnedCreatures.RemoveAt(i);
        }
    }
    */
}
