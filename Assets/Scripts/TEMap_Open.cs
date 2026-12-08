using UnityEngine;

public class TEMap_Open : MonoBehaviour
{ 
    public GameObject targetPanel;
    public GameObject currentPanel;
  

    private bool objPickedUp = false;

    private void OnMouseDown()
    {
        if (currentPanel != null)
            currentPanel.SetActive(false);

        if (targetPanel != null)
            targetPanel.SetActive(true);
            objPickedUp = true;
    }

   
}
