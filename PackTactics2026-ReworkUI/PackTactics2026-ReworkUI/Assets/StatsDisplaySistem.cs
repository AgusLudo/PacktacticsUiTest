using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatsDisplaySistem : MonoBehaviour
{
    
    public TextMeshProUGUI lifeDisplay;
    public TextMeshProUGUI damageDisplay;
    public TextMeshProUGUI healDisplay;
    public TextMeshProUGUI stamineDisplay;
    public MovingBox moving;




    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(RecursosPersistentes.instancia.Controls.displayStats))
        {
            if (moving)
            {
                moving.Activate();
            }
            
        }
        
    }

    

    public void UpdateData(FichaEnMapa ficha)
    {
        if (ficha)
        {
            SetDamage(ficha);
            SetHeal(ficha);
            SetStamina(ficha);
            SetLife(ficha);
        }
    }
    public void SetDamage(FichaEnMapa ficha)
    {
        
        string text = "";
        int asister = 0;
        foreach (Vector2Int value in ficha.myStats.fuerzaBuff)
        {
            asister += value.x;
        }
        if (asister > 0)
        {
            text = $"<color=blue>{ficha.myStats.fuerzaActual}</color>";
        }else if (asister == 0)
        {
            text = $"<color=black>{ficha.myStats.fuerzaActual}</color>";
        }else
        {
            text = $"<color=red>{ficha.myStats.fuerzaActual}</color>";
        }
        if (damageDisplay) damageDisplay.text = text;
    }

    public void SetHeal(FichaEnMapa ficha)
    {

        string text = "";
        int asister = 0;
        foreach (Vector2Int value in ficha.myStats.magiaBuff)
        {
            asister += value.x;
        }
        if (asister > 0)
        {
            text = $"<color=blue>{ficha.myStats.magiaActual}</color>";
        }
        else if (asister == 0)
        {
            text = $"<color=black>{ficha.myStats.magiaActual}</color>";
        }
        else
        {
            text = $"<color=red>{ficha.myStats.magiaActual}</color>";
        }
        if (healDisplay) healDisplay.text = text;
    }

    public void SetStamina(FichaEnMapa ficha)
    {

        string text = "";
        int asister = 0;
        foreach (Vector2Int value in ficha.myStats.puntosDeBuff)
        {
            asister += value.x;
        }
        if (asister > 0)
        {
            text = $"<color=blue>{ficha.myStats.puntosDeAccionActual}/{ficha.myStats.puntosDeAccionMaximos}</color>";
        }
        else if (asister == 0)
        {
            text = $"<color=black>{ficha.myStats.puntosDeAccionActual}/{ficha.myStats.puntosDeAccionMaximos}</color>";
        }
        else
        {
            text = $"<color=red>{ficha.myStats.puntosDeAccionActual}/{ficha.myStats.puntosDeAccionMaximos}</color>";
        }
        if (stamineDisplay) stamineDisplay.text = text;

    }

    public void SetLife(FichaEnMapa ficha)
    {

        string text = "";
        float asister = (float)ficha.myStats.HPActual/(float)ficha.myStats.HPMaximaActual;
        if (asister > 0.75f)
        {
            text = $"<color=blue>{ficha.myStats.HPActual}/{ficha.myStats.HPMaximaActual}</color>";
        }
        else if (asister > 0.3f)
        {
            text = $"<color=yellow>{ficha.myStats.HPActual}/{ficha.myStats.HPMaximaActual}</color>";
        }
        else
        {
            text = $"<color=red>{ficha.myStats.HPActual}/{ficha.myStats.HPMaximaActual}</color>";
        }

        
        if (lifeDisplay) lifeDisplay.text = text;
    }
}
