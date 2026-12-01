using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointDisplayManager : MonoBehaviour
{
    public PointDisplay[] displayers;

    public void UpdatePoints(int ID, int points)
    {
        if (RecursosPersistentes.instancia && displayers.Length >= ID)
        {
            
            if (displayers[ID - 1])
            {
                displayers[ID - 1].gameObject.SetActive(true);
                displayers[ID - 1].UpdatePoints(points, RecursosPersistentes.instancia.maxPoints);
            }
        }
    }

    public void Danger(int place){
        if(displayers.Length >= place && place > 0){
            if(displayers[place - 1]){
                displayers[place-1].Danger();
            }
        }
    }
}
