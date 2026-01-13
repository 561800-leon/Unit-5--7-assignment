using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SfxScript : MonoBehaviour
{
    //public variable to reference the button text - set this up in the Unity editor


    public void ChangeSfxVolume(float volume)
    {
        AudioManager.instance.sfxVolume = volume;
        PlayerPrefs.SetFloat("sfxVolume", volume);

    }


}