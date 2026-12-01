using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[System.Serializable]
public class SoundEffect
{
    public GameObject parent;
    public string name;
    public AudioClip clip;
    public AudioMixerGroup Mix;
    [Range(0, 1)]
    public float volume;
    [Range(-3, 3)]
    public float pitch = 1;
    public bool playOnAwake;
    public bool loop;
    public bool applyMix;
    [HideInInspector]
    public AudioSource source;
    public SoundControler[] soundSlots;
    public float earlyDeat;
    public float maxDistance = 500;
    public float minDistance = 1;
}

