using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetCatchedAction : MonoBehaviour
{

    public bool destoyOnExecute = true;
    public Sprite icon;

    //public Tile origen;

    public GameObject myDecorationPrefab;
    virtual public bool Ejecutar(HexTyle my)
    {
        //Cambio(my);
        return destoyOnExecute;
    }

    virtual public void Cambio(Tile my)
    {
        /*if (origen != null)
        my.myHex.updateTile(origen);*/
    }

    virtual public string ReturnText()
    {
        return $"";
    }

    virtual public Sprite ReturnSprite()
    {
        return icon;
    }
}
