using UnityEngine;

public class InspectionClick : MonoBehaviour
{
    public InspectionController controller;

    private void OnMouseDown()
    {
        if (controller != null)
        {
            controller.PickUp();
        }
    }
}
