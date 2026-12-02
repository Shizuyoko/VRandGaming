# VRandGaming

# VR and Gaming Animation Project Report 2026

*Dec 3rd 2026, Evan Browne A00316689*

## Introduction

For this project I created a human model using the MakeHuman program,
and then rigged it with bones for animating the model. I then made a
crouch moving and a crouch idle animation for the character and linked
it into the Unity animator controller, so that the animations can be
seen within a running game demo. I added them to a copy of the Unity
Starter Assets third person controller, so walking, running and jumping
can be used from that animation pack while still being able to use the
original animations I made.

This is what I did for each demo:

**Demo 1:** Created and rigged the character’s bones using MakeHuman
and exported it from MakeHuman in an fbx format to be used in Unity.

![image1](images/image1.png)

**Demo 2:** Imported the model into Unity and set it up with the Unity
animator controller along with the Unity starter assets In order to
give it some basic animation.

![image2](images/image2.png)

**Demo 3:** added several deliverables related to animation of the
character

- **Animation State machine:** a crouching state that is switched on and
  off with a Crouching boolean.

- **Blend trees:** a Crouch Blend tree that mixes the crouch idle and a
  crouch move animations.

- **Meta channels:** footstep animation events on the crouch walk made
  it so that a footstep sound was made at certain points in the crouch
  move animation.

- **Ragdoll:** a script that turns the animation off and the physics on
  for the character when the R key gets pressed.

![image3](images/image3.png)

![image4](images/image4.png)

## Tools Used

I used MakeHuman to make the character, Blender 4.5 to fix the rig and
make the animations, and Unity 6 for the controller and scripts. The
Starter Assets Third Person Controller gave me the base character, the
animator and the footstep sounds, and I used GitHub to store the
project.

**Workflow:** MakeHuman to Blender, Blender to an fbx file, and the fbx
into the Unity animator. I used 30 frames per second in Blender to match
the Starter Assets controller.

## Skeleton Rigging

The skeleton is what lets me animate and move the character in Unity, so
a lot of my Blender work was on the bones. After exporting the model
from MakeHuman, I manually created each bone in Blender. The bones are
linked in parent and child chains, so moving one bone moves everything
below it. I did not add any finger bones so the hands are stuck in a
fixed pose. I named the bones similarly to the Unity asset bones so that
they could be used together properly. I had to change some bone weights
using weight painting in blender a bit as there were problems with how
the character’s model would stretch and pull in Unity, specifically
around the jacket’s shoulders and neck area, as well as how the head
interacted with the neck and shoulders (the areas of influence for bones
in the upper body were too strong/interconnected).

![image5](images/image5.png)

![image6](images/image6.png)

![image7](images/image7.png)

## Making the crouch animations

I made two looping animations in Blender, a Crouch Idle and a Crouch
Move, each as its own action.

**Crouch Idle** is 60 frames long. I posed the crouch in the side view
and keyed it at frame 1. The thighs go forward 50°, the shins fold back
95° and the feet turn 45° so they stay flat. I had to lower the
PelvisCTRL bone so the feet stay on the floor, as before there was a lot
of clipping. The spine leans forward about 25° in total, the head is
levelled, and the arms come forward so the hands rest near the knees.
Frame 60 is a copy of frame 1 so that it loops, and I added a small
chest movement at frame 30 to give the appearance of the character
breathing.

**CrouchMove** is 33 frames long. I copied Crouch Idle at first so it
starts from the same pose, then keyed four poses: left foot forward
(frame 1), legs passing (frame 9), right foot forward (frame 17) and
legs passing again (frame 25). Frame 33 is a copy of frame 1 so that it
makes it a full loop. The arms swing a bit to give the movement a bit
more life. At the passing frames I raised the body a bit and lifted the
swinging foot, so the other foot stays on the floor.

## Exporting to Unity

I exported both animations in one fbx file MarcusCrouchClips.fbx. In
Unity I set the rig to Humanoid and used Copy From Other Avatar with
Marcus's avatar, so the clips share his existing avatar.

