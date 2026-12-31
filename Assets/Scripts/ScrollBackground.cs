using UnityEngine;

public class ScrollBackground : MonoBehaviour
{

    [SerializeField] private float scrollSpeed = 1;
    [SerializeField] private PlayerController playerController;
    private MeshRenderer meshRenderer;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        if (GameManager.Instance.GameIsRunning() || playerController.IsIdle())
        {
            float xOffset = (Time.deltaTime * scrollSpeed);
            Vector2 newOffset = new Vector2(meshRenderer.material.mainTextureOffset.x + xOffset, meshRenderer.material.mainTextureOffset.y);
            meshRenderer.material.mainTextureOffset = newOffset;
        }
    }
}
