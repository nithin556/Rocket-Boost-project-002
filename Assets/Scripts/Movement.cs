using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength;
    [SerializeField] float rotationSpeed;

    [SerializeField] AudioClip mainEngine;

    [SerializeField] ParticleSystem leftBoosterParticles;
    [SerializeField] ParticleSystem rightBoosterParticles;
    [SerializeField] ParticleSystem thrustParticles;

    Rigidbody rb;
    AudioSource audioSource;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    // the player can move only when the script becomes enabled
    void OnEnable()//thrust and rotation enabled only if gameobject is enabled
    {
        thrust.Enable();
        rotation.Enable();
    }

    void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.deltaTime);
            thrustParticles.Play();
            if (audioSource.isPlaying == false)//else the sound plays multiple times when we keep pressing thrust
                audioSource.PlayOneShot(mainEngine);//playoneshot plays specific audioclip once
        }
        else
        {
            audioSource.Stop();
            thrustParticles.Stop();
        }
    }

    private void ProcessRotation()
    {   //here .forward is z
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)//going left using right booster
        {
            ApplyRotation(rotationSpeed);
            rightBoosterParticles.Play();
        }
        else if (rotationInput > 0)//going right using left booster
        {
            ApplyRotation(-rotationSpeed);
            leftBoosterParticles.Play();
        }
        else
        {
            rightBoosterParticles.Stop();
            leftBoosterParticles.Stop();
        }

    }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;//the physics system adds unwanted momentum so we freeze
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        rb.freezeRotation = false;//then we set it back to true
    }
}
