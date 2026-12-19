// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnimationStateMonitor : StateMachineBehaviour // TypeDefIndex: 38779
{

	// Fields
	public string AnimIDString; // 0x18
	public float EndCutTime; // 0x20
	public bool AutoTransitionToDefaultState; // 0x24
	protected AnimationID m_AnimID; // 0x28
	protected AnimationSystemComponent m_AnimSystem; // 0x30
	protected float m_LastTime; // 0x38

	// Methods

	// RVA: 0x714C0FC Offset: 0x714C0FC VA: 0x714C0FC Slot: 4
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x714C27C Offset: 0x714C27C VA: 0x714C27C Slot: 5
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex) { }

	// RVA: 0x714C374 Offset: 0x714C374 VA: 0x714C374
	public void .ctor() { }
}
