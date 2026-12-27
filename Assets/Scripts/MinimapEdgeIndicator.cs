
using UnityEngine;

public class MinimapEdgeIndicator : MonoBehaviour
{
    [Header("References")]
    public Camera minimapCamera;
    public Transform target;
    public RectTransform minimapRect;
    public RectTransform indicator;

    [Header("Settings")]
    public float edgePadding = 18f;

    void Update()
    {
        if (minimapCamera == null ||
            target == null ||
            minimapRect == null ||
            indicator == null)
        {
            indicator.gameObject.SetActive(false);
            return;
        }

        // Convert target world position into minimap viewport position
        Vector3 viewportPosition =
            minimapCamera.WorldToViewportPoint(target.position);

        Vector2 direction = new Vector2(
            viewportPosition.x - 0.5f,
            viewportPosition.y - 0.5f
        );

        // Check if target is inside the circular minimap
        bool isInside =
            viewportPosition.z > 0 &&
            direction.magnitude <= 0.5f;

        if (isInside)
        {
            indicator.gameObject.SetActive(false);
            return;
        }

        // Target is outside the minimap
        indicator.gameObject.SetActive(true);

        if (viewportPosition.z < 0)
        {
            direction = -direction;
        }

        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.up;
        }

        direction.Normalize();

        // Calculate circular boundary position
        float radius =
            Mathf.Min(
                minimapRect.rect.width,
                minimapRect.rect.height
            ) / 2f - edgePadding;

        indicator.anchoredPosition = direction * radius;

        // Rotate arrow towards target
        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        indicator.localRotation =
            Quaternion.Euler(0f, 0f, angle - 90f);
    }
}
