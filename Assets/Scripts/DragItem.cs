using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DragItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler 
{
    Transform parentAfterDrag;
    [SerializeField] private Canvas canvas;
    public LayerMask groundLayer;

    public GameObject InventoryItem;

    private GameObject currentPreview;

    private Camera mainCamera;

    public float heightOffset = 0.5f;

    public void Awake()
    {
        mainCamera = Camera.main;
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
       
        currentPreview = Instantiate(InventoryItem);
        Debug.Log("Begin Drag");
        parentAfterDrag = transform.parent;
        //transform.SetParent(transform.root);
        transform.SetAsLastSibling();
       
    }

    public void OnDrag(PointerEventData eventData)
    {
        Debug.Log("Dragging");
       
        //Vector3 mousePosition = new Vector2(Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition).x, Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition).y);//theres no z here cuz we dont want object going into screen
        transform.position = UnityEngine.Input.mousePosition; //screentoworldpoint converts the mouse position to world position, so the object follows the mouse cursor
        /*Ray ray = mainCamera.ScreenPointToRay(eventData.position);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
        {
            transform.position = hit.point + Vector3.up;
            currentPreview.transform.position = hit.point + Vector3.up * heightOffset;
        }*/
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("End Drag");
        //transform.SetParent(parentAfterDrag);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
}
