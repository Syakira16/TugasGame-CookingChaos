using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerMove : MonoBehaviour
{
    public Transform targetPoint;

    public float speed = 3f;

    private bool hasArrived = false;

    void Start()
    {
        GameObject target =
            GameObject.Find("CustomerTarget");

        if (target != null)
        {
            targetPoint = target.transform;
        }
    }

    void Update()
    {
        // kalau target belum ada
        if (targetPoint == null)
            return;
        
        // kalau sudah sampai
        if (hasArrived)
            return;

        // gerak ke target
        transform.position = Vector2.MoveTowards(
            transform.position,
            targetPoint.position,
            speed * Time.deltaTime
        );

        // cek jarak
        float distance = Vector2.Distance(
            transform.position,
            targetPoint.position
        );

        // jika sudah dekat
        if (distance < 0.1f)
        {
            hasArrived = true;
        }
    }

    //public Transform targetPoint;
    //public float moveSpeed = 3f;

    //private bool hasArrived = false;

    //void Update()
    //{
    //    if (hasArrived) return;

    //    transform.position = Vector2.MoveTowards(
    //        transform.position,
    //        targetPoint.position,
    //        moveSpeed * Time.deltaTime
    //    );

    //    if (Vector2.Distance(transform.position, targetPoint.position) < 0.1f)
    //    {
    //        hasArrived = true;
    //    }
    //}
}
