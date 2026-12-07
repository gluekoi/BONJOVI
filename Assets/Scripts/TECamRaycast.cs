using UnityEngine;
using TMPro;

public class TECamRaycast : MonoBehaviour
{
    public Camera playerCamera;
    public TMP_Text infoText;
    public float rayDistance = 10f;
    public LayerMask interactiveLayer;

    private void Start()
    {
        Debug.Log("TECamRyacst is running!");
    }



    private void Update()
    {
        if (playerCamera == null || infoText == null)
        return;

        Vector3 origin = playerCamera.transform.position;
        Vector3 direction = playerCamera.transform.forward;

        Debug.DrawRay(origin, direction * rayDistance, Color.red);

        RaycastHit hit;

        bool hasHit = Physics.Raycast(origin, direction, out hit, rayDistance, ~0, QueryTriggerInteraction.Collide);

        if (hasHit)
        {
            Debug.Log("Ray hit: " + hit.collider.name);
        }
        else
        {
            Debug.Log("Ray missed");
        }

       

        if (hasHit)
        {
            Debug.Log("Raycast hit: " + hit.collider.name);
            InteractiveTarget target = hit.collider.GetComponentInParent<InteractiveTarget>();

            if (target != null)
            {
                infoText.text = target.message;
                infoText.gameObject.SetActive(true);
                return;
            }
        }

        infoText.gameObject.SetActive(false);
    }
}