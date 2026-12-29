
using UnityEngine;
using System.Collections.Generic;

public class DeliveryPoint : MonoBehaviour
{
    private HashSet<CarDelivery> deliveredCars = new HashSet<CarDelivery>();

    private void OnTriggerEnter(Collider other)
    {
        CarDelivery car = other.GetComponentInParent<CarDelivery>();

        if (car != null)
        {
            // Prevent multiple triggers from the same car
            if (deliveredCars.Contains(car)) return;

            deliveredCars.Add(car);

            car.DeliverFood();

            Destroy(gameObject);

        }
    }

    private void OnTriggerExit(Collider other)
    {
        CarDelivery car = other.GetComponentInParent<CarDelivery>();

        if (car != null)
        {
            deliveredCars.Remove(car);
        }
    }
}
