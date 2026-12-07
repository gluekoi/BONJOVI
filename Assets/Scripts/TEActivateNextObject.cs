using UnityEngine;

public class TEActivateNextObject : MonoBehaviour
{
    public GameObject secondDialogueCanvas;
    public GameObject nextObject;

    public void ContinueToNextObject()
    {
        secondDialogueCanvas.SetActive(false);
        nextObject.SetActive(true);
    }
}
