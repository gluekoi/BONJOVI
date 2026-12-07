using UnityEngine;

public class TEPrintClick : MonoBehaviour
{
    public GameObject evidencePanel;

    private void OnMouseDown()
    {
        evidencePanel.SetActive(true);
    }
}
