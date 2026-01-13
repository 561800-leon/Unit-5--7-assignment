using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class Level1Load : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void ButtonMethod()
    {
        Object.FindFirstObjectByType<AudioManager>().Play("MenuButtonEffect");
        SceneManager.LoadScene("Level 1");


    }
}