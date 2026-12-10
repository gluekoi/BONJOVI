using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AddItemTest : MonoBehaviour
{
    public List<GameObject> items = new List<GameObject>();
    public Image[] inventoryBar;
    public Image[] inventoryOpen;

    public GameObject itemImage;
    public GameObject itemImage2;
    public GameObject itemImage3;
    public GameObject itemImage4;
    public GameObject itemImage5;

    public GameObject InventoryBar;
    public GameObject InventoryFull;

    private int limit = 5;

    private DragandDropTest DragScript;
    private SyringeDragAndDrop SyringeScript;
    private SyringeWBloodDragAndDrop SyringeBloodScript;
    private HistologySlideDragAndDrop histoSlideScript;
    private DirtDragAndDrop dirtScript;

    // Maps each picked-up world item to its two UI icons (Bar + Full)
    // Dictionaries can store multiple types of values as value pairs consisting of a key and a value instead of normal lists that only store one type of value. In this case, the key is the world item (GameObject) and the value is a list of its two UI icons (List<GameObject>).
    private Dictionary<GameObject, List<GameObject>>
    wholeItems = new Dictionary<GameObject, List<GameObject>>();

    //Syringe stuff
    public GameObject SyrWBlood;
    public GameObject SyrAnim;
    public GameObject SyrCam;
    public GameObject SyrBloodAnim;
    public GameObject BACRes;
    
    public GameObject textPanel;
    public GameObject syringeText;
    public GameObject petriText;
    public GameObject histoSlideText;

    public GameObject gasChroma1;
    public GameObject gasChroma2;
    public GameObject gasChroma3;

    public GameObject histoPanel;
    public GameObject dirtPanel;




    void Update()
    {
        PickupItems();
    }

    void PickupItems()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject hitObject = hit.collider.gameObject;

                if (hitObject.CompareTag("Inventory Item"))
                {

                    if (items.Count >= limit)
                    {
                        Debug.Log("Inventory full");
                    }
                    else
                    {
                        AddItem(hitObject);
                        Debug.Log("Item Added");
                    }
                }
            }
            else
            {
                Debug.Log("Not an inventory item");
            }
        }
    }

    void AddItem(GameObject item)
    {
        items.Add(item);
        item.SetActive(false);

        int newIndex = items.Count - 1;
        var prefabToSpawn = GetPrefabForItem(item.name);

        if (prefabToSpawn != null)
        {
            wholeItems[item] = new List<GameObject>();

          
            if (newIndex < inventoryBar.Length)
            {

                GameObject barUI = Instantiate(prefabToSpawn, inventoryBar[newIndex].rectTransform.position, inventoryBar[newIndex].rectTransform.rotation, InventoryBar.transform);
                LinkDragScript(barUI, item);
                LinkSyringeScript(barUI, item);
                LinkSyringeBloodScript(barUI, item);
                LinkHistoSlideScript(barUI, item);
                LinkDirtScript(barUI, item);
                wholeItems[item].Add(barUI);//adds newly instantiated barUI icon to list of spawned icons
            }

            
            if (newIndex < inventoryOpen.Length)
            {
                GameObject fullUI = Instantiate(prefabToSpawn, inventoryOpen[newIndex].transform.position, inventoryOpen[newIndex].transform.rotation, InventoryFull.transform);
                LinkDragScript(fullUI, item);
                LinkSyringeScript(fullUI, item);
                LinkSyringeBloodScript(fullUI, item);
                LinkHistoSlideScript(fullUI, item);
                LinkDirtScript(fullUI, item);
                wholeItems[item].Add(fullUI);
            }
        }
    }

    
    public void RemoveItem(GameObject itemToRemove)// when this script is called the current game object is assigned to itemtoRemove
    {
        if (wholeItems.ContainsKey(itemToRemove))// if the dicstionary contains the item to remove, then destroy the UI icons associated with it
        {
            foreach (GameObject itemUI in wholeItems[itemToRemove])  // for each game object (now called itemUI) now reffered to as itemtoRemove KILL ITTT
            {
                if (itemUI != null) 
                {
                    Destroy(itemUI);
                }
            }
            wholeItems.Remove(itemToRemove); //remove item from dictionary
        }

        if (items.Contains(itemToRemove))
        {
            items.Remove(itemToRemove);
        }

       
        RepositionRemainingIcons();
    }

    void RepositionRemainingIcons()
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
    }

    GameObject GetPrefabForItem(string itemName)// this shorthands the switch function since im using it twice in two inventory bars
    {
        switch (itemName)
        {
            case "Syringe": 
            StartCoroutine(SyringeText());
            return itemImage;  
            case "Syringe With Blood":
            
            return itemImage2;
            case "SlideBox":
                StartCoroutine(HistoSlideText());
                return itemImage3;
            case "Petri":
                StartCoroutine(PetriText());
            return itemImage4;
            case "Test Cube 5": return itemImage5;
            case "Test Cube 6": return itemImage;
            default: return null;
        }
    }





    //linking objects to this script
    void LinkDragScript(GameObject uiObject, GameObject worldItem)//links the worldItem to uiObject
    {
        DragScript = uiObject.GetComponent<DragandDropTest>();
        if (DragScript != null)
        {
            DragScript.Setup(this, worldItem);
        }
    }
    void LinkSyringeScript(GameObject uiObject, GameObject worldItem)//links the worldItem to uiObject
    {
        SyringeScript = uiObject.GetComponent<SyringeDragAndDrop>();
        if (SyringeScript != null)
        {
            SyringeScript.Setup(this, worldItem);
        }
    }
    void LinkSyringeBloodScript(GameObject uiObject, GameObject worldItem)//links the worldItem to uiObject
    {
        SyringeBloodScript = uiObject.GetComponent<SyringeWBloodDragAndDrop>();
        if (SyringeBloodScript != null)
        {
            SyringeBloodScript.Setup(this, worldItem);
        }
    }
     void LinkHistoSlideScript(GameObject uiObject, GameObject worldItem)//links the worldItem to uiObject
    {
        histoSlideScript = uiObject.GetComponent<HistologySlideDragAndDrop>();
        if (histoSlideScript != null)
        {
            histoSlideScript.Setup(this, worldItem);
        }
    }
     void LinkDirtScript(GameObject uiObject, GameObject worldItem)//links the worldItem to uiObject
    {
        dirtScript = uiObject.GetComponent<DirtDragAndDrop>();
        if (dirtScript != null)
        {
            dirtScript.Setup(this, worldItem);
        }
    }



    //CoRoutines
