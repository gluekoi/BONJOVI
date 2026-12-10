using UnityEngine;

public class TEFingerPrint : MonoBehaviour
{
   private Renderer fingerprintRenderer;

  



    private void Awake()
    {
        fingerprintRenderer = GetComponent<Renderer>();
        fingerprintRenderer.enabled = false;
       
    }

    public void ShowFingerprint()
    {
        fingerprintRenderer.enabled = true;
     
    }

    public void HideFingerprint()
    {
        fingerprintRenderer.enabled = false;
      
    }
}
