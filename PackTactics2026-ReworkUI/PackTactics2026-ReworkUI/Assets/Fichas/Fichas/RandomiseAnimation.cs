using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class RandomiseAnimation : StateMachineBehaviour
{
    public AnimationClip[] SIdelsAnimations;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        /*
        // Cambia el clip de animación en el estado actual del Animator

        AnimationClip[] anim = SIdelsAnimations.Where(x => x).ToArray();
        if (anim.Length > 0) {
            AnimationClip clipAleatorio = anim[Random.Range(0, anim.Length)];
            stateInfo.mo
            //animator.CrossFade(clipAleatorio.name, 1);
        }*/
    }
}
