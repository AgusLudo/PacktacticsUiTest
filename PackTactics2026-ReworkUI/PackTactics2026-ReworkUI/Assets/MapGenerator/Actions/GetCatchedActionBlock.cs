using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetCatchedActionBlock : MonoBehaviour
{
    public GetCatchedAction[] myActions;
    public GetCatchedActionBlock myDecorationPrefav;
    public GameObject myCurrentDecoration;

    public GetCatchedActionBlock SpawnMe(Transform spawnPosition)
    {
        if (myDecorationPrefav != null)
        myCurrentDecoration = Instantiate(myDecorationPrefav.gameObject, spawnPosition);
        return myCurrentDecoration.GetComponent<GetCatchedActionBlock>();
    }

    public void GetRemoved()
    {

        if(myCurrentDecoration!= null) Destroy(myCurrentDecoration);
        Destroy(this.gameObject);
    }

    public bool PlayerPrefsFuntins(HexTyle tile)
    {
        bool destroy = false;
        foreach (GetCatchedAction i in myActions)
        {
            
            if (i != null)
            {
                
                if (destroy)
                {
                    i.Ejecutar(tile);
                }
                else
                {
                    destroy = i.Ejecutar(tile);
                }
            }
        }
        return destroy;
    }

    public string ReturnDescription()
    {
        string asist = "";
        foreach (GetCatchedAction i in myActions)
        {
            if (i != null) asist += i.ReturnText();
        }

        return asist;
    }
}
