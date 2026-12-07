using UnityEngine;

public class TEclicktostart : MonoBehaviour
{
    public GameObject dialoguePanel;

    private bool hasBeenClicked = false;

    private void OnMouseDown()
    {
        if (hasBeenClicked) return;

        dialoguePanel.SetActive(true);
        hasBeenClicked = true;
    }

    public void OnContinueClicked()
    {
        dialoguePanel.SetActive(false);
    }
}
