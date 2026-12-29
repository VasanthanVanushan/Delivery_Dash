
using UnityEngine;

public class DeliveryMapManager : MonoBehaviour
{
    [Header("GPS Indicators")]
    public MinimapIndicator foodIndicator;
    public MinimapIndicator deliveryIndicator;

    [Header("Targets")]
    public Transform foodLocation;
    public Transform deliveryLocation;

    void Start()
    {
        // Initially show only food GPS
        foodIndicator.target = foodLocation;
        foodIndicator.marker.gameObject.SetActive(true);

        // Hide delivery GPS
        deliveryIndicator.marker.gameObject.SetActive(false);
    }

    public void ShowFoodLocation()
    {
        foodIndicator.target = foodLocation;
        foodIndicator.marker.gameObject.SetActive(true);

        deliveryIndicator.marker.gameObject.SetActive(false);
    }

    public void OnFoodPickedUp()
    {
        // Hide food GPS
        foodIndicator.marker.gameObject.SetActive(false);

        // Activate delivery GPS
        deliveryIndicator.target = deliveryLocation;
        deliveryIndicator.marker.gameObject.SetActive(true);

        Debug.Log("GPS: Showing delivery destination");
    }

    public void OnDeliveryCompleted()
    {
        // Hide delivery GPS
        deliveryIndicator.marker.gameObject.SetActive(false);

        Debug.Log("GPS: Delivery completed");
    }
}
