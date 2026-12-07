using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class InventoryItems : MonoBehaviour
{
   public GameObject fullInventory;
   public GameObject usedItem;
   public Sprite itemImage;
   public Image[] inventory;

   private List<GameObject> items;
   private Color col;
   private int limit;

   void Start()
   {
    items = new List<GameObject>();
    col = Color.white;
    limit = 4;
    fullInventory.SetActive(false);
    usedItem.SetActive(false);
    Display();


   }

   void AddItem(GameObject item)
   {
    items.Add(item);
    item.SetActive(false);
    Display();

   }

   public void UseItem(int i)
   {
    if(i< items.Count)
    {
        switch(items[i].name)
        {
            case "Test Cube":
            {
                usedItem.SetActive(true);
                Invoke("ItemDone",1);
                items.RemoveAt(i);
                Display();

                break;

            }
        }
    }
   }

   void Display()
   {
    for(int i = 0; i < inventory.Length; i++)
    {
        if(i < items.Count)
        {
            switch(items[i].name)
            {
                case "Test Cube":
                    {
                        inventory[i].sprite = itemImage;
                        col.a = 1; //alpha channel set to 1
                        inventory[i].color = col;
                        break; //stop loop
                    }
            }
        }
        else
        {
            inventory[i].sprite = null;
            col.a = 0; //set alpha to 0
            inventory[i].color = col;
        }
    }
   }

   public void  OnMouseDown()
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
                if(items.Count >= limit)
                {
                    fullInventory.SetActive(true);
                    Invoke("RidText", 1);
                }
                else
                {
                   Debug.Log ("Add item");
                   AddItem(hitObject);
                }
            }
            else
            {
                Debug.Log("Not an inventory item");
            }
         }
     }
   

   void RidText()
   {
    fullInventory.SetActive(false);

   }

   void ItemDone()
   {
    usedItem.SetActive(false);
   }




}
