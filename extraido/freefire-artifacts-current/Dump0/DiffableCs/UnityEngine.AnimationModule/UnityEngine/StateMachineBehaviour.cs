// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine
[RequiredByNativeCode]
public abstract class StateMachineBehaviour : ScriptableObject // TypeDefIndex: 43786
{

	// Methods

	// RVA: 0x8D191DC Offset: 0x8D191DC VA: 0x8D191DC Slot: 4
	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x8D191E0 Offset: 0x8D191E0 VA: 0x8D191E0 Slot: 5
	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x8D191E4 Offset: 0x8D191E4 VA: 0x8D191E4 Slot: 6
	public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x8D191E8 Offset: 0x8D191E8 VA: 0x8D191E8 Slot: 7
	public virtual void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x8D191EC Offset: 0x8D191EC VA: 0x8D191EC Slot: 8
	public virtual void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x8D191F0 Offset: 0x8D191F0 VA: 0x8D191F0 Slot: 9
	public virtual void OnStateMachineEnter(Animator animator, int stateMachinePathHash) { }

	// RVA: 0x8D191F4 Offset: 0x8D191F4 VA: 0x8D191F4 Slot: 10
	public virtual void OnStateMachineExit(Animator animator, int stateMachinePathHash) { }

	// RVA: 0x8D191F8 Offset: 0x8D191F8 VA: 0x8D191F8 Slot: 11
	public virtual void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D191FC Offset: 0x8D191FC VA: 0x8D191FC Slot: 12
	public virtual void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D19200 Offset: 0x8D19200 VA: 0x8D19200 Slot: 13
	public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D19204 Offset: 0x8D19204 VA: 0x8D19204 Slot: 14
	public virtual void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D19208 Offset: 0x8D19208 VA: 0x8D19208 Slot: 15
	public virtual void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D1920C Offset: 0x8D1920C VA: 0x8D1920C Slot: 16
	public virtual void OnStateMachineEnter(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D19210 Offset: 0x8D19210 VA: 0x8D19210 Slot: 17
	public virtual void OnStateMachineExit(Animator animator, int stateMachinePathHash, AnimatorControllerPlayable controller) { }

	// RVA: 0x8D19214 Offset: 0x8D19214 VA: 0x8D19214
	protected void .ctor() { }
}
