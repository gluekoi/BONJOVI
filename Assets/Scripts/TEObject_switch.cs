using UnityEngine;

public class TEObject_switch : MonoBehaviour
{
    public GameObject objectToShow;
    public GameObject objectToHide;
    public GameObject backButton;
    
    public TEBlacklightMan blacklightMan;

    public OBJHighlight objHighlight;
    public InteractionManager manager;
    
    private void OnMouseDown()
    {
        objectToHide.SetActive(false);
        objectToShow.SetActive(true);
        backButton.SetActive(true);

        if(manager != null)
        {
            manager.canShowInformation = true;
        }
        
        if(objHighlight != null)
        {
            objHighlight.enabled = true;
            objHighlight.gunIsActive = true;
        }

        if(blacklightMan != null)
        {
            blacklightMan.ActivateBlacklight();
        }
    }

    public void GoBack()
    {

        if(objHighlight != null)
        {
            objHighlight.gunIsActive = false;
            objHighlight.enabled = false;
        }

        if(manager != null)
        {
            manager.canShowInformation = false;

            if(manager.infoText != null)
            {
                manager.infoText.gameObject.SetActive(false);
            }
        }
        objectToHide.SetActive(true);
        objectToShow.SetActive(false);
        backButton.SetActive(false);
    }  
}
