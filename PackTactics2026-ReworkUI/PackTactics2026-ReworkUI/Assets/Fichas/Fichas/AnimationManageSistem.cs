using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class AnimationManageSistem : MonoBehaviour
{
    public Animator myAnimator;
    public float maxCD;
    public float minCD;
    public float currentCD;

    public string[] SIdelsAnimations;

    public ModelSlot[] myEvolvingModels;

    public Vector3 AnimationTargetPosition;

    public Transform myFather;

    public float hitDelay = 0.5f;

    private void Start()
    {
        currentCD = Random.Range(minCD, maxCD);
    }

    public bool ReturnAnimationName(string searched)
    {
        if (!myAnimator) return true;
        return myAnimator.GetCurrentAnimatorStateInfo(0).IsName(searched);
        
    }

    void Update()
    {
        if (myAnimator)
        {
            if (currentCD > 0)
            {
                if (ReturnAnimationName("Idel")) currentCD -= Time.deltaTime;
            }
            else
            {
                myAnimator.SetBool(SelectAnimation(), true);
                currentCD = Random.Range(minCD, maxCD);
            }
        }
    }

    public string SelectAnimation()
    {
        string[] s = SIdelsAnimations.Where(x => x != "").ToArray();
        if (s.Any())
        {
            return s[Random.Range(0, s.Length)];
        }return "";
    }

    public bool IsStatic()
    {
        if (ReturnAnimationName("Idel")) return true;
        foreach (string s in SIdelsAnimations)
        {
            if (ReturnAnimationName(s))
            {
                return true;
            }
        }
        return false;
    }

    public void RandomiseAnimation()
    {

    }

    public float PlayDamageAnimation()
    {
        if (myAnimator)
        {
            myAnimator.SetBool("TakingDamage", true);
            return ObtenerDuracionDeAnimacion("TakeDamage");
        }
        return -1;
    }

    public float PlayAtacAnimation()
    {
        if (myAnimator)
        {
            myAnimator.SetBool("Atacking", true);
            return ObtenerDuracionDeAnimacion("Atack");

        }
        return -1;
    }

    public float PlayAoEAnimation()
    {
        if (myAnimator)
        {
            myAnimator.SetBool("AoE", true);
            return ObtenerDuracionDeAnimacion("AoE");
        }
        return -1;
    }

    public float PlayHelpAnimation()
    {
        if (myAnimator)
        {
            myAnimator.SetBool("Helping", true);
            return ObtenerDuracionDeAnimacion("Suport");
        }
        return -1;
    }

    float ObtenerDuracionDeAnimacion(string nombreDeAnimacion)
    {
        AnimatorStateInfo stateInfo = myAnimator.GetCurrentAnimatorStateInfo(0);
        if (myAnimator.HasState(0, Animator.StringToHash(nombreDeAnimacion)))
        {
            // Obtener el clip asociado al estado
            AnimationClip clip = null;
            foreach (AnimationClip animClip in myAnimator.runtimeAnimatorController.animationClips)
            {
                if (animClip.name == nombreDeAnimacion)
                {
                    clip = animClip;
                    break;
                }
            }

            // Devolver la duración del clip
            if (clip != null)
            {
                return clip.length;
            }
            else
            {
                Debug.LogWarning("El clip asociado al estado '" + nombreDeAnimacion + "' no fue encontrado.");
                return -1f;
            }
        }
        else
        {
            Debug.LogWarning("El estado '" + nombreDeAnimacion + "' no fue encontrado en el AnimatorController.");
            return -1f;
        }
    }

    public AnimationManageSistem ReturnDestinedModels()
    {
        bool falseTrue = false;

        int randomPull = 0;

        foreach (ModelSlot current in myEvolvingModels)
        {
            if (current.model)
            {
                falseTrue = true;
                randomPull += current.rate;
            }
        }

        if (falseTrue)
        {
            randomPull = Random.Range(0, randomPull);
            foreach (ModelSlot current in myEvolvingModels)
            {
                if (current.model)
                {
                    randomPull -= current.rate;

                    if (randomPull <= 0) return current.model;
                }
            }
        }
        return null;
    }
    public void Jumper(Vector3 target)
    {
        AnimationTargetPosition = target;
    }

    public void PlayAnimation(int i, FichaEnMapa character, float duration)
    {
        if (!character) return;
        if (character.ReturnPosition(character) == new Vector3(-500, -500, -500)) return;
        StopAllCoroutines();
        if (i <= 0)
        {
            if (!myFather)
            {
                FichaEnMapa asist = GetComponentInParent<FichaEnMapa>();
                if (!asist) return;
                if (!asist.baseFicha) return;
                if (!asist.baseFicha.targetPositionForUnit) return;
                myFather = asist.baseFicha.targetPositionForUnit.transform;
            }

            this.transform.position = AnimationTargetPosition;
            StartCoroutine(ReturnAnimation(duration));
        }
        else
        {
            this.transform.position = character.ReturnPosition(character);
            StartCoroutine(JumpAnimation(duration));
        }
    }

    public IEnumerator JumpAnimation(float duration)
    {
        float elapsedTime = 0f;
        Vector3 startingPosition = transform.position;
        while(elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startingPosition, AnimationTargetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = AnimationTargetPosition;
    }

    public IEnumerator ReturnAnimation(float duration)
    {
        float elapsedTime = 0f;
        Vector3 startingPosition = AnimationTargetPosition;
        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startingPosition, myFather.position, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = myFather.position;
    }
}
