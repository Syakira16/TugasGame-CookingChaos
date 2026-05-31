using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashBin : MonoBehaviour
{
    private bool playerInside = false;

    private PlayerMovement player;

    void Update()
    {
        if (playerInside &&
            Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Q DITEKAN");

            if (player.currentFood != "")
            {
                Debug.Log("MAKANAN DIBUANG");

                player.ClearFood();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("PLAYER MASUK TRASH");

            playerInside = true;

            player =
                collision.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("PLAYER KELUAR TRASH");

            playerInside = false;
        }
    }
}
