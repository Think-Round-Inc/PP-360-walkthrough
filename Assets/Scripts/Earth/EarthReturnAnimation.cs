
using System.Collections;
using UnityEngine;

public class EarthReturnAnimation : MonoBehaviour
{
    public Animator animator;
    public AnimationClip animationClip;
    public GameObject currentPanel;
    public GameObject mainPanel;

    private bool returning;

    public void ReturnHome()
    {
        if (!returning)
            StartCoroutine(PlayReverse());
    }

    IEnumerator PlayReverse()
    {
        returning = true;

        float time = animationClip.length *
            Mathf.Clamp01(animator.GetCurrentAnimatorStateInfo(0).normalizedTime);

        animator.enabled = false;

        while (time > 0)
        {
            animationClip.SampleAnimation(gameObject, time);
            time -= Time.unscaledDeltaTime;
            yield return null;
        }

        animationClip.SampleAnimation(gameObject, 0);

        mainPanel.SetActive(true);
        currentPanel.SetActive(false);
    }

    void OnDisable()
    {
        if (returning)
        {
            animator.enabled = true;
            returning = false;
        }
    }
}
