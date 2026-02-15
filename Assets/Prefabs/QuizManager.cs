using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public string correctAnswer = "A";
    public TextMeshProUGUI feedbackText;

    public void CheckAnswer(string selectedOption)
    {
        feedbackText.gameObject.SetActive(true);

        if (selectedOption == correctAnswer)
        {
            feedbackText.text = "Correct!";
            Invoke("LoadCongratsScene", 1.5f);
        }
        else
        {
            feedbackText.text = "Wrong! Try again.";
        }
    }

    void LoadCongratsScene()
    {
        SceneManager.LoadScene("Congratulations");
    }
}
