using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Level2Load : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void ButtonMethod()
    {
        Object.FindFirstObjectByType<AudioManager>().Play("MenuButtonEFfect");
        SceneManager.LoadScene("Level 2");

    }
}
