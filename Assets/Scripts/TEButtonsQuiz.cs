using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class TEButtonsQuiz : MonoBehaviour
{
    public Button[] answerButtons;
    public Button confirmButton;

    public int correctButtonIndex = 2;

    public int attempts = 3;
    public TMP_Text attemptsText;

    public GameObject gameOverPanel;
    public GameObject mapPannel;

    public Animator WhereDoor;

    public GameObject syringe;

    private int selectedButtonIndex = -1;

    void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        UpdateAttemptsText();

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int buttonIndex = i;

            if (answerButtons[i] != null)
            {
                answerButtons[i].onClick.AddListener(() =>
                {
                    selectedButtonIndex = buttonIndex;
                });
            }
        }
        if (confirmButton != null)
        {
            confirmButton.onClick.AddListener(CheckAnswer);
        }
    }

    void CheckAnswer()
    {
        if (selectedButtonIndex == -1)
        {
            return;
        }

        // Check if the selected answer is correct
        if (selectedButtonIndex == correctButtonIndex)
        {
            if (WhereDoor != null)
            {
                WhereDoor.Play("WhereDoor");
            }

            if (mapPannel != null)
            {
                mapPannel.SetActive(false);
            }

            if (syringe != null)
            {
                syringe.SetActive(true);
            }
        }
        else
        {
            // Take away one attempt for a wrong answer
            attempts--;

            UpdateAttemptsText();

            // End the quiz if the player runs out of attempts
            if (attempts <= 0)
            {
                GameOver();
            }
        }

        selectedButtonIndex = -1;
    }

    void UpdateAttemptsText()
    {
        if (attemptsText != null)
        {
            attemptsText.text = "Attempts: " + attempts;
        }
    }

    void GameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        foreach (Button button in answerButtons)
        {
            if (button != null)
            {
                button.interactable = false;
            }
        }

        if (confirmButton != null)
        {
            confirmButton.interactable = false;
        }
    }
}