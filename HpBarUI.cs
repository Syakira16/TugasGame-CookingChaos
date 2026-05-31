using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBarUI : MonoBehaviour
{
    public Slider hpSlider;

    public PlayerMovement player;


    void Start()
    {
        hpSlider.maxValue = player.maxHP;
    }

    void Update()
    {
        hpSlider.value = player.hp;
    }
}
