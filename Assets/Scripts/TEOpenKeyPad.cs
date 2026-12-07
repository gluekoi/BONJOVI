using UnityEngine;

public class TEOpenKeyPad : MonoBehaviour

{
    public GameObject targetPanel;
    public GameObject currentPanel;

    private void OnMouseDown()
    {
        if (currentPanel != null)
            currentPanel.SetActive(false);

        if (targetPanel != null)
            targetPanel.SetActive(true);
    }
}