At first the crouch put Marcus's feet underground. Unity was using the
hip height from the clip, but I had lowered the body with PelvisCTRL
which is not a Humanoid bone. Setting Root Transform Position (Y) to
Bake Into Pose and Based Upon Feet fixed it.

## Animation State Machine

For the animation state machine I added a crouching state to the Starter
Assets Third Person controller. I duplicated the controller as
MarcusController, so the original stays untouched. It already had Idle
walk run blend as the default state, plus JumpStart, InAir, JumpLand and
Aiming Move which is a leftover from a different animation test I did
before choosing to do a crouching animation.

I added a Crouching bool, a ragdoll trigger and a new state called
Crouch Blend. Two transitions link Idle walk run blend and Crouch Blend.
Has Exit Time is off and the duration is 0.25 seconds, so the change
happens straight away. One fires when Crouching is true and the other
when it is false. A short script called CrouchInput switches Crouching
on and off when I press C.

## Meta Channels

The meta channels were used as animation events. They call a function in
a script at a certain point of an animation, which I used to create
footstep sounds when the model animation hits the ground.

I added two Footstep events to the CrouchMove clip. One is at the start,
where the left foot lands, with the string Left. The other is in the
middle, for the right foot, with the string Right. The function is in a
script called CrouchEvents on the player. It prints which foot landed
and plays a random footstep sound from the controller's own list, so the
crouch walk sounds like the standing walk.

## Transition to Ragdoll

I made it so that when I press R, the Marcus model stops being animated
and falls as a ragdoll in Unity. I made the ragdoll with Unity's Ragdoll
mechanic, using Hips as the pelvis, and the leg, arm, chest and head
bones for the other fields.

After that the character glitched. The wizard leaves the physics
switched on for every bone all the time, so it fought the animation and
the character controller. I wrote a script called RagdollSwitch that
turns all the bone physics off at the start. When R is pressed it turns
off the Animator, the CharacterController and the ThirdPersonController,
then turns the bone physics on.

The camera also stayed behind when the body fell, so the script moves
the camera's follow target to the hips while Marcus is a ragdoll, so
that if he were to fall down a cliff or etc you would be able to follow
him.

## Testing and Problems

| Problem                    | Cause                                   | Fix                                                        |
|----------------------------|-----------------------------------------|------------------------------------------------------------|
| Calves bent sideways       | Straight knees and an extra pelvis bone | Added a knee bend and made the upper legs children of Hips |
| Shoulders high and forward | Collarbone weights too strong           | Moved weight to UpperChest and limited the shoulder range  |
| Feet underground           | Unity used the hip height from the clip | Based Upon Feet                                            |
| Footstep error             | Function name in lowercase              | Renamed it Footstep                                        |
| Ragdoll glitching          | Bone physics always on                  | RagdollSwitch script                                       |
| Camera left behind         | Camera target stayed on the root        | Target follows the hips                                    |

## Conclusion

All four parts work together in one scene. The model walks, runs and
jumps and with my original animations, can also crouch and stands when I
press C, which blends between the crouch idle and crouch walk, plays
footstep sounds from animation events, and can be turned into a ragdoll
by pressing R.

The most useful thing I learned was to find the cause of a problem
before changing things. A few things that looked like animation faults
were really rig faults, like the weighting of the model.

Things that could be better:

- There are no separate clips for standing into a crouch and back, so it
  relies on a short blend.

- The ragdoll is one-way, so I have to restart the Unity scene to stand
  up again.

- The camera does not turn while the Marcus model is a ragdoll.

- Sprinting while crouched is not limited, so the feet slide and the
  model moves too fast if sprinting.

- The head still moves a bit oddly in places.

With more time I would add CrouchEnter and CrouchExit clips, a get-up
animation, and a collider height curve so the character shrinks when
crouched.

**GitHub:** https://github.com/Shizuyoko/IoT-Home-Security-and-Intrustion-Detection-System
