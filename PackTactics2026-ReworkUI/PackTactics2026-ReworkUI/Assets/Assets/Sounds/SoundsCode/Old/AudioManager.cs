using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioMixerGroup mixer;

    //public SoundEffect[] Sounds;
    public SoundDex soundDex;

    private void Awake()
    {
        instance = this;

        foreach (var s in soundDex.Sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
            s.source.playOnAwake = s.playOnAwake;
            if (s.playOnAwake)
                s.source.Play();
            if (s.applyMix)
                s.source.outputAudioMixerGroup = s.Mix;
        }
    }

    public void ChangeParameters(string nombre, float pitch)
    {
        SoundEffect s = Array.Find(soundDex.Sounds, sound => sound.name == nombre);
        if (s != null)
            s.source.pitch = pitch;
        else
            print("El sonido: '" + nombre + "' no existe");
    }

    public void ChangePitch(string nombre, float pitch, float volume)
    {
        SoundEffect s = Array.Find(soundDex.Sounds, sound => sound.name == nombre);
        if (s != null)
        {
            s.source.pitch = pitch;
            s.source.pitch = volume;
        }
        else
            print("El sonido: '" + nombre + "' no existe");

    }

    public void Play(string nombre)
    {
        SoundEffect s = Array.Find(soundDex.Sounds, sound => sound.name == nombre);
        if(s != null) 
        {
            s.source.Play();
            
        } else
        {
            Debug.Log("El sonido: '" + nombre + "' no existe");
        }

    }

    public void Stop(string nombre)
    {
        SoundEffect s = null;
        foreach (var sound in soundDex.Sounds)
        {
            if (sound.name == nombre)
                s = sound;
        }

        if (s != null)
            s.source.Stop();
        else
            print("El sonido: '" + nombre + "' no existe");
    }
}
