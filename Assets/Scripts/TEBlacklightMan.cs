using UnityEngine;
using System.Collections;

public class TEBlacklightMan : MonoBehaviour
{
    public TEFingerPrint[] fingerprints;

    public float revealDelay = 5f;

    public bool shakingComplete = false;

    private bool blacklightActivated = false;

    // when finished shaking
    public void CompleteShaking()
    {
        shakingComplete = true;

        Debug.Log("The blacklight can now be used.");
    }

    // when activates the blacklight
    public void ActivateBlacklight()
    {
    
        if (shakingComplete == false)
        {
            Debug.Log("The object needs to be shaken first.");
            return;
        }

        if (blacklightActivated == true)
        {
            return;
        }

        blacklightActivated = true;

        // start fingers
        StartCoroutine(RevealFingerprints());
    }

    // Wait before showing the hidden fingers
    private IEnumerator RevealFingerprints()
    {
        Debug.Log("Waiting for the fingerprints to appear...");

        yield return new WaitForSeconds(revealDelay);

        // Go through each finger see if vis
        foreach (TEFingerPrint fingerprint in fingerprints)
        {
            if (fingerprint != null)
            {
                fingerprint.ShowFingerprint();
            }
        }

        Debug.Log("All hidden fingerprints have been revealed.");
    }
}