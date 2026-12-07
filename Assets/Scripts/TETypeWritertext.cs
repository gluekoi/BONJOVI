using UnityEngine;
using TMPro;
using System.Collections;

public class TETypeWritertext : MonoBehaviour

{
   public TMP_Text dialogueText;
   public string message;
   public float typingSpeed = 0.05f; // maybe make faster later?
   private Coroutine m_routine;

    private IEnumerator TypeText()
    {
        dialogueText.text = "";
        foreach (char c in message)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }
        m_routine = null;
    }

  private void OnEnable()
    {
        if (dialogueText == null) return; 

        if (m_routine != null) StopCoroutine(m_routine);
        
        m_routine = StartCoroutine(TypeText());
    }
}


