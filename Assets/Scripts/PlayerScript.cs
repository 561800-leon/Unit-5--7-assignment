using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerScript : MonoBehaviour
{

    AudioSource audioSource;
    public AudioClip sfx1;  
    Rigidbody rb;
    public int score = 0;
    public int highScore = 0;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        if (PlayerPrefs.HasKey("HighScore") == true)
        {
            highScore = PlayerPrefs.GetInt("HighScore");
        }
        else
        {
            PlayerPrefs.SetInt("HighScore", 0);
        }







    }

    void PlaySoundEffect()
    {
        audioSource.PlayOneShot(sfx1, 0.7f); // play audio clip with volume 0.7
    }




    // Update is called once per frame
    void Update()
    {
        float xvel, zvel, yvel;

        xvel = rb.linearVelocity.x;
        zvel = rb.linearVelocity.z;
        yvel = rb.linearVelocity.y;

        if (Input.GetKey("w"))
        {
            zvel = 3f;
        }

        if (Input.GetKey("a"))
        {
            xvel = -3f;
        }

        if (Input.GetKey("s"))
        {
            zvel = -3f;
        }

        if (Input.GetKey("d"))
        {
            xvel = 3f;
        }

        if (Input.GetKey(KeyCode.Space))
            yvel = 3f;


        rb.linearVelocity = new Vector3(xvel, yvel, zvel);


        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            score = score + 100;
            print (score);
        }


        if (Input.GetKeyDown("-"))
        {
            score = score - 100;
            print(score);
        }

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
            Debug.Log("New High Score: " + highScore);
        }


    }



}


