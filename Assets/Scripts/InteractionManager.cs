using UnityEngine;
using TMPro;

public class InteractionManager : MonoBehaviour
{
    public TMP_Text infoText;

    public void ShowInformation(string message)
    {
        infoText.text = message;
        infoText.gameObject.SetActive(true);
    }

    public void HideInformation()
    {
        infoText.gameObject.SetActive(false);
    }
}