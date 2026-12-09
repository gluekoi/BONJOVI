using UnityEngine;

public class TEPowderDrag : MonoBehaviour
{
    public Camera playerCamera;

    private bool canDrag = false;
    private bool isDragging = false;

    private float dragDistance;
    private Plane dragPlane;

    public float shakeThreshold = 0.5f;
    public int requiredShakeCount = 15;

    private float previousXPosition;
    private int shakeDirection = 0;
    private int shakeCount = 0;

    public GameObject secondDialogueCanvas;

    public TEBlacklightMan blacklightMan;

    public void EnableDragging()
    {
        canDrag = true;
    }

    private void OnMouseDown()
    {
        if (!canDrag) return;

        isDragging = true;

        dragDistance = Vector3.Dot(transform.position - playerCamera.transform.position, playerCamera.transform.forward);

        dragPlane = new Plane(playerCamera.transform.forward, transform.position);

        previousXPosition = transform.position.x;
        shakeDirection = 0;
        shakeCount = 0;
    }

    private void OnMouseDrag()
    {
        if (!canDrag || !isDragging) return;

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (dragPlane.Raycast(ray, out float distance))
        {
            transform.position = ray.GetPoint(distance);
        }

        float currentXPosition = transform.position.x;
        float movement = currentXPosition - previousXPosition;

        if (Mathf.Abs(movement) > shakeThreshold)
        {
            int currentDirection = movement > 0 ? 1 : -1;

            if (shakeDirection != 0 && currentDirection != shakeDirection)
            {
                shakeCount++;
                Debug.Log("Shake count: " + shakeCount);

                if (shakeCount >= requiredShakeCount)
                {
                    Disappear();
                    return;
                }
            }

            shakeDirection = currentDirection;
            previousXPosition = currentXPosition;
        }
    }

    private void OnMouseUp()
    {
        isDragging = false;
    }

    private void Disappear()
    {
        Debug.Log("Object has been shaken enough!");

        if(blacklightMan != null)
        {
            blacklightMan.CompleteShaking();
        }
        secondDialogueCanvas.SetActive(true);
        gameObject.SetActive(false);
    }

    public void DisableDragging()
    {
        canDrag = false;
        isDragging = false;
    }
}
