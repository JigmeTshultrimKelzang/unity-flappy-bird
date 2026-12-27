using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] private InputAction flapAction;

    private void OnEnable()
    {
        flapAction.Enable();
    }

    public bool FlapActionTriggered()
    {
        return flapAction.triggered;
    }
}
