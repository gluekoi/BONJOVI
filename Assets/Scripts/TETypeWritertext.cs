using UnityEngine;
using TMPro;
using System.Collections;

public class TETypeWritertext : MonoBehaviour
{
    public TMP_Text dialogueText;
    public string message;
    public float typingSpeed = 0.05f;

    private Coroutine typingCoroutine;

    void OnEnable()
    {
        if (dialogueText == null)
        {
            return;
        }

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        dialogueText.text = "";

        
        foreach (char letter in message)
        {
            dialogueText.text += letter;

            yield return new WaitForSeconds(typingSpeed);
        }

        typingCoroutine = null;
    }
}


