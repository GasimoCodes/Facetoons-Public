# Procedural Animation using States
FaceToons enables procedural animations through state assets, which can be used both within Timeline and during gameplay to drive real-time procedural animation.

## Using Eye States
To create a procedural animation, you first need an asset containing the animation parameters. You can create this asset through:  
**Create > Gasimo > FaceToons > States > Eyes > [StateTypeName]**.  
Each state type exposes different settings for fine-tuning the procedural animation.

## Using Procedural Animation in Gameplay

The **EyeStateMachineDriver** script enables state-driven procedural eye animations during gameplay. It uses **EyeAnimatorState** assets (normally used in Timeline tracks) to run procedural animations dynamically in real-time gameplay.

![Video of the EyeStateMachineDriver](../../images/EyeStateMachine.mp4)

## Advanced: Creating Custom C# Eye States

To create custom procedural animations, any script inheriting from `EyeAnimatorStateBase` can define unique behaviors. States proceed through three main phases:

1) `OnStateEnter(IEyeController eyeAnimator)`  
   This method triggers upon entering the state. Here, set any static or expensive material properties that don’t change during the state's lifetime (e.g., selecting a different Eye Set).

2) `OnStateUpdate(IEyeController eyeAnimator, Vector3 lookAtPosition)`  
   Called each frame while the state is active, providing live updates to `lookAtPosition`. Avoid texture-swapping here to reduce overhead.

3) `OnStateExit(IEyeController eyeAnimator)`  
   Called when exiting the state or replacing it with a new one.

### Example: Implementing a Custom Eye State

The following example shows a sample implementation responsible for random blinking and slight eye movements to simulate the character examining something.

```csharp
[Serializable]
[CreateAssetMenu(fileName = "EyeAnimatorStateRandom", menuName = "Gasimo/Face Toons/States/Eyes/Random")]
public class EyeAnimatorStateRandom : EyeAnimatorStateBase
{
    // Variable definitions omitted...

    public override void OnStateEnter(IEyeController eyeAnimator)
    {
        blinkTime = Random.Range(minMaxBlinkTime.x, minMaxBlinkTime.y);
        lookTime = 0;
        eyeAnimator.EyeSet = eyeSet;
    }

    public override void OnStateUpdate(IEyeController eyeAnimator, Vector3 lookAtPosition)
    {
        float d = Time.deltaTime;

        if (blinkTime <= 0)
        {
            _ = DoBlink(eyeAnimator);
            blinkTime = UnityEngine.Random.Range(minMaxBlinkTime.x, minMaxBlinkTime.y);
        }

        if (lookTime <= 0)
        {
            DoMoveIris(eyeAnimator, lookAtPosition);
            lookTime = Random.Range(minMaxLookTime.x, minMaxLookTime.y);
        }

        blinkTime -= d;
        lookTime -= d;
    }

    public override void OnStateExit(IEyeController eyeAnimator)
    {
    }

    // Rest of code...
}
