using System.Collections;
using System.Collections.Generic;
//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.UI;
using System;

public class PrevievFill : MonoBehaviour
{
    public Image imageBar;
    public Transform end;
    public Transform begine;

    public Color disableColor;
    public Color mainColor;

    public Color failColor;

    public float blinquing;

    public float blinkTime;

    public bool suming;

    public GameObject Alarm;

    public void Update() {
        Blink();
    }

    public void Activate(bool activate){
        this.gameObject.SetActive(activate);
    }

    public void Place(float t){

        t = Math.Clamp(t, 0f, 1f);
        imageBar.transform.position = Vector3.Lerp(end.position, begine.position, t);
    }

    public void SetSize(float fillValue){
        imageBar.fillAmount = fillValue;
    }

    public void Blink(){

        if(suming){
            blinquing += Time.deltaTime;
            if(blinquing >= blinkTime){
                suming = false;
            }
        }else{
            blinquing -= Time.deltaTime;
            if(blinquing <= 0){
                suming = true;
            }
        }

        blinquing = Math.Clamp(blinquing, 0f, blinkTime);

        imageBar.color = Color.Lerp(disableColor, mainColor, blinquing/blinkTime);
    }

    public void ExpDisplay(float max, float actual, float plusValue){
        if(plusValue + actual >= max){
            if(Alarm){
                Alarm.SetActive(true);
            }
            SetSize((max -actual)/max);
            Place(1);
        }else{
            if(Alarm){
                Alarm.SetActive(false);
            }
            SetSize(plusValue/max);
            Place((actual+ plusValue)/max);
        }
    }

}
