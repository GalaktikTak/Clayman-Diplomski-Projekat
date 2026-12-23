using System.Collections;
using UnityEngine;
using Cinemachine;
using System;

public class CameraZoom : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CinemachineVirtualCamera focusVirtualCamera;
    [SerializeField] private float focusDuration = 3f;

    private int originalPriority;
    private bool hasTriggered = false;

    private void Awake()
    {
        if (focusVirtualCamera != null)
        {
            originalPriority = focusVirtualCamera.Priority;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!hasTriggered && collision.CompareTag("Player"))
        {
            hasTriggered = true;
            TriggerFocus();
        }
    }

    public void TriggerFocus()
    {
        if (focusVirtualCamera != null)
        {
            StopAllCoroutines();
            StartCoroutine(FocusRoutine());
        }
    }

    private IEnumerator FocusRoutine()
    {
        focusVirtualCamera.Priority = 20;

        yield return new WaitForSeconds(focusDuration);

        focusVirtualCamera.Priority = originalPriority;
    }
}