using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LevelUpConfirmer : MonoBehaviour
{

    FichaEnMapa currentLevelCheck;
    public TextMeshProUGUI text;
    public float multiplier = 1;

    public void Close()
    {
        TileManager.instance.canInteract = true;
        this.gameObject.SetActive(false);
        if (TileManager.instance.chosenOne != null)
        {
            foreach (HexTyle i in TileManager.instance.chosenOne.destinosDisponibles)
            {
                i.tile.canMove.SetActive(false);
            }
            TileManager.instance.chosenOne.destinosDisponibles = new HexTyle[0];
        }
        
    }

    // Update is called once per frame
    public void Agree()
    {
        
        BloqueDiccionario nuevo = RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn];
        nuevo.points -= (int)((currentLevelCheck.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * currentLevelCheck.myStats.lvl) * multiplier);
        RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn] = nuevo;
        currentLevelCheck.DirectLevelUp(1);
        Close();
        TileManager.instance.ShowPoints();
        if (currentLevelCheck.CanActNow())
        {
            TileManager.instance.chosenOne = currentLevelCheck;
            if (TileManager.instance.chosenOne != null) TileManager.instance.SendHimUp(currentLevelCheck);//chosenOne.transform.position = chosenOne.myTile.transform.position + new Vector3(0, 0.6f, 0);
            TileManager.instance.manageInterfaz.ActiveSkillWindow(currentLevelCheck, true);
        }
        TileManager.instance.manageInterfaz.gameObject.SetActive(true);
        
    }

    public void Charge(FichaEnMapa user, float PriceMultiplier)
    {
        currentLevelCheck = user;
        multiplier = PriceMultiplier;
        this.gameObject.SetActive(true);
        TileManager.instance.canInteract = false;
        TileManager.instance.manageInterfaz.gameObject.SetActive(false);
        text.text = $"{(int)((user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl) * PriceMultiplier)}";
    }

}
