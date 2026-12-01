using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FichaCapturable : FichaEnMapa
{
    TileManager myManager;
    public override void TakeDamage(int damage, float deley)
    {
        myStats.HPActual -= damage;

        if (myStats.HPActual <= 0)
        {
            //FindObjectOfType<AudioManager>().Play(destroySound);
            if (myManager == null) myManager = FindObjectOfType<TileManager>();
            RemoverDelDiccionario();
            Camera.main.GetComponent<CamaraShake>().Shake();
            team = myManager.currentTurn;
            myTile.GetCatched(myManager.currentTurn, 0);
            myStats.HPActual = myStats.HPMaximaActual;
            SwampModelBase(myStats.miOrigen);
            AddToDiccionario();

            //GetDestoy();
        }
        
        baseFicha.UpdateLife(myStats.HPActual, myStats.HPMaximaActual);
        UpdateMyBars();

    }
}
