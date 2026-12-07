using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TETrayAutoMove : MonoBehaviour
{
    public Transform destinationPosition;

    public float moveSpeed = 5f;

    public float doubleClickTime = 0.3f;

    private Camera mainCamera;

    private bool hasMoved = false;

    private float lastClickTime = -1f;

    void Awake()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = mainCamera.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform && !hasMoved)
                {
                    Debug.Log("Tray clicked!");
                    if (Time.time - lastClickTime <= doubleClickTime)
                    {
                        StartCoroutine(MoveObject());
                    }

                    lastClickTime = Time.time;
                }
            }
        }
    }

    IEnumerator MoveObject()
    {
        hasMoved = true;

        while (Vector3.Distance(
            transform.position,
            destinationPosition.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                destinationPosition.position,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = destinationPosition.position;
    }
}
