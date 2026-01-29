using UnityEngine;
using UnityEngine.UI;
using TMPro; // For TextMeshPro
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI dialogueText; // Reference to dialogue text
    public Button nextButton; // Reference to Next Button
    public Button skipButton; // Reference to Skip Button

    [TextArea(3, 10)]
    public string[] dialogues; // Holds all the dialogues for the chapter
    private int currentIndex = 0; // Tracks the current dialogue index

    void Start()
    {
        nextButton.onClick.AddListener(DisplayNextDialogue);
        skipButton.onClick.AddListener(SkipDialogue);

        ShowDialogue(); // Start with the first dialogue
    }

    void ShowDialogue()
    {
        if (currentIndex < dialogues.Length)
        {
            dialogueText.text = dialogues[currentIndex]; // Show current dialogue
        }
        else
        {
            EndDialogue(); // If no more dialogues, go to quiz
        }
    }

    public void DisplayNextDialogue()
    {
        currentIndex++; // Move to next dialogue
        ShowDialogue();
    }

    public void SkipDialogue()
    {
        EndDialogue(); // Skip entire dialogue and go to quiz
    }

    void EndDialogue()
    {
        gameObject.SetActive(false); // Hide dialogue UI
        QuizManager quizManager = FindObjectOfType<QuizManager>(); // Find QuizManager
    if (quizManager != null)
    {
        quizManager.StartQuiz(); // Start the quiz if found
    }
    else
    {
        Debug.LogError("QuizManager not found in the scene!");
    }
    }
}
