using UnityEngine;
using TMPro;

public class InteractionManager : MonoBehaviour
{
   public GameObject originalObject;
   public GameObject cameraObject;
   public GameObject backButton;
   public TMP_Text infoText;
   public bool canShowInformation = false;

   public OBJHighlight objHighlight;

   public void EnterInspection()
   {
    originalObject.SetActive(false);
    cameraObject.SetActive(true);
    backButton.SetActive(true);
    infoText.gameObject.SetActive(false);

    canShowInformation = true;

    if(objHighlight != null)
    {
      objHighlight.enabled = true;
      objHighlight.gunIsActive = true;
    }
   }

    
   public void ShowInformation(string message)
   {
    if(!canShowInformation) return;
    
    infoText.text = message;
    infoText.gameObject.SetActive(true);
   }

   public void GoBack()
   {
      canShowInformation = false;
      if(objHighlight != null)
      {
         objHighlight.gunIsActive = false;
         objHighlight.enabled = false;
      }

    infoText.gameObject.SetActive(false);
    cameraObject.SetActive(false);
    backButton.SetActive(false);
    originalObject.SetActive(true);
   }
}
