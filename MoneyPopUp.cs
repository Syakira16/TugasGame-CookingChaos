using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MoneyPopUp : MonoBehaviour
{
    public TextMeshProUGUI textMesh;

    public float moveSpeed = 2f;

    public float destroyTime = 1f;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        transform.position +=
            Vector3.up * moveSpeed * Time.deltaTime;
    }

    public void Setup(int amount)
    {
        textMesh.text = "+" + amount.ToString();
    }
}
