using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Other objects
    [SerializeField] private InputManager inputManager;
    [SerializeField] private GameObject playerModel;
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

    // Components
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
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
            }

            HandleTilt();
        }
        else
        {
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
            if (Quaternion.Angle(playerModel.transform.rotation, tiltUpQuaternion) < tiltUpCompletionAngle)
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
        playerModel.transform.rotation = Quaternion.Lerp(
                playerModel.transform.rotation,
                targetQuaternion,
                tiltSpeed * Time.deltaTime
                );
    }
}
