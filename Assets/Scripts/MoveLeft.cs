using UnityEngine;

public class MoveLeft : MonoBehaviour
{

    [SerializeField] private float moveSpeed;
    private GameOverManager gameOverManager;

    private void Start()
    {
        gameOverManager = FindAnyObjectByType<GameOverManager>();
    }

    void Update()
    {
        if (!gameOverManager.GetGameIsOver())
        {
            transform.Translate(Vector3.left * Time.deltaTime * moveSpeed);
        }
    }
}
