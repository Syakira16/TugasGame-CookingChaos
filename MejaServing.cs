using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MejaServing : MonoBehaviour
{
    private PlayerMovement playerInside;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside =
                collision.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInside = null;
        }
    }

    void Update()
    {
        if (playerInside == null)
            return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            ServeFood();
        }
    }

    void ServeFood()
    {
        Debug.Log("F DITEKAN");
        if (playerInside.currentFood == "")
            return;

        CustomerOrder[] customers =
            FindObjectsOfType<CustomerOrder>();

        CustomerOrder nearestCustomer = null;

        float nearestDistance = 999f;

        foreach (CustomerOrder customer in customers)
        {
            if (customer.currentState != CustomerState.Waiting)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                customer.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestCustomer = customer;
            }
        }

        if (nearestCustomer != null)
        {
            nearestCustomer.ReceiveFood(
                playerInside.currentFood
            );

            playerInside.ClearFood();

            Debug.Log("Makanan diberikan");
        }
    }
}
