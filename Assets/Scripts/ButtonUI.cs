using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonUI : MonoBehaviour
{
    [SerializeField] public string newGameLevel = "Level 1";


    public void NewGameButton()
    {
        Object.FindFirstObjectByType<AudioManager>().Play("MenuButtonEffect");
        SceneManager.LoadScene(newGameLevel);
    }
}
