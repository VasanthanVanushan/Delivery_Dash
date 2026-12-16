
using UnityEngine;

public class CarDelivery : MonoBehaviour
{
    private bool hasFood = false;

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

            hasFood = false;
        }
        else
        {
            Debug.Log("Delivery Failed! No food picked up.");
        }
    }
}
