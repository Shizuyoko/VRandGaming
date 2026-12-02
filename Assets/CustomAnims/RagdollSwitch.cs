using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class RagdollSwitch : MonoBehaviour
{
    Animator animator;
    CharacterController controller;
    ThirdPersonController thirdPerson;
    Rigidbody[] bodies;
    Collider[] colliders;

    void Start()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        thirdPerson = GetComponent<ThirdPersonController>();
        bodies = GetComponentsInChildren<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
        SetRagdoll(false);
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            SetRagdoll(true);
        }
    }

    void SetRagdoll(bool on)
    {
        animator.enabled = !on;
        controller.enabled = !on;
        thirdPerson.enabled = !on;

        foreach (Rigidbody rb in bodies)
        {
            rb.isKinematic = !on;
        }

        foreach (Collider c in colliders)
        {
            if (c != controller)
            {
                c.enabled = on;
            }
        }
    }
}
