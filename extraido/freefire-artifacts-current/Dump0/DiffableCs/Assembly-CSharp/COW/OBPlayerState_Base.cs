// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class OBPlayerState_Base // TypeDefIndex: 22894
{

	// Fields
	public bool m_IsShowTeamIcon; // 0x10

	// Properties
	public virtual EOBPlayerStateType StateType { get; }

	// Methods

	// RVA: 0x3D13480 Offset: 0x3D13480 VA: 0x3D13480 Slot: 4
	public virtual EOBPlayerStateType get_StateType() { }

	// RVA: 0x3D134DC Offset: 0x3D134DC VA: 0x3D134DC Slot: 5
	public virtual void EnterState(EOBPlayerStateType next_state_type) { }

	// RVA: 0x3D13540 Offset: 0x3D13540 VA: 0x3D13540 Slot: 6
	public virtual bool ExitState(EOBPlayerStateType next_state_type) { }

	// RVA: 0x3D135A8 Offset: 0x3D135A8 VA: 0x3D135A8
	public void .ctor() { }

	// RVA: 0x3D135B0 Offset: 0x3D135B0 VA: 0x3D135B0 Slot: 7
	public virtual void IsShowTeamIcon(bool show) { }
}
