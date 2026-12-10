using UnityEngine;
using TMPro;

public class InspectionRaycast : MonoBehaviour
{
    public Transform raycastOrigin;
    public float rayDistance = 100f;
    public TMP_Text infoText;

    private InspectionTarget currentTarget;
    private Renderer[] highlightedRenderers;
    private Color[] originalColors;

    void Update()
    {
        if (raycastOrigin == null)
        {
            return;
        }

        Ray ray = new Ray(raycastOrigin.position, raycastOrigin.forward);
        RaycastHit hit;

        InspectionTarget target = null;

        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            target = hit.collider.GetComponentInParent<InspectionTarget>();
        }

        // check to look at things
        if (target != currentTarget)
        {
            RemoveHighlight();

            currentTarget = target;

            if (currentTarget != null)
            {
                ApplyHighlight(currentTarget);

                if (infoText != null)
                {
                    infoText.text = currentTarget.information;
                    infoText.gameObject.SetActive(true);
                }
            }
            else
            {
                if (infoText != null)
                {
                    infoText.gameObject.SetActive(false);
                }
            }
        }
    }

    void ApplyHighlight(InspectionTarget target)
    {
        if (target == null)
        {
            return;
        }

        highlightedRenderers = target.GetComponentsInChildren<Renderer>();
        originalColors = new Color[highlightedRenderers.Length];

        for (int i = 0; i < highlightedRenderers.Length; i++)
        {
            Material mat = highlightedRenderers[i].material;

            string property = "_Color";

            if (mat.HasProperty("_BaseColor"))
            {
                property = "_BaseColor";
            }

            if (mat.HasProperty(property))
            {
                originalColors[i] = mat.GetColor(property);
                mat.SetColor(property, Color.blue);
            }
        }
    }

    void RemoveHighlight()
    {
        if (highlightedRenderers == null)
        {
            return;
        }

        for (int i = 0; i < highlightedRenderers.Length; i++)
        {
            if (highlightedRenderers[i] != null)
            {
                Material mat = highlightedRenderers[i].material;

                string property = "_Color";

                if (mat.HasProperty("_BaseColor"))
                {
                    property = "_BaseColor";
                }

                if (mat.HasProperty(property))
                {
                    mat.SetColor(property, originalColors[i]);
                }
            }
        }

        highlightedRenderers = null;
        originalColors = null;
    }

    public void ResetInspection()
    {
        RemoveHighlight();
        currentTarget = null;

        if (infoText != null)
        {
            infoText.gameObject.SetActive(false);
        }
    }

    void OnDisable()
    {
        ResetInspection();
    }
}