using UnityEngine;

public class MoveLeft : MonoBehaviour
{

    [SerializeField] private float moveSpeed;

    void Update()
    {
        if (GameManager.Instance.GameIsRunning())
        {
            transform.Translate(Vector3.left * Time.deltaTime * moveSpeed);
        }
    }
}
