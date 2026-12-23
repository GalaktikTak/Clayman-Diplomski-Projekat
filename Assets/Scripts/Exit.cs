using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
    [SerializeField]
    private int sceneToLoad;
    [SerializeField] private Animator fadeAnim;
    [SerializeField] private float delay = .5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        fadeAnim.Play("fade-to-black");
        StartCoroutine(DelayFade());
    }

    IEnumerator DelayFade()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneToLoad);
    }
}
