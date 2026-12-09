using UnityEngine;

public class TEMap_Open : MonoBehaviour
{ 
    public GameObject targetPanel;
    public GameObject currentPanel;

    private void OnMouseDown()
    {
        if (currentPanel != null)
        {
            currentPanel.SetActive(false);
        }
        
        if (targetPanel != null)
        {
            targetPanel.SetActive(true);
        }
    } 
    public void ClosePanel()
    {
        if(targetPanel != null)
        {
            targetPanel.SetActive(false);
        }
        if(currentPanel != null)
        {
            currentPanel.SetActive(true);
        }
    } 
}
