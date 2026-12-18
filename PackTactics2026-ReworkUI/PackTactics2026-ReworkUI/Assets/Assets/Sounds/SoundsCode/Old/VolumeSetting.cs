using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class VolumeSetting : MonoBehaviour
{

    [SerializeField] AudioMixer _MyMixer;

    [SerializeField] Slider _MasterSlider;
    [SerializeField] Slider _MusicSlider;
    [SerializeField] Slider _SFXSlider;
    public void Start()
    {
        if(PlayerPrefs.HasKey("MusicValue"))
        {
            LoadVolume();
        }  
        else
        {
            SetVolumeMaster();
            SetMusicVolume();
            SetSFXVolume();

        }  
    }

    public void SetVolumeMaster() // En slider cambiar el valor minimo por 0,0001
    {
        float volume = _MasterSlider.value;
        _MyMixer.SetFloat("Master", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("MasterValue", volume);
    }

    public void SetMusicVolume() // En slider cambiar el valor minimo por 0,0001
    {
        float volume = _MusicSlider.value;
        _MyMixer.SetFloat("Music", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("MusicValue", volume);
    }

    public void SetSFXVolume() // En slider cambiar el valor minimo por 0,0001
    {
        float volume = _SFXSlider.value;
        _MyMixer.SetFloat("SFX", Mathf.Log10(volume)*20);
        PlayerPrefs.SetFloat("SFXValue", volume);
    }

    void LoadVolume()
    {
        _MasterSlider.value = PlayerPrefs.GetFloat("MasterValue");
        _MusicSlider.value = PlayerPrefs.GetFloat("MusicValue");
        _SFXSlider.value = PlayerPrefs.GetFloat("SFXValue");

        SetVolumeMaster();
        SetMusicVolume();
        SetSFXVolume();
    }
}
