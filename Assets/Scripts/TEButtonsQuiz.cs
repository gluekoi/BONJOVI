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

    private int selectedButtonIndex = -1;

    public GameObject mapPannel;
    
    public Animator WhereDoor;

    public GameObject syringe;

    
    void Start()
    {
        gameOverPanel.SetActive(false);

        UpdateAttemptsText();

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;

            answerButtons[i].onClick.AddListener(() =>
            {
                selectedButtonIndex = index;
            });
        }
        confirmButton.onClick.AddListener(CheckAnswer);
    }

    // Update is called once per frame
    void CheckAnswer()
    {
        
        
        if (selectedButtonIndex == -1)
        {
            return;
        }
        if (selectedButtonIndex == correctButtonIndex)
        {
            Debug.Log("Correct Answer!");
            WhereDoor.Play("WhereDoor");
            mapPannel.SetActive(false);
            syringe.SetActive(true);
        }
        else 
        {
            attempts--;

            UpdateAttemptsText();

            Debug.Log("Wrong Answer!");
            
            if (attempts <= 0)
            {
                GameOver();
            }
        }
        selectedButtonIndex = -1;
    }

    void UpdateAttemptsText()
    {
        attemptsText.text = "Attempts: " + attempts;
    }
    
    void GameOver()
    {
        gameOverPanel.SetActive(true);
        
        foreach (Button button in answerButtons)
        {
            button.interactable = false;
        }
        confirmButton.interactable = false;
    }
}
