using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class audioSetting : MonoBehaviour
{
    public Slider musicSlider;

    void Start()
    {
        float volume =
            PlayerPrefs.GetFloat(
                "MusicVolume",
                1f
            );

        musicSlider.value = volume;

        AudioListener.volume = volume;
    }

    public void ChangeVolume()
    {
        AudioListener.volume =
            musicSlider.value;

        PlayerPrefs.SetFloat(
            "MusicVolume",
            musicSlider.value
        );

        PlayerPrefs.Save();
    }
}
