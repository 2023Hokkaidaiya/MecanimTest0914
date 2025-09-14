using UnityEngine;
using UnityEngine.InputSystem; // êV Input System óp

public class UnityChanController : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // êVInputSystem
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            animator.SetTrigger("jumpTrigger");
        }
    }
}
