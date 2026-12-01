using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class RandomiserChoser : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /*public void ReturnChosenTile(Dictionary<Vector3Int, HexTyle> tiles)
    {
        if (RecursosPersistentes.instancia.probabilidadSpawn > 0) if (RecursosPersistentes.instancia.probabilidadSpawn >= UnityEngine.Random.Range(0, 100))
            {
                var asister = tiles.Values.Where(espacio => espacio != null).Where(espacio => espacio.objectOverMe == null).Where(espacio => !espacio.accionesCaptura.Where(espa => espa != null).Any()).Where(espacio => espacio.tile.reactiveActions.Where(espa => espa != null).Any()).ToList();
                if (asister.Any())
                {
                    HexTyle he = asister[UnityEngine.Random.Range(0, asister.Count)];
                    var ast = he.tile.reactiveActions.Where(espacio => espacio != null).ToArray();
                    GetCatchedActionBlock curretnToSpawn = RouletSistem.ChoseSlot(ast);
                    //he.updateTile(ast[UnityEngine.Random.Range(0, ast.Length)]);
                    if (curretnToSpawn)
                        he.AddCatcheddAction(curretnToSpawn);
                }
            }
    }*/
}
