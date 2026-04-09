using System.Net.Security;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ColliisonHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 0.0f;
    [SerializeField] AudioClip audioClipCrash;
    [SerializeField] AudioClip audioClipFinish;

    AudioSource audioSource;

    [SerializeField] bool isControllable;
    [SerializeField] bool isCollidable;

    [SerializeField] ParticleSystem successParticles;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        RespondToDebugKeys();
    }

    void OnCollisionEnter(Collision collision)
    {

        if (!isControllable || !isCollidable)
        {
            return;
        }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("All Good!");
                break;
            case "Fuel":
                Debug.Log("Fuel collected");
                break;
            case "Finish":
                Debug.Log("Successfully touchdown");
                loadNextSequence();
                break;
            default:
                Debug.Log("You Crashed");
                startCrashSequence();
                break;
        }

    }
    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        Debug.Log("Reloaded current level");
        SceneManager.LoadScene(currentScene);
    }
    void nextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex;

        nextScene = nextScene + 1;
        if (nextScene == SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("u have reached the end !");
        }
        else
        {
            Debug.Log("loading next level");
            SceneManager.LoadScene(nextScene);
        }
    }

    void startCrashSequence()
    {
        isControllable = false;
        GetComponent<Movement>().enabled = false;
        audioSource.Stop();
        audioSource.PlayOneShot(audioClipCrash);
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void loadNextSequence()
    {
        isControllable = false;
        GetComponent<Movement>().enabled = false;
        successParticles.Play();
        audioSource.Stop();
        audioSource.PlayOneShot(audioClipFinish);
        Invoke("nextLevel", levelLoadDelay);
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log("L - pressed Loading Next Level");
            loadNextSequence();
        }

        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            string x;
            isCollidable = !isCollidable;
            if (isCollidable)
                x = "collision activated";
            else
                x = "collision deactivated";
            Debug.Log("C - pressed Loading " + x);
        }

        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Escape key was pressed - Quitting");
            Application.Quit();
        }
    }
}
