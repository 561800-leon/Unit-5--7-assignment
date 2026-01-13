using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuitGame : MonoBehaviour
{
    //public variable to reference the button text - set this up in the Unity editor
    public TMP_Text buttonText;

    public void ButtonMethod()
    {
        Object.FindFirstObjectByType<AudioManager>().Play("MenuButtonEFfect");
        Application.Quit();
    }


}
