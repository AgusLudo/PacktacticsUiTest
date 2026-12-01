using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DisplayTeamFeedBack : MonoBehaviour
{
    public float time = 1f;

    public FlagSistem banderaEquipoActivo;
    public GenelarTextTranslader teamName;

    public AnimationStep[] steps;

    public AudioManager audioManager;

    public Transform beginingPosition;
    public Transform endPosition;

    public Coroutine myCoroutine;

    public Sprite cover;

    public LenguageTexts[] newTurnText;


    public void UpdateTeam(int currentTeam)
    {
        
        
        if (banderaEquipoActivo != null)
        {
            if (teamName)
            {
                Debug.Log("Changing Turn Name");
                Debug.Log(RecursosPersistentes.instancia.equiposTraspaso[currentTeam - 1].nombreEquipo);
                //Debug.Log("runing");
                teamName.LoadOptions(ReplaceText(currentTeam), "turno nuevo equipo");
                banderaEquipoActivo.UpdateFlag(cover, RecursosPersistentes.instancia.coloresEquipos[currentTeam].factionIcon);
                    
                this.gameObject.SetActive(true);
                //PlaySound("SFX_SwapTurn");
                StopAllCoroutines();
                transform.position = beginingPosition.position;
                if (this.gameObject.activeInHierarchy) myCoroutine =  StartCoroutine(AnimationCoorrutine(myAnimationSteps()));
            }
            
        }
        
        
    }

    //Turno del equipo -team-

    //-team- turn

    public LenguageTexts[] ReplaceText(int currentTeam)
    {
        LenguageTexts[] asister = new LenguageTexts[newTurnText.Length];
        for (int i = 0; i < asister.Length; i++)
        {
            asister[i].lenguage = newTurnText[i].lenguage;
            asister[i].description = newTurnText[i].description.Replace("-team-", $"{RecursosPersistentes.instancia.equiposTraspaso[currentTeam - 1].nombreEquipo}");
        }
        return asister;
    }

    public void PlaySound( string soundName)
    {
        if (audioManager == null) audioManager = FindObjectOfType<AudioManager>().GetComponent<AudioManager>();
        if (audioManager != null) audioManager.Play(soundName);
    }

    void OnEnable()
    {
        transform.position = new Vector3(2000, 2000, 0);
    }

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

    public IEnumerator DisplayCD()
    {
        yield return new WaitForSecondsRealtime(time);
        this.gameObject.SetActive(false);
    }

    public AnimationStep[] myAnimationSteps()
    {
        List<AnimationStep> asister = new List<AnimationStep>();
        AnimationStep step;

        step.position = beginingPosition.position;
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = 0.01f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.55f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .3f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.50f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .1f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.50f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .5f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.50f);
        step.rotation = transform.rotation;
        step.sound = "SFX_SwapTurn";
        step.soundDelay = 0;
        step.haveSound = true;
        step.duration = .5f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 0.45f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .1f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        step.position = Vector3.Lerp(beginingPosition.position, endPosition.position, 1f);
        step.rotation = transform.rotation;
        step.sound = "";
        step.soundDelay = 0;
        step.haveSound = false;
        step.duration = .3f;
        step.canUseSpecialSound = false;
        step.kind = Soundkind.step;

        asister.Add(step);

        return asister.ToArray();
    }
}
