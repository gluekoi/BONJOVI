using UnityEngine;

public class TEActivateNextObject : MonoBehaviour
{
    public GameObject secondDialogueCanvas;
    public GameObject nextObject;

    public void ContinueToNextObject()
    {
        // Hide the current dialogues
        if (secondDialogueCanvas != null)
        {
            secondDialogueCanvas.SetActive(false);
        }

        // Show the next 
        if (nextObject != null)
        {
            nextObject.SetActive(true);
        }
    }
}
