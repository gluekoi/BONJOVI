using UnityEngine;
using TMPro;

public class InspectionController : MonoBehaviour
{
    public GameObject originalObject;
    public GameObject inspectionCamera;
    public GameObject backButton;

    public InspectionRaycast raycastScript;
    public TMP_Text infoText;

    private bool inspecting = false;

    void Start()
    {
        originalObject.SetActive(true);
        inspectionCamera.SetActive(false);
        backButton.SetActive(false);

        infoText.gameObject.SetActive(false);

        raycastScript.enabled = false;
    }

    public void EnterInspection()
    {
        if (inspecting) return;

        inspecting = true;

        originalObject.SetActive(false);
        inspectionCamera.SetActive(true);
        backButton.SetActive(true);

        infoText.gameObject.SetActive(false);

        raycastScript.enabled = true;

        Debug.Log("Inspection started");
    }

    public void ExitInspection()
    {
        if (!inspecting) return;

        inspecting = false;

        raycastScript.enabled = false;

        infoText.gameObject.SetActive(false);

        inspectionCamera.SetActive(false);
        backButton.SetActive(false);
        originalObject.SetActive(true);

        Debug.Log("Inspection ended");
    }
}