private IEnumerator GasChromaText()
{
    textPanel.SetActive(true);
    gasChroma1.SetActive(true);

    yield return new WaitForSeconds(8);
    gasChroma1.SetActive(false);
    gasChroma2.SetActive(true);

    yield return new WaitForSeconds(6);
    gasChroma2.SetActive(false);
    gasChroma3.SetActive(true);

    yield return new WaitForSeconds(4);
    textPanel.SetActive(false);
    gasChroma3.SetActive(false);
}

private IEnumerator SyringeText()
{
    textPanel.SetActive(true);
    syringeText.SetActive(true);

    yield return new WaitForSeconds(4);

    textPanel.SetActive(false);
    syringeText.SetActive(false);
}

    private IEnumerator PetriText()
    {
        textPanel.SetActive(true);
        petriText.SetActive(true);

        yield return new WaitForSeconds(4);

        textPanel.SetActive(false);
        petriText.SetActive(false);
    }

    private IEnumerator HistoSlideText()
    {
        textPanel.SetActive(true);
        histoSlideText.SetActive(true);

        yield return new WaitForSeconds(4);

        textPanel.SetActive(false);
        histoSlideText.SetActive(false);
    }


    public void PlaySyringeSequence()
{
    StartCoroutine(SyringeRoutine());
}

private IEnumerator SyringeRoutine()
{
    Debug.Log("SyringeAnim started");
    SyrCam.SetActive(true);
    Instantiate(SyrAnim, new Vector3(24.25f, 49.09f, 36.9f), Quaternion.identity);
    
    // Use WaitForSecondsRealtime(delay) if your game ever sets Time.timeScale = 0
    yield return new WaitForSeconds(2);
    SyrCam.SetActive(false);
    GameObject bloodSyr = Instantiate(SyrWBlood, new Vector3(26.21f, 41.64f, 32.84f), Quaternion.identity);
    bloodSyr.name = "Syringe With Blood";
    Debug.Log("SyringeWBlood Instantiated");
    
}

    public void PlaySyringeBloodSequence()
{
    StartCoroutine(SyringeBloodRoutine());
}

private IEnumerator SyringeBloodRoutine()
{
    Debug.Log("Coroutine playing");
    StartCoroutine(GasChromaText());
    Instantiate(SyrBloodAnim, new Vector3(63.389f,49.543f, 30.6451f), Quaternion.identity);
    Debug.Log("GasChroma anim play");
    // Use WaitForSecondsRealtime(delay) if your game ever sets Time.timeScale = 0
    yield return new WaitForSeconds(14);
        //Instantiate(BACRes, compScreen.transform.position, Quaternion.identity, Computer.transform); //last variable is parent object
        BACRes.gameObject.SetActive(true); 


    }

    public void HistoPanel()
    {
        histoPanel.SetActive(true);
    }

     public void DirtPanel()
    {
        dirtPanel.SetActive(true);
    }

}
