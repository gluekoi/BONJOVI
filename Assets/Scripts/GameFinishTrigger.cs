using UnityEngine;
using System.Collections;
using System.Collections.Generic; 

public class GameFinishTrigger : MonoBehaviour
{

    public GameObject gameEndPanel;
     public GameObject inventory;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    private void OnTriggerEnter(Collider other)
    {
        gameEndPanel.SetActive(true);
        inventory.SetActive(false);
    }
}
