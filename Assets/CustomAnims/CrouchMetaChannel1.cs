using UnityEngine;
using StarterAssets;

public class CrouchMetaChannel : MonoBehaviour
{
    ThirdPersonController controller;

    void Start()
    {
        controller = GetComponent<ThirdPersonController>();
    }
    
    public void Footstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            Debug.Log("Crouch footstep: " + animationEvent.stringParameter);
            if (controller.FootstepAudioClips.Length > 0)
            {
                int index = Random.Range(0, controller.FootstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(controller.FootstepAudioClips[index], transform.position, controller.FootstepAudioVolume);
            }
        }
    }
}
