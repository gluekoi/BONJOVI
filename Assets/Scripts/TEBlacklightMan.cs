using UnityEngine;
using System.Collections;

public class TEBlacklightMan : MonoBehaviour
{
    public TEFingerPrint[] fingerprints;

    public float revealDelay = 5f;

    public bool shakingComplete = false;

    private bool blacklightActivated = false;

    public void CompleteShaking()
    {
        shakingComplete = true;

        Debug.Log("Blacklight is now unlocked!");
    }

    public void ActivateBlacklight()
    {
        if (!shakingComplete)
        {
            Debug.Log("You must shake the object first!");
            return;
        }

        if (blacklightActivated)
            return;

        blacklightActivated = true;

        StartCoroutine(RevealFingerprints());
    }

    private IEnumerator RevealFingerprints()
    {
        Debug.Log("Blacklight activated. Waiting 5 seconds...");

        yield return new WaitForSeconds(revealDelay);

        foreach (TEFingerPrint fingerprint in fingerprints)
        {
            if (fingerprint != null)
            {
                fingerprint.ShowFingerprint();
            }
        }

        Debug.Log("Hidden fingerprints revealed!");
    }
}