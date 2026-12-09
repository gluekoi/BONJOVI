using UnityEngine;

public class TEObject_switch : MonoBehaviour
{
    public GameObject objectToShow;
    public GameObject objectToHide;
    public GameObject backButton;
    
    public TEBlacklightMan blacklightMan;

    
    private void OnMouseDown()
    {
    
        if (blacklightMan != null && !blacklightMan.shakingComplete)
        {
            Debug.Log("Shake the object before picking up the blacklight!");
            return;
        }

        objectToHide.SetActive(false);
        objectToShow.SetActive(true);
        backButton.SetActive(true);

        if(blacklightMan != null)
        {
            blacklightMan.ActivateBlacklight();
        }  
    } 
    public void GoBack()
    {
        objectToHide.SetActive(true);
        objectToShow.SetActive(false);
        backButton.SetActive(false);
    }
}