using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnToMenue : MonoBehaviour
{
    public void Regreso()
    {
        RecursosPersistentes.instancia.winer = 0;
        RecursosPersistentes.instancia.scenManager.ChangeScene("ScenaMenuEntrada");
    }
    
}
