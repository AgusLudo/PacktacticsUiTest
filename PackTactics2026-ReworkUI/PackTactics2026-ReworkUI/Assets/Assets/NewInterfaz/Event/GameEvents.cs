using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class GameEvents : MonoBehaviour
{
    public string eventName;
    public string eventDescription;
    public Sprite eventIcon;
    public ParticleControl particle;
    public LenguageTexts[] eventNames;
    public LenguageTexts[] eventDescritopns;

    public virtual void PlayEvent(TileManager manager)
    {

    }

    public void PlayParticleinHex(HexTyle chosenHex)
    {
        if(particle && chosenHex)
        {
            Vector3 asistentPosition = chosenHex.transform.position;
            if (chosenHex.tile)
            {
                if (chosenHex.tile.ParticlePosition)
                {
                    Instantiate(particle.gameObject, chosenHex.tile.ParticlePosition);

                }
                
            }
        }
    }

    public virtual LenguageTexts[] ReturnDescription()
    {
        return eventNames;
    }

    public virtual LenguageTexts[] RetunrnName()
    {
        return eventDescritopns;
    }
}
