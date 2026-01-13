using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class ButtonScript : MonoBehaviour
{
    //public variable to reference the button text - set this up in the Unity editor
    


    public void ButtonMethod()
    {
        Object.FindFirstObjectByType<AudioManager>().Play("MenuButtonEFfect");

    }

    public void ChangeMusicVolume(float volume)
    {
        AudioManager.instance.musicVolume = volume;
        PlayerPrefs.SetFloat("musicVolume", volume);
        
    }

    public void MenuButtonEffect()
    {
        AudioManager.instance.Play("MenuButtonEffect");
    }

}