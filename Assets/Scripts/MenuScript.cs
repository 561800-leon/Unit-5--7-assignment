using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MenuScript : MonoBehaviour
{

    public AudioMixer mixer;
    public Slider musicSlider, sfxSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.instance.Play("BackgroundMusic");

        //set slider volumes from playerprefs

    }

    // Update is called once per frame
    void Update()
    {
        mixer.SetFloat("music", AudioManager.instance.musicVolume);
        mixer.SetFloat("sfx", AudioManager.instance.sfxVolume);

    }

    public void SetMixerVolume(float volume, string mixerChannel)
    {

    }

}
