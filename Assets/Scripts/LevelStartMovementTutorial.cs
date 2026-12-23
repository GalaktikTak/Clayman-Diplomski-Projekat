using UnityEngine;

public class LevelStartMovementTutorial : MonoBehaviour
{
    [Header("Configuration")]
    [TextArea(2, 4)]
    [SerializeField] private string promptMessage = "Use A / D or Left / Right arrows to move.";

    [Header("References")]
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private PlayerController playerController;

    private bool isActive = false;
    private bool movedLeft = false;
    private bool movedRight = false;

    private void Start()
    {
        // Automatically trigger the movement tutorial when the scene loads
        BeginTutorial();
    }

    private void BeginTutorial()
    {
        isActive = true;

        if (tutorialUI != null)
        {
            tutorialUI.Show(promptMessage);
        }
    }

    private void Update()
    {
        if (!isActive) return;

        if (playerController != null)
        {
            // Check the public getter on PlayerController
            if (playerController.PlayerInput < 0) movedLeft = true;
            if (playerController.PlayerInput > 0) movedRight = true;

            if (movedLeft || movedRight)
            {
                CompleteTutorial();
            }
        }
    }

    private void CompleteTutorial()
    {
        isActive = false;

        if (tutorialUI != null)
        {
            tutorialUI.Hide();
        }

        // Disable this component so it stops running once finished
        enabled = false;
    }
}