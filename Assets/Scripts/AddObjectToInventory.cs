using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;
public class AddObjectToInventory : MonoBehaviour
{

    public List<GameObject> items;
    public Image[] inventoryBar;

    public Image[] inventoryOpen;

    private Color col;

    
    public Object itemImage;
    public Object itemImage2;
    public Object itemImage3;
    public Object itemImage4;
    public Object itemImage5;

    public GameObject InventoryBar;

    public GameObject InventoryFull;

    private int limit = 5;

    private ManageDragAndDropItem dragAndDropScript;

    void Start()
    {
        //items = new List<GameObject>();
        var invtItems = new List<GameObject>();
        col = Color.white;
    }
    // Update is called once per frame
    void Update()
    {
    PickupItems();
    RemoveItemfromInventory();
    }

    void PickupItems()
    {
    if (UnityEngine.Input.GetMouseButtonDown(0))
    {
        // Cast a ray from the camera to where you clicked
        Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);

        Debug.DrawRay(transform.position, 100000 * transform.forward, Color.green);


        // If the raycast hit something..
        if (Physics.Raycast(ray, out RaycastHit hit))


        {
            GameObject hitObject = hit.collider.gameObject;
            // Add hitObject to inventory...
            if (hitObject.tag == "Inventory Item")
            {
                if (items.Count >= limit)
                {
                    Debug.Log("inventory full");
                      
                }
                else
                {
                    Debug.Log("Add item");
                    AddItem(hitObject);
                }
            }
            else
            {
                Debug.Log("Not an inventory item");
            }
        }
    }
}

    void AddItem(GameObject item)
    {
        items.Add(item);
        item.SetActive(false);

        Display();
        DisplayInventoryOpen();

    }
    void Display()//populates sprites on Inventory Bar
    {
        int newIndex = items.Count - 1;

        var invtItems = new List<GameObject>();




        // Make sure we don't exceed the number of available inventory slots
        if (newIndex >= 0 && newIndex < inventoryOpen.Length)
        {
            
            switch (items[newIndex].name)
            {
                case "Test Cube":
                    {
                        Instantiate(itemImage, inventoryBar[newIndex].rectTransform.position, inventoryBar[newIndex].rectTransform.rotation, InventoryBar.transform);// i want to convert a specific spot in the inventory into my desired image
                                                                                                                                                                     //col.a = 1; //alpha channel set to 1
                        Debug.Log(inventoryBar[newIndex].transform.position);

                        


                        break; //stop loop
                    }
                case "Test Cube 2":
                    {
                        Instantiate(itemImage2, inventoryBar[newIndex].rectTransform.position, inventoryBar[newIndex].rectTransform.rotation, InventoryBar.transform);
                        break; //stop loop

                        
                    }
                case "Test Cube 3":
                    {
                        Instantiate(itemImage3, inventoryBar[newIndex].rectTransform.position, inventoryBar[newIndex].rectTransform.rotation, InventoryBar.transform);
                        break; //stop loop
                    }
                case "Test Cube 4":
                    {
                        Instantiate(itemImage4, inventoryBar[newIndex].rectTransform.position, inventoryBar[newIndex].rectTransform.rotation, InventoryBar.transform);
                        break; //stop loop
                    }
                case "Test Cube 5":
                    {
                        Instantiate(itemImage5, inventoryBar[newIndex].rectTransform.position, inventoryBar[newIndex].rectTransform.rotation, InventoryBar.transform);
                        break; //stop loop
                    }

            }
        }
        else
        {
            inventoryBar[newIndex].sprite = null;
            col.a = 0; //set alpha to 0
            inventoryBar[newIndex].color = col;
        }
        
    }

    void DisplayInventoryOpen() 
    {
    int newIndex = items.Count - 1;

    // Make sure we don't exceed the number of available inventory slots
    if (newIndex >= 0 && newIndex < inventoryOpen.Length)
    {
        switch (items[newIndex].name)
        {
                    case "Test Cube":
                        {
                            Instantiate(itemImage, inventoryOpen[newIndex].transform.position, inventoryOpen[newIndex].transform.rotation, InventoryFull.transform);
                            
                            break; //stop loop
                        }
                    case "Test Cube 2":
                        {
                            Instantiate(itemImage2, inventoryOpen[newIndex].transform.position, inventoryOpen[newIndex].transform.rotation, InventoryFull.transform);
                      
                            break; //stop loop
                        }
                    case "Test Cube 3":
                        {
                            Instantiate(itemImage3, inventoryOpen[newIndex].transform.position, inventoryOpen[newIndex].transform.rotation, InventoryFull.transform);
                        
                            break; //stop loop
                        }
                    case "Test Cube 4":
                        {
                            Instantiate(itemImage4, inventoryOpen[newIndex].transform.position, inventoryOpen[newIndex].transform.rotation, InventoryFull.transform);
                         
                            break; //stop loop
                        }
                    case "Test Cube 5":
                        {
                            Instantiate(itemImage5, inventoryOpen[newIndex].transform.position, inventoryOpen[newIndex].transform.rotation, InventoryFull.transform);
                            
                            break; //stop loop
                        }
                }
            }
            else
            {
                inventoryOpen[newIndex].sprite = null;
                col.a = 0; //set alpha to 0
                inventoryOpen[newIndex].color = col;
            }
        
    }

    public void RemoveItemfromInventory()
    {
        if (itemImage == null)
        {
            items.RemoveAll(item => item.name == "Test Cube");
            Debug.Log("Item used");
        }
    }
}

/*void RepositionRemainingIcons()
{
    for (int i = 0; i < items.Count; i++)
    {

        if (wholeItems.ContainsKey(items[i]))
        {
            List<GameObject> icons = wholeItems[items[i]]; //for the now blank spot 
            if (icons.Count > 0 && icons[0] != null && i < inventoryBar.Length)// if there exists anything within the icons list (e.g, is it greater than 0) and the 
            {
                icons[0].transform.position = inventoryBar[i].rectTransform.position;
            }
            if (icons.Count > 1 && icons[1] != null && i < inventoryOpen.Length)
            {
                icons[1].transform.position = inventoryOpen[i].transform.position;
            }
        }
    }
}*/