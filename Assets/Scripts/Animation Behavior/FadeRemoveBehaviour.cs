using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class FadeRemoveBehaviour : StateMachineBehaviour
{
    public float removeTimer = 1f;
    private float passedTime;
    SpriteRenderer sr;
    GameObject removeObject;
    Color startColor;
    private float newAlpha;

    public event Action OnFadeFinish;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        passedTime = 0f;
        sr = animator.GetComponent<SpriteRenderer>();
        removeObject = animator.gameObject;
        startColor = sr.color;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        passedTime += Time.deltaTime;

        newAlpha = 1 - passedTime/removeTimer;

        sr.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);

        if(passedTime > removeTimer)
        {
            OnFadeFinish?.Invoke();
            Destroy(removeObject);
        }
    }

    
}
