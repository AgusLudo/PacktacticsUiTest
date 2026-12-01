using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camaraInicio : MonoBehaviour
{
    public SpecialManagers manage;

    // Start is called before the first frame update
    public void Inicio()
    {
        Vector2Int asistir = new Vector2Int(manage.generadorRandom.gridSize.x - 1, manage.generadorRandom.gridSize.y - 1);
        Vector3Int index = UtilytiClass.offSetToCube(asistir);
        Transform limitePosicionA = manage.tiles[index].transform;
        asistir = new Vector2Int(0, 0);
        index = UtilytiClass.offSetToCube(asistir);
        Transform limitePosicionB = manage.tiles[index].transform;
        transform.position = new Vector3(
            (limitePosicionA.position.x - limitePosicionB.position.x) / 2 + limitePosicionB.position.x,
            (limitePosicionA.position.y - limitePosicionB.position.y) / 2 + limitePosicionB.position.y +30,
            (limitePosicionA.position.z - limitePosicionB.position.z) / 2 + limitePosicionB.position.z
            );
    }

    // Update is called once per frame
    void Start()
    {
        //Inicio();
    }
}
