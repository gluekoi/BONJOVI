using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class InspectionRaycast : MonoBehaviour
{
    public Transform raycastOrigin;
    public float rayDistance = 100f;
    public TMP_Text infoText;

    private InspectionTarget currentTarget;

    private class OriginalMaterial
    {
        public Material material;
        public string property;
        public Color originalColor;
    }

    private List<OriginalMaterial> originalMaterials =
        new List<OriginalMaterial>();

    void Update()
    {
        if (raycastOrigin == null) return;

        Ray ray = new Ray(
            raycastOrigin.position,
            raycastOrigin.forward
        );

        Debug.DrawRay(
            ray.origin,
            ray.direction * rayDistance,
            Color.red
        );

        RaycastHit hit;

        bool hasHit = Physics.Raycast(
            ray,
            out hit,
            rayDistance
        );

        InspectionTarget target = null;

        if (hasHit)
        {
            target = hit.collider.GetComponentInParent<InspectionTarget>();
        }

        if (target != currentTarget)
        {
            RemoveHighlight();

            currentTarget = target;

            if (currentTarget != null)
            {
                ApplyHighlight(currentTarget);

                infoText.text = currentTarget.information;
                infoText.gameObject.SetActive(true);
            }
            else
            {
                infoText.gameObject.SetActive(false);
            }
        }
    }

    void ApplyHighlight(InspectionTarget target)
    {
        Renderer[] renderers =
            target.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                string property = "";

                if (mat.HasProperty("_BaseColor"))
                    property = "_BaseColor";
                else if (mat.HasProperty("_Color"))
                    property = "_Color";

                if (property == "") continue;

                OriginalMaterial original = new OriginalMaterial();

                original.material = mat;
                original.property = property;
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
                original.material.SetColor(
                    original.property,
                    original.originalColor
                );
            }
        }

        originalMaterials.Clear();
    }

    void OnDisable()
    {
        RemoveHighlight();
        currentTarget = null;

        if (infoText != null)
        {
            infoText.gameObject.SetActive(false);
        }
    }
}