
using UnityEngine;

public class MinimapIndicator : MonoBehaviour
{
    [Header("References")]
    public Camera minimapCamera;
    public Transform target;
    public RectTransform minimapRect;
    public RectTransform marker;

    [Header("Settings")]
    public float edgePadding = 18f;

    void Update()
    {
        if (minimapCamera == null ||
            target == null ||
            minimapRect == null ||
            marker == null)
            return;

        Vector3 viewportPosition =
            minimapCamera.WorldToViewportPoint(target.position);

        float width = minimapRect.rect.width;
        float height = minimapRect.rect.height;

        Vector2 localPosition = new Vector2(
            (viewportPosition.x - 0.5f) * width,
            (viewportPosition.y - 0.5f) * height
        );

        Vector2 direction = new Vector2(
            localPosition.x / (width / 2f),
            localPosition.y / (height / 2f)
        );

        bool isInside =
            viewportPosition.z > 0 &&
            direction.magnitude <= 1f;

        if (!isInside)
        {
            if (viewportPosition.z < 0)
                direction = -direction;

            float radius = Mathf.Min(width, height) / 2f
                           - edgePadding;

            direction = direction.sqrMagnitude > 0.0001f
                ? direction.normalized
                : Vector2.up;

            marker.anchoredPosition = direction * radius;

            // Direction for arrow rotation
            localPosition = direction;
        }
        else
        {
            marker.anchoredPosition = localPosition;
        }

        marker.gameObject.SetActive(true);

        Vector2 arrowDirection = localPosition.normalized;

        float angle = Mathf.Atan2(
            arrowDirection.y,
            arrowDirection.x
        ) * Mathf.Rad2Deg;

        marker.localRotation =
            Quaternion.Euler(0, 0, angle - 90f);
    }
}
