using UnityEngine;

public class RotateObj : MonoBehaviour
{

    public float rotationSpeed = 10f;
    private bool isRotating = false;
    private float startMousePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isRotating = true;
            startMousePosition = Input.mousePosition.x;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isRotating = false;
        }

        if (isRotating)
        {
            float mouseDelta = Input.mousePosition.x - startMousePosition;

            transform.Rotate(Vector3.up, mouseDelta * rotationSpeed * Time.deltaTime);
            startMousePosition = Input.mousePosition.x;
        }
    }
}
