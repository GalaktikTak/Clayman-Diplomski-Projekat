using UnityEngine;
using Cinemachine;

public class RoomTransitionTrigger : MonoBehaviour
{
    [Header("Cameras for This Threshold")]
    [SerializeField] private CinemachineVirtualCamera leftRoomCam;
    [SerializeField] private CinemachineVirtualCamera rightRoomCam;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                if (rb.velocity.x > 0.1f)
                {
                    CameraManager.Instance.SwitchToCamera(rightRoomCam);
                }
                else if (rb.velocity.x < -0.1f)
                {
                    CameraManager.Instance.SwitchToCamera(leftRoomCam);
                }
            }
        }
    }
}