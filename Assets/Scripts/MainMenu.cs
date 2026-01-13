using UnityEngine;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()

    {
        DontDestroyOnLoad(gameObject);

        Object.FindFirstObjectByType<AudioManager>().Play("BackgroundMusic");
    }

    // Update is called once per frame
    void Update()
    {
        AudioManager.instance.ChangeAudioSourceVolume("BackgroundMusic", AudioManager.instance.musicVolume);

    }



}
