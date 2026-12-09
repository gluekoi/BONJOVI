using UnityEngine;

public class ClickToInspect : MonoBehaviour
{
    public TEInspectionCheck teInspectionCheck;

    private void OnMouseDown()
    {
         Debug.Log("Original object clicked!");

        if (teInspectionCheck!= null)
        {
            teInspectionCheck.EnterInspection();
        }
        else
        {
            Debug.LogError("Inspection switch is missing!");
        }
    }
}
