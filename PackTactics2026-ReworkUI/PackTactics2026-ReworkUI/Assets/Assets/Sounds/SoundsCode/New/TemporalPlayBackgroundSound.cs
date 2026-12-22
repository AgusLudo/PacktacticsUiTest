using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TemporalPlayBackgroundSound : MonoBehaviour
{
    public string soundName;
    public AudioManager myAudioManager;
    public float currentTime;
    public float maxTime = 15f;
    public float minTime = 0.5f;
    // Start is called before the first frame update
    void Start()
    {
        myAudioManager = FindObjectOfType<AudioManager>();
        if (myAudioManager)
        {
            myAudioManager.Play(soundName);
            currentTime = Random.Range(minTime, maxTime);
            //FindObjectOfType<AudioManager>()?.Play(soundName);
        }
        else
        {
            gameObject.SetActive(false);
        }


    }

    // Update is called once per frame
    void Update()
    {
        currentTime -= Time.deltaTime;
        if(currentTime <= 0)
        {
            myAudioManager.Play(soundName);
            currentTime = Random.Range(minTime, maxTime);
        }
    }
}
