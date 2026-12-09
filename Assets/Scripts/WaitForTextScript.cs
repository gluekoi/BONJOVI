using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WaitForTextScript : MonoBehaviour
{

    public float seconds;

    public GameObject nextButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaitForText());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator WaitForText()
    {
        yield return new WaitForSeconds(seconds);
        nextButton.SetActive(true);
    }
}
