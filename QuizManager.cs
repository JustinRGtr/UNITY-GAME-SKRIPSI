using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;  

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class QuizQuestion
    {
        public string questionText;
        public List<string> answerChoices = new List<string>();
        public string correctAnswerText;
        public int fontSize = 36; 
        public Vector2 questionPosition; // Default position
    }

    public GameObject quizPanel; // UI panel for quiz
    public GameObject quizEndPopup;
    public TMP_Text questionText;
    public Button[] answerButtons; // Array for answer buttons
    public List<QuizQuestion> chapterQuestions; // List of 4 fixed questions per chapter
    public DefenderInventoryUI defenderInventory; // Reference to defender limit
    private int currentQuestionIndex = 0;

    void Start()
    {
        quizPanel.SetActive(false); // Hide quiz at start
        quizEndPopup.SetActive(false);
    }

    public void StartQuiz()
    {
        if (quizPanel == null)
    {
        Debug.LogError("QuizPanel is not assigned in QuizManager!");
        return;
    }

    quizPanel.SetActive(true); // Ensure quiz panel is shown
    currentQuestionIndex = 0;
    ShowQuestion();
    }

    void ShowQuestion()
{
    if (currentQuestionIndex >= chapterQuestions.Count)
    {
        quizPanel.SetActive(false);
        return; // All quizzes done, exit
    }

    QuizQuestion currentQuestion = chapterQuestions[currentQuestionIndex];
    
    // Set the question text
    questionText.text = currentQuestion.questionText;

    // Apply Font Size
    questionText.fontSize = currentQuestion.fontSize;

    // Update Position (Set anchoredPosition)
    RectTransform questionTextRect = questionText.GetComponent<RectTransform>();
    if (questionTextRect != null)
    {
        questionTextRect.anchoredPosition = currentQuestion.questionPosition;
    }

    // Randomize answer positions
    List<string> shuffledAnswers = new List<string>(currentQuestion.answerChoices);
    shuffledAnswers.Shuffle();

    for (int i = 0; i < answerButtons.Length; i++)
    {
        answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = shuffledAnswers[i];

        // Assign event listener for checking answers
        answerButtons[i].onClick.RemoveAllListeners();
        string selectedAnswer = shuffledAnswers[i];
        answerButtons[i].onClick.AddListener(() => CheckAnswer(selectedAnswer));
    }
}


    public void CheckAnswer(string selectedAnswer)
{
    QuizQuestion currentQuestion = chapterQuestions[currentQuestionIndex];

    // Find the button that was clicked
    Button selectedButton = null;
    foreach (Button button in answerButtons)
    {
        if (button.GetComponentInChildren<TextMeshProUGUI>().text == selectedAnswer)
        {
            selectedButton = button;
            break;
        }
    }

    if (selectedButton == null) return; // Safety check

    if (selectedAnswer == currentQuestion.correctAnswerText)
    {
        selectedButton.image.color = Color.green; // Highlight correct answer
        StartCoroutine(WaitAndProceed(true, selectedButton));
    }
    else
    {
        selectedButton.image.color = Color.red; // Highlight wrong answer
        defenderInventory.ReduceDefenderLimit(); // Reduce available defenders
        StartCoroutine(WaitAndProceed(false, selectedButton));
    }
}

private System.Collections.IEnumerator WaitAndProceed(bool isCorrect, Button selectedButton)

{
    // Disable all buttons while waiting
    foreach (Button btn in answerButtons)
    {
        btn.interactable = false;
    }

    yield return new WaitForSeconds(1f); // Pause for 1 second

    // Reset button color
    selectedButton.image.color = Color.white;

    // Enable all buttons again
    foreach (Button btn in answerButtons)
    {
        btn.interactable = true;
    }

    // Move to the next question
    NextQuestion();
}
    void AnswerCorrect()
    {
        Debug.Log("Correct Answer!");
        NextQuestion();
    }

    void AnswerWrong()
    {
        Debug.Log("Wrong Answer! Defender count -1.");
        defenderInventory.ReduceDefenderLimit(); // Reduce available defenders
        NextQuestion();
    }
    public void CloseQuizEndPopup()
{
    quizEndPopup.SetActive(false);
}
    void NextQuestion()
    {
        currentQuestionIndex++;
        if (currentQuestionIndex < chapterQuestions.Count)
        {
            ShowQuestion();
        }
        else
        {
            quizPanel.SetActive(false);
            quizEndPopup.SetActive(true);
            Debug.Log("All quizzes complete! You can now place defenders.");
        }
    }
}



// Helper Extension for List Shuffle
public static class ListExtensions
{
    private static System.Random rng = new System.Random();
    public static void Shuffle<T>(this List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}