//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class MejaFood : MonoBehaviour
//{
//    public string foodName;

//    private bool playerInside = false;

//    private PlayerMovement player;

//    void Update()
//    {
//        if(playerInside && Input.GetKeyDown(KeyCode.E))
//        {
//            player.currentFood = foodName;

//            Debug.Log("Player mengambil : " + foodName);
//        }
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if(collision.CompareTag("Player"))
//        {
//            playerInside = true;

//            player = collision.GetComponent<PlayerMovement>();
//        }
//    }

//    private void OnTriggerExit2D(Collider2D collision)
//    {
//        if(collision.CompareTag("Player"))
//        {
//            playerInside = false;
//        }
//    }
//}
