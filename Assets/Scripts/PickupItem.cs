
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    private bool isPickedUp = false;
    public DeliveryMapManager mapManager;

    private void OnTriggerEnter(Collider other)
    {
        if (isPickedUp) return;

        CarDelivery car = other.GetComponentInParent<CarDelivery>();

        if (car != null)
        {
            isPickedUp = true;

            car.PickupFood();

            Debug.Log("Food Picked Up Successfully!");

            mapManager.OnFoodPickedUp();

            Destroy(gameObject);
        }
    }
}
