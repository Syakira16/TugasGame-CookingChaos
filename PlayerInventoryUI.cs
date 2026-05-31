using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerInventory : MonoBehaviour
{
    public PlayerMovement player;
    public TextMeshProUGUI foodText;

    void Update()
    {
        foodText.text = "Food : " + player.currentFood;
    }
}
