using DG.Tweening;
using TMPro;
using UnityEngine;
using System.Collections;
using System;

public class DemoDialogAnimation : MonoBehaviour
{
    [SerializeField] TMP_Text textComponent;
    [SerializeField] float timePerChar =0.2f;
    [SerializeField] Ease curve;
    Coroutine animationRoutine = null;
#if ANIMA_DOTWEEN_PRO
    private ITypingAnimaStrategy pendingAnimation;
    private string pendingText;
    private bool hasPending;

    private void OnEnable()
    {
        if (!hasPending)
            return;

        var animacion = pendingAnimation;
        var texto = pendingText;

        hasPending = false;
        pendingAnimation = null;
        pendingText = null;

        AnimateText(animacion, texto);
    }

    public void AnimateText(ITypingAnimaStrategy animation, string textNew) 
    {
        // Si el objeto todavia no esta activo, guardamos la animacion y la
        // disparamos en OnEnable para evitar el error de StartCoroutine.
        if (!isActiveAndEnabled)
        {
            pendingAnimation = animation;
            pendingText = textNew;
            hasPending = true;
            return;
        }

        if (animationRoutine == null)
            animationRoutine = StartCoroutine(DoAnimateText(animation, textNew));
        else
            StopCoroutine(animationRoutine);
    }

    IEnumerator DoAnimateText(ITypingAnimaStrategy animation,string textNew)
    {
        textComponent.text = textNew;
        DOTweenTMPAnimator animator = new DOTweenTMPAnimator(textComponent);
        animation.PreAnimate(animator);
        yield return new WaitForSeconds(0.3f);
        animation.Animate(animator, timePerChar,curve);
    }
#endif
}



