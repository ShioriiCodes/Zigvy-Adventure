using UnityEngine;

/// <summary>
/// Minimal State Machine Behaviour that compiles. Use as base for custom animator state behaviours
/// or leave empty. Fix any project compile errors so Unity allows adding State Machine Behaviours.
/// </summary>
public class AnimatorStateBehaviourBase : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }
}
