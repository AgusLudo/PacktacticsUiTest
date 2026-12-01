using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamaraShake : MonoBehaviour
{
    public float shakeDuration = 0.5f; // Duración del temblor en segundos.
    public float shakeMagnitude = 0.2f; // Magnitud del temblor.

    private Vector3 originalPosition;
    private float currentShakeDuration = 0f;

    /*void S()
    {
        if (currentShakeDuration > 0)
        {
            transform.localPosition = originalPosition + Random.insideUnitSphere * shakeMagnitude;

            currentShakeDuration -= Time.deltaTime;
        }
        else
        {
            currentShakeDuration = 0f;
            transform.localPosition = originalPosition;
        }
    }*/

    public void Shake()
    {
        StartCoroutine(Temblar(shakeDuration));
        /*originalPosition = transform.localPosition;
        currentShakeDuration = shakeDuration;*/
    }

    IEnumerator Temblar(float duracion)
    {
        originalPosition = transform.localPosition;

        while (currentShakeDuration < duracion)
        {
            transform.localPosition = originalPosition + Random.insideUnitSphere * shakeMagnitude;
            currentShakeDuration += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPosition;
        currentShakeDuration = 0;
    }
}
