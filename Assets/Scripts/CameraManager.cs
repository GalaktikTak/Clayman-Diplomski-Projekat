using UnityEngine;
using Cinemachine;
using System.Collections.Generic;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance;

    [Header("All Room Cameras")]
    [SerializeField] private List<CinemachineVirtualCamera> roomCameras = new List<CinemachineVirtualCamera>();

    [Header("Priority Values")]
    [SerializeField] private int activePriority = 15;
    [SerializeField] private int defaultPriority = 10;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SwitchToCamera(CinemachineVirtualCamera targetCamera)
    {
        foreach (var cam in roomCameras)
        {
            if (cam != null)
            {                                           
                cam.Priority = (cam == targetCamera) ? activePriority : defaultPriority;
            }
        }
    }

    public void RespawnCamera()
    {
        for(int i = 0; i < roomCameras.Count; i++)
        {
            roomCameras[i].Priority = (i == 0) ? activePriority : defaultPriority; 
        }
    }
}