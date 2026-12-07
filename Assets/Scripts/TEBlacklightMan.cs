using UnityEngine;
using System.Collections;

public class TEBlacklightMan : MonoBehaviour
{
    public GameObject[] fingerprints;
    public float revealDelay = 5f;

    private bool hasRevealed = false;

    public void ActivateBlacklight()
    {
        if(!hasRevealed)
        {
            StartCoroutine(RevealFingerprints());
        }
    }

    private IEnumerator RevealFingerprints()
    {
        hasRevealed = true;
        yield return new WaitForSeconds(revealDelay);
        foreach(GameObject fingerprint in fingerprints)
        {
            fingerprint.GetComponent<Renderer>().enabled = true;
        }
    }
}