using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PointDisplay : MonoBehaviour
{

    [SerializeField] private GameObject[] currencyGraphics;

    public void HideTeamCurrency()
    {
        foreach (var graphic in currencyGraphics)
            if (graphic) graphic.SetActive(false);
    }

    public Image medidorProgreso;
    public TextMeshProUGUI puntos;

    public Color baseColor;
    public Color newColor;

    public void UpdatePoints(int points, int maxPoints)
    {
        puntos.text = $"{points}";
        medidorProgreso.fillAmount = (float)points / (float)maxPoints;
    }

    public void Danger(){
        StopAllCoroutines();
        StartCoroutine(Colorer());
    }

    public IEnumerator Colorer(){
        float aLapsOfTime = 0;
        float maxTime = 1f;
        float laps = 3;
        float lapseTime = maxTime/laps;
        float asistent = 0;


        while (aLapsOfTime < maxTime){
            asistent = aLapsOfTime;
            while (asistent >= 0){
                asistent -= lapseTime;
            }
            asistent += lapseTime;

            puntos.color = Color.Lerp(baseColor, newColor, asistent/lapseTime);
            aLapsOfTime += Time.deltaTime;
            yield return null;
        }
        puntos.color = baseColor;
        
    }
}
