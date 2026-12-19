// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewKeyActionContentController : UIBaseController // TypeDefIndex: 22826
{

	// Fields
	private UINewKeyActionContentView m_View; // 0xB0
	public List<UINewKeyActionItemController> ItemCtrList; // 0xB8

	// Methods

	// RVA: 0x3CBAC58 Offset: 0x3CBAC58 VA: 0x3CBAC58
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CBAD04 Offset: 0x3CBAD04 VA: 0x3CBAD04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CBAF80 Offset: 0x3CBAF80 VA: 0x3CBAF80 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3CBAFE4 Offset: 0x3CBAFE4 VA: 0x3CBAFE4
	public UINewKeyActionItemController CreateKeyActionItem(KeyActionSettingData setData) { }

	// RVA: 0x3CBB2C0 Offset: 0x3CBB2C0 VA: 0x3CBB2C0
	public void RefreshWidget() { }

	// RVA: 0x3CBB358 Offset: 0x3CBB358 VA: 0x3CBB358
	public void SetTitle(int type) { }

	// RVA: 0x3CBB4F8 Offset: 0x3CBB4F8 VA: 0x3CBB4F8
	public bool ExistConflictKeyCode(KeyCode keyCode, string actionName, ref string conflictName) { }

	// RVA: 0x3CBB764 Offset: 0x3CBB764 VA: 0x3CBB764
	public void .ctor() { }

	// RVA: 0x3CBB81C Offset: 0x3CBB81C VA: 0x3CBB81C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CBB824 Offset: 0x3CBB824 VA: 0x3CBB824
	public void <>iFixBaseProxy_OnUIDestory() { }
}
