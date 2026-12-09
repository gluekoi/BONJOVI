using UnityEngine;

public class TEInspectionCheck : MonoBehaviour
{
    public GameObject originalObject;
    public GameObject cameraObject;
    public GameObject backButton;

    public OBJHighlight objHighlight;
    public InteractionManager manager;

    public void EnterInspection()
    {
        Debug.Log("Entering inspection");

        originalObject.SetActive(false);
        cameraObject.SetActive(true);
        backButton.SetActive(true);

        manager.HideInformation();

        if (objHighlight != null)
        {
            objHighlight.gunIsActive = true;
            objHighlight.enabled = true;
        }
    }

    public void GoBack()
    {
        Debug.Log("Returning to original object");

        if (objHighlight != null)
        {
            objHighlight.gunIsActive = false;
            objHighlight.enabled = false;
        }

        manager.HideInformation();

        cameraObject.SetActive(false);
        backButton.SetActive(false);

        originalObject.SetActive(true);
    }
}