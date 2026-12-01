using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotonActivador : MonoBehaviour
{
    public GameObject myCambas;
    public MainMenue menu;

    public void Activate()
    {
        NewAudioManager.PlaySound(null, "ButtonPress");
        //AudioManager.instance.Play("ButtonPress");
        menu.CambiarMenu(myCambas);
    }
}
