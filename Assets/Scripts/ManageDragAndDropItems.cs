using UnityEngine;
using UnityEngine.UI;

public class ManageDragAndDropItem : MonoBehaviour
{

    // i gotta add some code that destroys the item from the list when it is used properly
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

    private AddObjectToInventory invtScript;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();

        layerMask = LayerMask.GetMask(nameOfLayer);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnMouseDownOnImage()
    {
        initialPos = transform.position;

        //Calculate Delta between Initial Image Pos and the Mouse Pos
        deltaPos = Input.mousePosition - transform.position;

    }

    public void OnMouseUpOnImage()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        //RayCast to check the overlay 3Dobject
        if(Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
        {
            //transform.position = Input.mousePosition - deltaPos;

            //transform.forward = -hit.normal;
            //Quaternion rotation = Quaternion.Euler(transform.forward);
            //Debug.Log(hit.normal);

            //Place indicator Object
            indicatorObj = Instantiate((GameObject)prefab);
            indicatorObj.transform.position = hit.point + hit.normal/100.0f;
            Vector3 targetPt = hit.point + hit.normal;
            indicatorObj.transform.LookAt(targetPt);

            //Pass the texture image to IndicatorObj
            //indicatorObj.transform.GetChild(0).GetComponent<RawImage>().texture = transform.GetComponent<RawImage>().texture;

            Destroy(thisObj);
          
        } 
        else
        {
            transform.position = initialPos;
        }
    }

    public void OnMouseDragImage()
    {
        //Debug.Log(Input.mousePosition);

        //Debug.Log(transform.position);

        transform.position = Input.mousePosition - deltaPos;
    }
}
