using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealAtCatch : GetCatchedAction
{
    public int heal;
    public TileManager sceneManager;
    public GameObject particlesInAllies;
    override public bool Ejecutar(HexTyle my)
    {
        if (sceneManager == null)
        {
            sceneManager = FindObjectOfType<TileManager>();
        }
        if (sceneManager != null)
            if (sceneManager.chosenOne != null)
        {
            sceneManager.chosenOne.GetHeal(heal);
                Vector3 vec= new Vector3 (this.transform.position.x + 0, this.transform.position.y +.3f, this.transform.position.z +0);
                if (particlesInAllies != null) Instantiate(particlesInAllies, vec, sceneManager.chosenOne.transform.rotation);
        }

        //Cambio(my);
        return destoyOnExecute;
    }

    override public string ReturnText()
    {
        return $"cura a la unidad que lo captura por {heal}";
    }
}
