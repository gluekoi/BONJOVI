using UnityEngine;
using UnityEngine.Events;

public class ArmButtonManager : MonoBehaviour
{
    public GameObject armButton;
    public UnityEvent OnClick = new UnityEvent();

    void Start()
    {
        armButton = this.gameObject;
    }

    void Update()
    {
        if (UnityEngine.Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);
            Debug.DrawRay(ray.origin, ray.direction * 1000f, Color.red, 1f);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    
                    OnClick.Invoke();
                }
            }
        }
    }
}
