using System;
using UnityEngine;

public class FadeRemoveBehaviourPlayer : StateMachineBehaviour
{
    public float removeTimer = 1f;
    private float passedTime;
    private bool hasFired = false;

    SpriteRenderer sr;
    Color startColor;

    public event Action OnFadeFinish;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("FadeRemoveBehaviour: State Enter reached!");
        passedTime = 0f;
        hasFired = false;
        sr = animator.GetComponent<SpriteRenderer>();
        startColor = sr.color;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (hasFired) return;

        passedTime += Time.deltaTime;

        float newAlpha = Mathf.Clamp01(1f - (passedTime / removeTimer));

        if (sr != null)
        {
            sr.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
        }

        if (passedTime >= removeTimer)
        {
            Debug.Log("FadeRemoveBehaviour: Timer finished! Invoking OnFadeFinish.");
            hasFired = true;
            OnFadeFinish?.Invoke();
        }
    }
}
