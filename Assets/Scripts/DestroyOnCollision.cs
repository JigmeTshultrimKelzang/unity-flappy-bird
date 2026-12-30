using UnityEngine;

public class DestroyOnCollision : MonoBehaviour
{

    [SerializeField] private LayerMask triggerLayer;

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
        }
    }

}
