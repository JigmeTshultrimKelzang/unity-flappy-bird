using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Other objects
    [SerializeField] private InputManager inputManager;
    [SerializeField] private GameOverManager gameOverManager;

    // Flap variables
    [Header("Flap Config")]
    [SerializeField] private float flapForce;
    [SerializeField] private float gravityMultipler;
    private bool flapRequested = false;

    // Tilt variables
    [Header("Tilt Config")]
    [SerializeField] private float tiltUpSpeed;
    [SerializeField] private float tiltDownSpeed;
    [SerializeField] private Vector3 tiltUpAngle;
    [SerializeField] private Vector3 tiltDownAngle;
    [SerializeField] private float tiltUpCompletionAngle;
    private bool isTiltingUpwards;
    private Quaternion tiltUpQuaternion;
    private Quaternion tiltDownQuaternion;

    // Sound variables
    [Header("Sound Config")]
    [SerializeField] private AudioClip flapSound;
    [SerializeField] private float flapVolume;
    [SerializeField] private AudioClip crashSound;
    [SerializeField] private float crashVolume;
    [SerializeField] private float minPitch;
    [SerializeField] private float maxPitch;
    private bool crashSoundPlayed = false;

    // Components
    private Rigidbody rb;
    private AudioSource audioSource;

    private void Start()
    {
        // Get components
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        tiltUpQuaternion = Quaternion.Euler(tiltUpAngle);
        tiltDownQuaternion = Quaternion.Euler(tiltDownAngle);
        Physics.gravity *= gravityMultipler;
    }

    private void Update()
    {
        if (!gameOverManager.GetGameIsOver())
        {
            if (inputManager.FlapActionTriggered())
            {
                flapRequested = true;
                isTiltingUpwards = true;

                audioSource.pitch = Random.Range(minPitch, maxPitch);
                audioSource.PlayOneShot(flapSound, flapVolume);
            }

            HandleTilt();
        }
        else
        {
            if (!crashSoundPlayed)
            {
                crashSoundPlayed = true;
                audioSource.PlayOneShot(crashSound, crashVolume);
            }
            rb.constraints = RigidbodyConstraints.FreezePositionY;
        }
    }

    private void FixedUpdate()
    {
        if (flapRequested)
        {
            Flap();
            flapRequested = false;
        }
    }

    private void Flap()
    {
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(Vector3.up * flapForce, ForceMode.Impulse);
    }


    private void HandleTilt()
    {
        if (isTiltingUpwards)
        {
            SmoothTilt(tiltUpQuaternion, tiltUpSpeed);
            if (Quaternion.Angle(transform.rotation, tiltUpQuaternion) < tiltUpCompletionAngle)
            {
                isTiltingUpwards = false;
            }
        }
        else
        {
            SmoothTilt(tiltDownQuaternion, tiltDownSpeed);
        }
    }


    private void SmoothTilt(Quaternion targetQuaternion, float tiltSpeed)
    {
        transform.rotation = Quaternion.Lerp(
                transform.rotation,
                targetQuaternion,
                tiltSpeed * Time.deltaTime
                );
    }
}
