using UnityEngine;

public class HandlePlayerCollisions : MonoBehaviour
{
    [SerializeField] private LayerMask triggerLayers;
    [SerializeField] private LayerMask idleFlapTriggerLayer;
    private PlayerController playerController;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            playerController.SetIsAlive(false);
            GameManager.Instance.EndGame();
        } else if ((idleFlapTriggerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            playerController.RequestFlap();
        }
    }
}
