using UnityEngine;
using System.Collections;
using System.Collections.Generic; 
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ObjectPickUpPoster : MonoBehaviour


{
    
    public GameObject prefab;
    //public GameObject backBttn;
    //public UnityEvent OnClick = new UnityEvent();
    public GameObject placeholderChild;
    public GameObject Parent;

    private bool objPickedUp = false;
    private GameObject child;

    public Vector3 prefabRotation;
    public Vector3 prefabPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (objPickedUp == true)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    GameObject hitObject = hit.collider.gameObject;

                    if (child != null && (hit.collider.gameObject == child))
                    {
                        return;
                    }

                    BackBttn();
                }
            }
            else
            {
                Debug.Log("pick cookie up");
                PickupItems();
            }
            
        }
   
    }

    // Update is called once per frame
    void PickupItems()
    {
       
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Debug.DrawRay(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector3.down * 10, Color.red, 10);


            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject hitObject = hit.collider.gameObject;

                if (hitObject.CompareTag("Item Pick Up"))
                {
                    Debug.Log("Inspect object picked up");
                  
                    child = Instantiate(prefab, placeholderChild.transform.position, Quaternion.identity, Parent.transform);
                    child.transform.localRotation = Quaternion.Euler(prefabRotation);
                    child.transform.position = (prefabPosition);
                    
                   objPickedUp = true;

                }
                else
                {
                    Debug.Log("Not an inventory item");
                }
            }
        
    }

    public void BackBttn()
    {
        if (child != null)
        {
            Debug.Log("put dat cookie daown");
         
            Destroy(child);
        }
      
        objPickedUp = false;
    }
}
