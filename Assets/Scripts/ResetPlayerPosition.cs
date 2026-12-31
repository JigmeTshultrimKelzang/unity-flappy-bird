using UnityEngine;

public class ResetPlayerPosition : MonoBehaviour
{
    private PlayerController playerController;

    void Start()
    {
        playerController =  gameObject.GetComponent<PlayerController>();
        GameManager.Instance.OnGameStarted += Instance_OnGameStarted;
    }

    private void Instance_OnGameStarted(object sender, System.EventArgs e)
    {
        if (!playerController.IsPlayerAlive())
        {
            playerController.SetIsAlive(true);
            gameObject.transform.position = Vector3.zero;
            gameObject.transform.rotation = Quaternion.Euler(Vector3.zero);
        }
    }
}
