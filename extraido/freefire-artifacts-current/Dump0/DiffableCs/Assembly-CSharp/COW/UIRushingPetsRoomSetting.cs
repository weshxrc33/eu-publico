// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRushingPetsRoomSetting : MonoBehaviour // TypeDefIndex: 18501
{

	// Fields
	public UILabel Title; // 0x20
	public UIToggle Toggle; // 0x28
	private Action<FLGLBEFKAIG, uint> m_ToggeleCB; // 0x30
	private FLGLBEFKAIG paramType; // 0x38

	// Methods

	// RVA: 0x27BE510 Offset: 0x27BE510 VA: 0x27BE510
	public void Init() { }

	// RVA: 0x27BE60C Offset: 0x27BE60C VA: 0x27BE60C
	public void SetCallBack(Action<FLGLBEFKAIG, uint> toggleCB) { }

	// RVA: 0x27C20B4 Offset: 0x27C20B4 VA: 0x27C20B4
	private void OnToggleChanged() { }

	// RVA: 0x27BE67C Offset: 0x27BE67C VA: 0x27BE67C
	public void InitInfo(FLGLBEFKAIG curType, string key, bool toggle) { }

	// RVA: 0x27C214C Offset: 0x27C214C VA: 0x27C214C
	public void .ctor() { }
}
