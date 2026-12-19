// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewKeyActionItemController : UIBaseController // TypeDefIndex: 22827
{

	// Fields
	private UINewKeyActionItemView m_View; // 0xB0
	public bool EnableModify; // 0xB8
	public string ActionName; // 0xC0
	public string KeyName; // 0xC8
	public KeyCode KeyCodeOnUI; // 0xD0
	public UIButton KeyCodeButton; // 0xD8
	public int ItemKeyActionType; // 0xE0

	// Methods

	// RVA: 0x3CBB82C Offset: 0x3CBB82C VA: 0x3CBB82C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CBB8D8 Offset: 0x3CBB8D8 VA: 0x3CBB8D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CBBB78 Offset: 0x3CBBB78 VA: 0x3CBBB78 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3CBB180 Offset: 0x3CBB180 VA: 0x3CBB180
	public void SetViewData(KeyActionSettingData setData) { }

	// RVA: 0x3CBBE0C Offset: 0x3CBBE0C VA: 0x3CBBE0C
	public void SetSelectState(bool hasSelected) { }

	// RVA: 0x3CBBBDC Offset: 0x3CBBBDC VA: 0x3CBBBDC
	public void SetKeyCode(KeyCode keyCode) { }

	// RVA: 0x3CBBE88 Offset: 0x3CBBE88 VA: 0x3CBBE88
	public void .ctor() { }

	// RVA: 0x3CBBF20 Offset: 0x3CBBF20 VA: 0x3CBBF20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CBBF28 Offset: 0x3CBBF28 VA: 0x3CBBF28
	public void <>iFixBaseProxy_OnUIDestory() { }
}
