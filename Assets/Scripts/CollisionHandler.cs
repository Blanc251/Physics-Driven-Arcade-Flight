using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Audio;
public class CollisionHandler : MonoBehaviour
{
    private bool isControllable = true;
    private AudioSource audioSource;
    private float crashSoundDelay = 2f;
    private float finishSoundDelay = 2f;
    [SerializeField] AudioClip crashSound;
    [SerializeField] AudioClip successSound;
    [SerializeField] ParticleSystem crashParticle;
    [SerializeField] ParticleSystem successParticle;
    private bool isCollidable = true;

    private void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.isPressed)
        {
            Invoke("LoadNextLevel", 2f);
        }
        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidable = !isCollidable;
        }
    }
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        RespondToDebugKeys();
    }
    void OnCollisionEnter(Collision collision)
    {
        if (!isControllable || !isCollidable) return;

        switch (collision.gameObject.tag)
        {
            case "Start":
                Debug.Log("Start");
                break;
            case "Goal":
                OnGoalReached();
                break;
            default:
                OnCrash();
                break;
        }
    }

    private void OnGoalReached()
    {
        isControllable = false;
        audioSource.Stop();
        successParticle.Play();
        audioSource.PlayOneShot(successSound);
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", finishSoundDelay);
    }
    private void OnCrash()
    {
        isControllable = false;
        audioSource.Stop();
        crashParticle.Play();
        audioSource.PlayOneShot(crashSound);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", crashSoundDelay);
    }
    private void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        currentScene++;
        if (currentScene == SceneManager.sceneCountInBuildSettings)
        {
            currentScene = 0;
            SceneManager.LoadScene(currentScene);
        }
        SceneManager.LoadScene(currentScene);
    }

    private void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}