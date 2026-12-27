
using UnityEngine;

public class DeliveryMapManager : MonoBehaviour
{
    [Header("World Markers")]
    public GameObject foodMarker;
    public GameObject deliveryMarker;

    [Header("Edge Indicators")]
    public GameObject foodEdgeIndicator;
    public GameObject deliveryEdgeIndicator;

    void Start()
    {
        // Initially show only food location
        foodMarker.SetActive(true);
        deliveryMarker.SetActive(false);

        foodEdgeIndicator.SetActive(true);
        deliveryEdgeIndicator.SetActive(false);
    }

    // Call this when player collects food
    public void OnFoodPickedUp()
    {
        foodMarker.SetActive(false);
        foodEdgeIndicator.SetActive(false);

        deliveryMarker.SetActive(true);
        deliveryEdgeIndicator.SetActive(true);

        Debug.Log("Minimap: Showing delivery destination");
    }

    // Call this when player completes delivery
    public void OnDeliveryCompleted()
    {
        deliveryMarker.SetActive(false);
        deliveryEdgeIndicator.SetActive(false);

        Debug.Log("Minimap: Delivery completed");
    }
}
