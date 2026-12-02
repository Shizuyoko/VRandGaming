using UnityEngine;
using UnityEngine.InputSystem;

public class Crouch : MonoBehaviour
{
    Animator animator;
    bool crouch = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            crouch = !crouch;
            animator.SetBool("Crouch", crouch);
        }
    }
}
