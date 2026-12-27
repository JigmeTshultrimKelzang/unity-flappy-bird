using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;

    private Rigidbody rb;

    [Header("Movement Config")]
    [SerializeField] private float flapForce;
    [SerializeField] private float gravityMultipler;

    private void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
        Physics.gravity *= gravityMultipler;
    }

    private void Update()
    {
        if (inputManager.FlapActionTriggered())
        {
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(Vector3.up * flapForce, ForceMode.Impulse);
        }
    }
}
