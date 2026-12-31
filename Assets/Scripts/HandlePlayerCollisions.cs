using UnityEngine;

public class HandlePlayerCollisions : MonoBehaviour
{
    [SerializeField] private LayerMask triggerLayers;

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            GameManager.Instance.EndGame();
        }
    }
}
