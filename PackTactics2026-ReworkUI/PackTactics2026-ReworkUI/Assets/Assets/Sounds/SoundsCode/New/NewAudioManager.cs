using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NewAudioManager : MonoBehaviour
{
    public static NewAudioManager instance;
    public SoundDex soundDex;
    public SoundCounteiner counteiner;
    // Start is called before the first frame update
    void Awake()
    {
        if (!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            if(instance != this) Destroy(this);
        }
    }

    public void ExecuteSound(GameObject fhater, string soundName)
    {
        if (!soundDex) return;
        SoundEffect sound = soundDex.ReturnSound(soundName);
        if(sound == null) return;
        SoundCounteiner s = null;
        if (counteiner)
        {
            s = Instantiate(counteiner);
            s.LoadTime(sound);
            if (fhater) { s.transform.SetParent(fhater.transform); s.transform.position = fhater.transform.position; }
        }
        
    }

    public static void PlaySound(GameObject fhater, string soundName)
    {
        if (instance)
        {
            instance.ExecuteSound(fhater, soundName);
        }
    }
}
