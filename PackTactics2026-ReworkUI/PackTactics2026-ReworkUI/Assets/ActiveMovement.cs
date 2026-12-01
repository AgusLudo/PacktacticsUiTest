using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveMovement : StateMachineBehaviour
{
    AnimationManageSistem myManager;
    FichaEnMapa character;
    public int choseAimation;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!myManager)
        {
            myManager = animator.GetComponentInParent<AnimationManageSistem>();
            if (!myManager) return;
        }
        if (!character)
        {
            character = animator.GetComponentInParent<FichaEnMapa>();
            if (!character) return;
        }
        myManager.PlayAnimation(choseAimation, character, stateInfo.length);
    }
}
