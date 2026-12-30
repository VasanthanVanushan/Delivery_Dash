
using UnityEngine;

public class CarDelivery : MonoBehaviour
{
    private bool hasFood = false;

    public DeliveryMapManager mapManager;

    [Header("Car Buff Effect")]
    public GameObject buff;

    public void PickupFood()
    {
        if (!hasFood)
        {
            hasFood = true;
            buff.SetActive(true);
            Debug.Log("Food Picked Up Successfully!");
        }
        else
        {
            Debug.Log("You already have food!");
        }
    }

    public void DeliverFood(GameObject deliveryPoint)
    {
        if (hasFood)
        {
            Debug.Log("Delivery Successful!");

            mapManager.OnDeliveryCompleted();

            hasFood = false;

            // Deactivate Buff effect
            buff.SetActive(false);

            // Destroy the delivery location
            Destroy(deliveryPoint);
        }
        else
        {
            Debug.Log("Delivery Failed! No food picked up.");
        }
    }
}
