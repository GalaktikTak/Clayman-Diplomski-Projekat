using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public enum TutorialType { Jump, LongJump, PickUp, Punch, Shoot, Duck }

    [Header("Configuration")]
    [SerializeField] private TutorialType tutorialType;
    [TextArea(2, 4)]
    [SerializeField] private string promptMessage = "Press Space to Jump";

    [Header("References")]
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private PlayerController playerController;

    private bool isActive = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isActive)
        {
            StartTutorial();
        }
    }

    private void StartTutorial()
    {
        isActive = true;

        if (tutorialUI != null)
        {
            tutorialUI.Show(promptMessage);
        }

        RegisterEvents(true);
    }

    private void Update()
    {
        if (!isActive) return;

        // Clean per-frame polling for actions that check continuous button states
        switch (tutorialType)
        {
            case TutorialType.Duck:
                if(playerController.IsCrouching) { CompleteTutorial(); }
                break;
        }
    }

    private void RegisterEvents(bool register)
    {
        if (playerController == null) return;

        // ONLY handle event subscriptions and unsubscriptions here!
        switch (tutorialType)
        {
            case TutorialType.Jump:
            case TutorialType.LongJump:
                if (register) playerController.OnJumped += HandleJump;
                else playerController.OnJumped -= HandleJump;
                break;

            case TutorialType.PickUp:
                if (register) CardEvents.OnPickUpEvent += CompleteTutorial;
                else CardEvents.OnPickUpEvent -= CompleteTutorial;
                break;

            case TutorialType.Punch:
                if (register) playerController.OnPunch += CompleteTutorial;
                else playerController.OnPunch -= CompleteTutorial;
                break;
            case TutorialType.Shoot:
                if (register) playerController.OnShoot += CompleteTutorial;
                else playerController.OnShoot -= CompleteTutorial;
                break;
        }
    }

    private void HandleJump()
    {
        if (!isActive) return;

        switch (tutorialType)
        {
            case TutorialType.Jump:
                CompleteTutorial();
                break;

            case TutorialType.LongJump:
                if (playerController != null && playerController.IsJumpPressed && playerController.rb.velocity.y > 0)
                {
                    CompleteTutorial();
                }
                break;
        }
    }

    public void CompleteTutorial()
    {
        isActive = false;
        RegisterEvents(false);

        if (tutorialUI != null)
        {
            tutorialUI.Hide();
        }

        gameObject.SetActive(false); // Disables this trigger permanently after completion
    }

    private void OnDisable()
    {
        RegisterEvents(false);
    }
}