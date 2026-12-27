
using UnityEngine;

public class CarDelivery : MonoBehaviour
{
    private bool hasFood = false;
    public DeliveryMapManager mapManager;

    public void PickupFood()
    {
        if (!hasFood)
        {
            hasFood = true;

            Debug.Log("Food Picked Up Successfully!");
        }
        else
        {
            Debug.Log("You already have food!");
        }
    }

    public void DeliverFood()
    {
        if (hasFood)
        {
            Debug.Log("Delivery Successful!");

            mapManager.OnDeliveryCompleted();

            hasFood = false;
        }
        else
        {
            Debug.Log("Delivery Failed! No food picked up.");
        }
    }
}
