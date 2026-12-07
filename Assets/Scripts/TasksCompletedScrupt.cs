using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TasksCompletedScrupt : MonoBehaviour
{

    public GameObject histoIndicator;
    public GameObject BACResults;

    public GameObject doorPuzzle;

    public GameObject textPanel;
    public GameObject completeText;
 

  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (histoIndicator.activeInHierarchy && BACResults.activeInHierarchy)
        {
            UnlockDoor();
            
        }

    }

    private void UnlockDoor()
    {
        doorPuzzle.SetActive(true);
        StartCoroutine(CompleteTasksText());
        
    }

    private IEnumerator CompleteTasksText()
    {
        
        yield return new WaitForSeconds(4);

        textPanel.SetActive(true);
        completeText.SetActive(true);
        
        histoIndicator.SetActive(false);
        BACResults.SetActive(false);
        yield return new WaitForSeconds(4);

        completeText.SetActive(false);
        textPanel.SetActive(false);

       
    } 
}
