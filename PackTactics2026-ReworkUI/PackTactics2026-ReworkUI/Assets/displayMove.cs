using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public struct Step
{
    public Vector3 relativePosition;
    public float neededTime;
}



public class displayMove : MonoBehaviour
{
    public GameObject prefavMoved;
    public Vector3 _startingPosition;
    public Step[] mySteps;
    public string sound;
    AudioManager soundManage;
    // Start is called before the first frame update


    public void Animate(float diley)
    {
        StopAllCoroutines();
        if (prefavMoved != null)
        {

            StartCoroutine(Fall(_startingPosition, mySteps, diley)); 
        }
    }
    

    public IEnumerator Fall(Vector3 start, Step[] steps, float diley)
    {
        if (NewAudioManager.instance) NewAudioManager.PlaySound(this.gameObject, sound);
        yield return new WaitForSeconds(diley);
        prefavMoved.transform.position = transform.position + _startingPosition;
        float elapsedTime = 0f;
        foreach (Step s in steps)
        {
            elapsedTime = 0f;
            Vector3 startingPosition = prefavMoved.transform.position;
            while (elapsedTime < s.neededTime)
            {
                prefavMoved.transform.position = Vector3.Lerp(startingPosition, transform.position + s.relativePosition, (elapsedTime / s.neededTime));
                elapsedTime += Time.deltaTime;
                yield return null; // Pausa hasta el siguiente frame.
            }
        }

        if(steps.Length >= 1)prefavMoved.transform.position = steps[steps.Length - 1].relativePosition + transform.position;
    }
}
