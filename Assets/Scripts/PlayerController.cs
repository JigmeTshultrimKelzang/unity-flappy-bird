using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
    // Other objects
    [SerializeField] private InputManager inputManager;

    // Idle flap variables
    [SerializeField] private GameObject idleFlapTriggerObject;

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

    // Components
    private Rigidbody rb;
    private AudioSource audioSource;

    // Player State
    private bool isAlive = true;
    private bool isIdle = true;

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
        HandleTilt();

        if (GameManager.Instance.GameIsRunning() && isAlive)
        {
            isIdle = false;
            if (inputManager.FlapActionTriggered())
            {
                flapRequested = true;
            }
        }
        else if (!GameManager.Instance.GameIsRunning() && isAlive)
        {
            isIdle = true;
        }

        if (isIdle)
        {
            idleFlapTriggerObject.SetActive(true);
        }
        else
        {
            idleFlapTriggerObject.SetActive(false);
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
        isTiltingUpwards = true;
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(Vector3.up * flapForce, ForceMode.Impulse);

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(flapSound, flapVolume);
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

    public void SetIsAlive(bool boolean)
    {
        if (boolean)
        {
            isAlive = boolean;
            rb.constraints = ~RigidbodyConstraints.FreezePositionY;
            MoveLeft[] obstacles = FindObjectsByType<MoveLeft>();
            foreach (MoveLeft obstacle in obstacles)
            {
                Destroy(obstacle.gameObject);
            }
        }
        else
        {
            isAlive = false;
            audioSource.PlayOneShot(crashSound, crashVolume);
            rb.constraints = RigidbodyConstraints.FreezePositionY;
        }
    }

    public bool IsPlayerAlive()
    {
        return isAlive;
    }

    public void RequestFlap()
    {
        flapRequested = true;
    }

    public bool IsIdle()
    {
        return isIdle;
    }
}
