using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Sound", menuName = "Sound/SoundColection")]

public class SoundDex : ScriptableObject
{
    public SoundEffect[] Sounds;
    public SoundControler defaultControler;

    // Start is called before the first frame update
    public SoundEffect ReturnSound(string soundName)
    {
        SoundEffect s = Array.Find(Sounds, sound => sound.name == soundName); 
        if(s == null) return null;
        if(!s.clip) return null;
        if(!defaultControler) return s;
        if (s.soundSlots.Length == 0) return s;
        //List<SoundControler> asister = new List<SoundControler>();
        //for (int i = 0; i< s.soundSlots.Length; i++)
        //{
        //    if (!s.soundSlots[i])
        //    {
        //        s.soundSlots[i] = Instantiate(defaultControler).GetComponent<SoundControler>();
        //        s.soundSlots[i].LoadTime(s.clip.length, s.loop, s.earlyDeat);
        //        return s;
        //    }
        //    else
        //    {
        //        asister.Add(s.soundSlots[i]);
        //    }
        //}
        //SoundControler prepear = null;
        //float life = 0;
        //bool asisterAliveBool = false;
        //float cheeckedTime = 0;
        //foreach (SoundControler sc in asister)
        //{
        //    (life, asisterAliveBool) = sc.ReturnAlive();
        //    if (asisterAliveBool)
        //    {

        //    }
        //    else
        //    {
        //        if(life < cheeckedTime)
        //        {
        //            cheeckedTime = life;
        //            prepear = sc;
        //        }
        //    }
        //}
        //if (prepear)
        //{
        //    prepear.Kill();
        //    for (int i = 0; i < s.soundSlots.Length; i++)
        //    {
        //        if (!s.soundSlots[i])
        //        {
        //            s.soundSlots[i] = Instantiate(defaultControler).GetComponent<SoundControler>();
        //            s.soundSlots[i].LoadTime(s.clip.length, s.loop, s.earlyDeat);
        //            return s;
        //        }
        //    }
        //}
        
        return null;
    }
}
