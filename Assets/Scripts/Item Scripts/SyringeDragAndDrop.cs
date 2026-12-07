using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class SyringeDragAndDrop : MonoBehaviour
{
    RectTransform rectTransform;
    private Vector3 deltaPos;
    LayerMask layerMask;

    [SerializeField]
    private string nameOfLayer;

    private Vector3 initialPos;

    [SerializeField]
    private Object prefab;

    private GameObject indicatorObj;
    public GameObject thisObj;

    // References passed in by AddObjectToInventory
    private AddItemTest invtScript;
    private GameObject linkedWorldItem;

    public GameObject SyringeAnimation;
    public GameObject SyringeWithBlood;

   
  

    //public Animation SyringAnim;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        layerMask = LayerMask.GetMask(nameOfLayer);
    }

    // Call this right after instantiating the UI icon
    public void Setup(AddItemTest inventory, GameObject worldItem)
    {
        invtScript = inventory;
        linkedWorldItem = worldItem;
    }

    public void OnMouseDownOnImage()
    {
        initialPos = transform.position;
        deltaPos = Input.mousePosition - transform.position;
    }

    public void OnMouseUpOnImage()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
        {
            indicatorObj = Instantiate((GameObject)prefab);
            indicatorObj.transform.position = hit.point + hit.normal / 100.0f;
            Vector3 targetPt = hit.point + hit.normal;
            indicatorObj.transform.LookAt(targetPt);

            // Remove the item from the inventory list before destroying this UI object
            if (invtScript != null && linkedWorldItem != null)
            {
               
                invtScript.RemoveItem(linkedWorldItem);
                invtScript.PlaySyringeSequence();
                }

            Destroy(thisObj);

           
            
        }
        else
        {
            transform.position = initialPos;
        }
    }

    public void OnMouseDragImage()
    {
        transform.position = Input.mousePosition - deltaPos;
    }

   
}