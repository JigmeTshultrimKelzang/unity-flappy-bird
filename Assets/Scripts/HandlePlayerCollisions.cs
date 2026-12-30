using UnityEngine;

public class HandlePlayerCollisions : MonoBehaviour
{
    [SerializeField] private LayerMask triggerLayers;
    [SerializeField] private GameOverManager gameOverManager;

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            gameOverManager.SetGameIsOver(true);
        }
    }
}
