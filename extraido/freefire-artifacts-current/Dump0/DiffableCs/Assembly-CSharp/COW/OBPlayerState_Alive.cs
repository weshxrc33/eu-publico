// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class OBPlayerState_Alive : OBPlayerState_Base // TypeDefIndex: 22895
{

	// Fields
	public Transform ArrowContainer; // 0x18
	public UILabel IndexLabel; // 0x20

	// Properties
	public override EOBPlayerStateType StateType { get; }

	// Methods

	// RVA: 0x3D13618 Offset: 0x3D13618 VA: 0x3D13618
	public void .ctor(Transform arrowContainer, UILabel indexLabel) { }

	// RVA: 0x3D13668 Offset: 0x3D13668 VA: 0x3D13668 Slot: 4
	public override EOBPlayerStateType get_StateType() { }

	// RVA: 0x3D136C8 Offset: 0x3D136C8 VA: 0x3D136C8 Slot: 5
	public override void EnterState(EOBPlayerStateType next_state_type) { }

	// RVA: 0x3D13844 Offset: 0x3D13844 VA: 0x3D13844 Slot: 6
	public override bool ExitState(EOBPlayerStateType next_state_type) { }

	// RVA: 0x3D139BC Offset: 0x3D139BC VA: 0x3D139BC Slot: 7
	public override void IsShowTeamIcon(bool show) { }

	// RVA: 0x3D13B94 Offset: 0x3D13B94 VA: 0x3D13B94
	public EOBPlayerStateType <>iFixBaseProxy_get_StateType() { }

	// RVA: 0x3D13BF0 Offset: 0x3D13BF0 VA: 0x3D13BF0
	public void <>iFixBaseProxy_EnterState(EOBPlayerStateType P0) { }

	// RVA: 0x3D13C54 Offset: 0x3D13C54 VA: 0x3D13C54
	public bool <>iFixBaseProxy_ExitState(EOBPlayerStateType P0) { }

	// RVA: 0x3D13CBC Offset: 0x3D13CBC VA: 0x3D13CBC
	public void <>iFixBaseProxy_IsShowTeamIcon(bool P0) { }
}
