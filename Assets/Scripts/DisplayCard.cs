using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayCard : MonoBehaviour
{
    [SerializeField]
    private GameObject card;

    private void OnEnable()
    {
        CardEvents.OnPickUpEvent += Display;
    }

    private void OnDisable()
    {
        CardEvents.OnPickUpEvent -= Display;
    }

    public void Display() //_ means I take a value, but I don't care for it
    {
        StartCoroutine(DisplayRoutine());
    }

    private IEnumerator DisplayRoutine()
    {
        yield return new WaitForSecondsRealtime(0.25f);
        card.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Hide()
    {
        card.SetActive(false);
        Time.timeScale = 1f;
    }
}
