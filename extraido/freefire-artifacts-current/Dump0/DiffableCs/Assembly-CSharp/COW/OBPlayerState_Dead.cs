// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class OBPlayerState_Dead : OBPlayerState_Base // TypeDefIndex: 22897
{

	// Fields
	public UISprite DeadIcon; // 0x18
	public UIWidget TeamIconGo; // 0x20

	// Properties
	public override EOBPlayerStateType StateType { get; }

	// Methods

	// RVA: 0x3D140EC Offset: 0x3D140EC VA: 0x3D140EC
	public void .ctor(UISprite deadIcon, UIWidget teamIconGo) { }

	// RVA: 0x3D1413C Offset: 0x3D1413C VA: 0x3D1413C Slot: 4
	public override EOBPlayerStateType get_StateType() { }

	// RVA: 0x3D1419C Offset: 0x3D1419C VA: 0x3D1419C Slot: 5
	public override void EnterState(EOBPlayerStateType next_state_type) { }

	// RVA: 0x3D14308 Offset: 0x3D14308 VA: 0x3D14308 Slot: 6
	public override bool ExitState(EOBPlayerStateType next_state) { }

	// RVA: 0x3D14420 Offset: 0x3D14420 VA: 0x3D14420
	public EOBPlayerStateType <>iFixBaseProxy_get_StateType() { }

	// RVA: 0x3D1447C Offset: 0x3D1447C VA: 0x3D1447C
	public void <>iFixBaseProxy_EnterState(EOBPlayerStateType P0) { }

	// RVA: 0x3D144E0 Offset: 0x3D144E0 VA: 0x3D144E0
	public bool <>iFixBaseProxy_ExitState(EOBPlayerStateType P0) { }
}
