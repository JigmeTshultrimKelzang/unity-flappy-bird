using System.Runtime.CompilerServices;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class HandleGUIVisuals : MonoBehaviour
{
    // Animations
    [SerializeField] private string GAME_IS_RUNNING_BOOL = "GameIsRunning";
    private Animator animator;

    // Buttons
    [SerializeField] private GameObject textParent;
    [SerializeField] private string retryText;
    private TextMeshProUGUI textMeshPro;

    private void Start()
    {
        animator = GetComponent<Animator>();
        textMeshPro = textParent.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Update()
    {
        animator.SetBool(GAME_IS_RUNNING_BOOL, GameManager.Instance.GameIsRunning());
        if (GameManager.Instance.GetTries() > 0)
        {
            textMeshPro.SetText(retryText);
        }
    }


}
