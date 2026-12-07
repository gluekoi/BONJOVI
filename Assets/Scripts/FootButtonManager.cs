using UnityEngine;
using UnityEngine.Events;

public class FootButtonManager : MonoBehaviour
{
    public GameObject footButton;
    public UnityEvent OnClick = new UnityEvent();

    void Start()
    {
        footButton = this.gameObject;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Debug.DrawRay(ray.origin, ray.direction * 1000f, Color.red, 1f);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    Debug.Log("Button Clicked");
                    OnClick.Invoke();
                }
            }
        }
    }
}

