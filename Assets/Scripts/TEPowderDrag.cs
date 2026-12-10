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

    void OnMouseDown()
    {
        if (canDrag == false)
        {
            return;
        }

        if (playerCamera == null)
        {
            return;
        }

        isDragging = true;

        dragDistance = Vector3.Dot(transform.position - playerCamera.transform.position, playerCamera.transform.forward);

        dragPlane = new Plane(playerCamera.transform.forward, transform.position);

        previousXPosition = transform.position.x;
        shakeDirection = 0;
        shakeCount = 0;
    }

    void OnMouseDrag()
    {
        if (canDrag == false || isDragging == false)
        {
            return;
        }

        if (playerCamera == null)
        {
            return;
        }

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (dragPlane.Raycast(ray, out float distance))
        {
            transform.position = ray.GetPoint(distance);
        }

        float currentXPosition = transform.position.x;
        float movement = currentXPosition - previousXPosition;

        if (Mathf.Abs(movement) > shakeThreshold)
        {
            int currentDirection = 0;

            if (movement > 0)
            {
                currentDirection = 1;
            }
            else
            {
                currentDirection = -1;
            }

            if (shakeDirection != 0 && currentDirection != shakeDirection)
            {
                shakeCount++;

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

    void OnMouseUp()
    {
        isDragging = false;
    }

    void Disappear()
    {
        if (blacklightMan != null)
        {
            blacklightMan.CompleteShaking();
        }

        if (secondDialogueCanvas != null)
        {
            secondDialogueCanvas.SetActive(true);
        }

        gameObject.SetActive(false);
    }

    public void DisableDragging()
    {
        canDrag = false;
        isDragging = false;
    }
}