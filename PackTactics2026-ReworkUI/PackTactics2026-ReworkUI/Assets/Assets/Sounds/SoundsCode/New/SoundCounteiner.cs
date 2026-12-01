using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundCounteiner : MonoBehaviour
{
    public AudioSource mySound;
    public float lifetime;
    public bool unmortal;
    // Start is called before the first frame update
    void Start()
    {
        if(!mySound) Destroy(gameObject);
    }

    public void LoadTime(SoundEffect newSound)
    {
        if (!mySound)
        {
            Destroy(gameObject);
            return;
        }
        mySound.clip = newSound.clip;
        mySound.volume = newSound.volume;
        mySound.pitch = newSound.pitch;
        mySound.loop = newSound.loop;
        mySound.playOnAwake = newSound.playOnAwake;
        mySound.Play();
        if (newSound.applyMix)
            mySound.outputAudioMixerGroup = newSound.Mix;
        mySound.minDistance = newSound.minDistance; // Distancia mínima
        mySound.maxDistance = newSound.maxDistance; // Distancia máxima
        //mySound.spatialBlend = 1.0f
        lifetime = mySound.clip.length;
        unmortal = mySound.loop;
    }

    public void Update()
    {
        if (!unmortal)
        {
            lifetime -= Time.deltaTime;
            if (lifetime <= 0) Destroy(gameObject);
        }
    }

}
