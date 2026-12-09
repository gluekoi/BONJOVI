using UnityEngine;
using System.Collections.Generic;

public class OBJHighlight : MonoBehaviour
{
    public Transform raycastOrigin;
    public float rayDistance = 100f;
    public InteractionManager manager;

    private InteractiveTarget currentTarget;

    public bool gunIsActive = false;

    private class OriginalMaterial
    {
        public Material material;
        public string colorProperty;
        public Color originalColor;
    }

    private List<OriginalMaterial> originalMaterials = new List<OriginalMaterial>();

    void Update()
    {
        if(raycastOrigin == null) return;

        Ray ray = new Ray(raycastOrigin.position, raycastOrigin.forward);
        Debug.DrawRay(ray.origin, ray.direction * rayDistance, Color.red);

        RaycastHit hit;

        bool hasHit = Physics.Raycast(ray, out hit, rayDistance);

        InteractiveTarget target = null;

        if (hasHit)
        {
            target = hit.collider.GetComponentInParent<InteractiveTarget>();
        }

        if (target != currentTarget)
        {
            RemoveHighlight();

            currentTarget = target;

            if (currentTarget != null)
            {
                ApplyHighlight(currentTarget);
            }
        }
        
        if (gunIsActive && currentTarget != null && Input.GetMouseButtonDown(0))
        {
           if(manager != null)
           {
            manager.ShowInformation("28°C");
           }
           else
           {
            Debug.LogError("Interaction Manager is not assigned");
           }
        }
    }

    void ApplyHighlight(InteractiveTarget target)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                string property = "";

                if (mat.HasProperty("_BaseColor"))
                    property = "_BaseColor";
                else if (mat.HasProperty("_Color"))
                    property = "_Color";

                if (property == "")
                    continue;

                OriginalMaterial original = new OriginalMaterial();

                original.material = mat;
                original.colorProperty = property;
                original.originalColor = mat.GetColor(property);

                originalMaterials.Add(original);

                mat.SetColor(property, Color.blue);
            }
        }
    }

    void RemoveHighlight()
    {
        foreach (OriginalMaterial original in originalMaterials)
        {
            if (original.material != null)
            {
                original.material.SetColor(original.colorProperty, original.originalColor);
            }
        }

        originalMaterials.Clear();
    }

    void OnDisable()
    {
        RemoveHighlight();
        currentTarget = null;
    }
}
