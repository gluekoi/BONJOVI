using UnityEngine;
using TMPro;

public class InspectionController : MonoBehaviour
{
    public GameObject originalGun;
    public GameObject inspectionGun;

    public InspectionRaycast raycastScript;
    public GameObject putDownButton;

    private bool inspecting = false;

    void Start()
    {
        originalGun.SetActive(true);
        inspectionGun.SetActive(false);
        putDownButton.SetActive(false);
    }

    public void PickUp()
    {
        if (inspecting) return;

        inspecting = true;

        originalGun.SetActive(false);
        inspectionGun.SetActive(true);

        putDownButton.SetActive(true);

        raycastScript.enabled = true;
    }

    public void PutDown()
    {
        if (!inspecting) return;

        inspecting = false;

        raycastScript.ResetInspection();
        raycastScript.enabled = false;

        inspectionGun.SetActive(false);
        putDownButton.SetActive(false);

        originalGun.SetActive(true);
    }
}