using UnityEngine;
using UnityEngine.EventSystems;

public class DragItemTest : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler

{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  
    [Header("Setup")]
    public GameObject objectPrefab;
    public LayerMask groundLayer;
    public float heightOffset = 0.5f;

    private GameObject currentPreview;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (objectPrefab == null) return;
        currentPreview = Instantiate(objectPrefab);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentPreview == null) return;

        Ray ray = mainCamera.ScreenPointToRay(eventData.position);
        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
        {
            currentPreview.transform.position = hit.point + Vector3.up * heightOffset;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentPreview == null) return;

        // Cancel placement if released while still hovering over UI
        if (EventSystem.current.IsPointerOverGameObject())
        {
            Destroy(currentPreview);
        }

        currentPreview = null;
    }

}
