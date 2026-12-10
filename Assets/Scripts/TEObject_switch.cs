using UnityEngine;

public class TEObject_switch : MonoBehaviour
{
    public GameObject objectToShow;
    public GameObject objectToHide;
    public GameObject backButton;

    public TEBlacklightMan blacklightMan;

    void OnMouseDown()
    {
        if (blacklightMan != null)
        {
            if (blacklightMan.shakingComplete == false)
            {
                return;
            }
        }

        if (objectToHide != null)
        {
            objectToHide.SetActive(false);
        }

        if (objectToShow != null)
        {
            objectToShow.SetActive(true);
        }

        if (backButton != null)
        {
            backButton.SetActive(true);
        }

        if (blacklightMan != null)
        {
            blacklightMan.ActivateBlacklight();
        }
    }

    public void GoBack()
    {
        if (objectToHide != null)
        {
            objectToHide.SetActive(true);
        }

        if (objectToShow != null)
        {
            objectToShow.SetActive(false);
        }

        if (backButton != null)
        {
            backButton.SetActive(false);
        }
    }
}