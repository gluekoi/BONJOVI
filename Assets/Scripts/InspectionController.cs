using UnityEngine;


public class InspectionController : MonoBehaviour
{
    public GameObject originalGun;
    public GameObject inspectionGun;

    public InspectionRaycast raycastScript;
    public GameObject putDownButton;

    private bool isInspecting = false;

    void Start()
    {
        
        if (originalGun != null)
        {
            originalGun.SetActive(true);
        }

        if (inspectionGun != null)
        {
            inspectionGun.SetActive(false);
        }

        if (putDownButton != null)
        {
            putDownButton.SetActive(false);
        }
    }

    public void PickUp()
    {
        if (isInspecting == true)
        {
            return;
        }

        isInspecting = true;

        if (originalGun != null)
        {
            originalGun.SetActive(false);
        }

        if (inspectionGun != null)
        {
            inspectionGun.SetActive(true);
        }

        if (putDownButton != null)
        {
            putDownButton.SetActive(true);
        }

        if (raycastScript != null)
        {
            raycastScript.enabled = true;
        }
    }

    public void PutDown()
    {
        if (isInspecting == false)
        {
            return;
        }

        isInspecting = false;

        if (raycastScript != null)
        {
            raycastScript.ResetInspection();
            raycastScript.enabled = false;
        }

        if (inspectionGun != null)
        {
            inspectionGun.SetActive(false);
        }

        if (putDownButton != null)
        {
            putDownButton.SetActive(false);
        }

        if (originalGun != null)
        {
            originalGun.SetActive(true);
        }
    }
}