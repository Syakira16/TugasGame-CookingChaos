using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public int maxCustomer = 2;

    public GameObject customerPrefab;

    public Transform spawnPoint;

    public Transform[] customerPoints;

    public float spawnDelay = 5f;

    private float gameTime;
    private int currentMaxCustomer;

    private List<Transform> usedPoints =
        new List<Transform>();

    void Start()
    {
        currentMaxCustomer = 2;
        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        gameTime += Time.deltaTime;

        if (gameTime > 30f)
        {
            currentMaxCustomer = 3;
        }

        if (gameTime > 60f)
        {
            currentMaxCustomer = 4;
        }

        if (gameTime > 90f)
        {
            currentMaxCustomer = 5;
        }
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            GameObject[] customers =
                GameObject.FindGameObjectsWithTag("Customer");

            if (customers.Length < currentMaxCustomer)
            {
                SpawnCustomer();
            }

            float currentSpawnDelay =
                Mathf.Clamp(
                    spawnDelay - (gameTime / 30f),
                    1.5f,
                    spawnDelay
                );

            yield return new WaitForSeconds(currentSpawnDelay);
        }
    }

    void SpawnCustomer()
    {
        Transform emptyPoint = GetEmptyPoint();

        if (emptyPoint == null)
            return;

        GameObject customer = Instantiate(
            customerPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        CustomerMove move =
            customer.GetComponent<CustomerMove>();

        move.targetPoint = emptyPoint;

        usedPoints.Add(emptyPoint);

        CustomerOrder order =
            customer.GetComponent<CustomerOrder>();

        order.myPoint = emptyPoint;
        order.spawner = this;
    }

    Transform GetEmptyPoint()
    {
        foreach (Transform point in customerPoints)
        {
            if (!usedPoints.Contains(point))
            {
                return point;
            }
        }

        return null;
    }

    public void FreePoint(Transform point)
    {
        if (usedPoints.Contains(point))
        {
            usedPoints.Remove(point);
        }
    }
}