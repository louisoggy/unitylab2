using UnityEngine;

public class Player : MonoBehaviour
{
    private PlayerActions actions;
    
    [SerializeField]
    private Animator animator;
    private void Stand()
    {
        animator.SetBool("Stand", true);
        animator.SetBool("Fight", false);
    }

    private void Fight()
    {
        animator.SetBool("Stand", false);
        animator.SetBool("Fight", true);
    }

    private void OnEnable()
    {
        actions.Enable();
    }

    private void OnDisable()
    {
        actions.Disable();
    }

    void Awake()
    {
        actions = new PlayerActions();

        actions.controls.Stand.performed += cxt => Stand();
        actions.controls.Fight.performed += cxt => Fight();
    }
}