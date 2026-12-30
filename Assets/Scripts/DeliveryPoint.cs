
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
            if (deliveredCars.Contains(car)) return;

            deliveredCars.Add(car);

            car.DeliverFood(gameObject);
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
