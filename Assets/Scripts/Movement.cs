using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] private float thrustStrength = 10f;
    [SerializeField] private float rotationSpeed = 5;
    [SerializeField] AudioClip thrustSound;
    [SerializeField] ParticleSystem leftBoosterVFX;
    [SerializeField] ParticleSystem rightBoosterVFX;
    [SerializeField] ParticleSystem MainBoosterVFX;
    Rigidbody rb;
    // public Scene scene;
    private AudioSource audioSource;

    public bool playAudio = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();

    }

    private void FixedUpdate()
    {
        ProcessThrusting();
        ProcessRotation();
    }

    private void Update()
    {
        RespondToDebugKey();
    }

    private void RespondToDebugKey()
    {
        if (Keyboard.current.mKey.isPressed)
            playAudio = !playAudio;
    }

    private void ProcessThrusting()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();

        }
        else
        {
            StopThrusting();
        }
    }
    private void StartThrusting()
    {
        rb.AddRelativeForce(thrustStrength * Time.fixedDeltaTime * Vector3.up);
        if (!MainBoosterVFX.isPlaying)
        {
            MainBoosterVFX.Play();
        }
        if (!audioSource.isPlaying && playAudio)
        {
            audioSource.PlayOneShot(thrustSound);
        }
    }
    private void StopThrusting()
    {
        MainBoosterVFX.Stop();
        audioSource.Stop();
    }

    private void ProcessRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            RotateRight();

        }
        else if (rotationInput > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotating();
        }
    }
    private void RotateRight()
    {
        if (!leftBoosterVFX.isPlaying && thrust.IsPressed())
        {
            leftBoosterVFX.Play();
        }
        ApplyRotation(rotationSpeed);
    }
    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Time.deltaTime * rotationThisFrame * Vector3.forward);
        rb.freezeRotation = false;
    }
    private void RotateLeft()
    {
        if (!rightBoosterVFX.isPlaying && thrust.IsPressed())
        {
            rightBoosterVFX.Play();
        }
        ApplyRotation(-rotationSpeed);
    }
    private void StopRotating()
    {
        rightBoosterVFX.Stop();
        leftBoosterVFX.Stop();
    }
}
