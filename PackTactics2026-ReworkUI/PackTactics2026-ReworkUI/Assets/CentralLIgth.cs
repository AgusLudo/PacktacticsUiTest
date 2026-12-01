using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CentralLIgth : MonoBehaviour
{
    public TileManager manager;
    // Start is called before the first frame update
    void Start()
    {
        if (manager == null) manager = TileManager.instance;
        //myControls = RecursosPersistentes.instancia.Controls;
        if (manager != null)
        {
            Vector2Int asistir = new Vector2Int(manager.generadorRandom.gridSize.x - 1, manager.generadorRandom.gridSize.y - 1);
            Vector3Int index = UtilytiClass.offSetToCube(asistir);
            Transform limitePosicionA = manager.tiles[index].transform;
            asistir = new Vector2Int(0, 0);
            index = UtilytiClass.offSetToCube(asistir);
            Transform limitePosicionB = manager.tiles[index].transform;

            transform.position = new Vector3(
                (limitePosicionA.position.x - limitePosicionB.position.x) / 2 + limitePosicionB.position.x,
                transform.position.y,
                //(limitePosicionA.position.y - limitePosicionB.position.y) / 2 + limitePosicionB.position.y,
                (limitePosicionA.position.z - limitePosicionB.position.z) / 2 + limitePosicionB.position.z
                );
        }
        
    }

    
}
