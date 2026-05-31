using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    public Image flashImage;

    public void ShowFlash()
    {
        flashImage.enabled = true;
    }

    public void HideFlash()
    {
        flashImage.enabled = false;
    }
}
