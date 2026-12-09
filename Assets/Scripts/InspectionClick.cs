using UnityEngine;

public class InspectionClick : MonoBehaviour
{
    public InspectionController controller;

    private void OnMouseDown()
    {
        Debug.Log("Original object clicked!");

        if (controller != null)
        {
            controller.EnterInspection();
        }
        else
        {
            Debug.LogError("InspectionController is missing!");
        }
    }
}
