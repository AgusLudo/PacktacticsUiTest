using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementAnimation : MonoBehaviour
{

    public AudioManager audioManager;

    public IEnumerator AnimationCoorrutine(AnimationStep[] steps)
    {
        foreach (AnimationStep s in steps)
        {
            Vector3 startingPosition = transform.position;
            Quaternion startingRotation = transform.rotation;
            if (s.haveSound)
            {
                if (s.canUseSpecialSound)
                {
                    PlaySound(s.sound);
                }
                else
                {
                    PlaySound(s.sound);
                }
            }
            float aLapsOfTime = 0;
            while (aLapsOfTime < s.duration)
            {
                transform.position = Vector3.Lerp(startingPosition, s.position, aLapsOfTime / s.duration);
                transform.rotation = Quaternion.Lerp(startingRotation, s.rotation, aLapsOfTime / s.duration);
                aLapsOfTime += Time.deltaTime;
                yield return null;
            }

        }
        this.gameObject.SetActive(false);
    }

    public void PlaySound(string soundName)
    {
        if (!audioManager) audioManager = FindObjectOfType<AudioManager>().GetComponent<AudioManager>();
        if (audioManager) audioManager.Play(soundName);
    }
}
