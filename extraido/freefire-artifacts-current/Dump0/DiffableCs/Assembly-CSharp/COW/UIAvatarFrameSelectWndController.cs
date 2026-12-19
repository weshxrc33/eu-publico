// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAvatarFrameSelectWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 19749
{

	// Fields
	private UIAvatarFrameSelectWndView m_View; // 0xF0
	private Action m_CloseCallback; // 0xF8
	private UIClickMask m_ClickMask; // 0x100
	private UIModelCollection m_ModelCollection; // 0x108
	private int m_DataCount; // 0x110

	// Methods

	// RVA: 0x2D260F0 Offset: 0x2D260F0 VA: 0x2D260F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D261A4 Offset: 0x2D261A4 VA: 0x2D261A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D263D4 Offset: 0x2D263D4 VA: 0x2D263D4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2D25B44 Offset: 0x2D25B44 VA: 0x2D25B44
	public int GetDataCount() { }

	// RVA: 0x2D26920 Offset: 0x2D26920 VA: 0x2D26920
	public void SetCloseCallback(Action callback) { }

	// RVA: 0x2D26990 Offset: 0x2D26990 VA: 0x2D26990 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D26A18 Offset: 0x2D26A18 VA: 0x2D26A18 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D26AF8 Offset: 0x2D26AF8 VA: 0x2D26AF8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D26B68 Offset: 0x2D26B68 VA: 0x2D26B68
	public void .ctor() { }

	// RVA: 0x2D26B70 Offset: 0x2D26B70 VA: 0x2D26B70
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D26B78 Offset: 0x2D26B78 VA: 0x2D26B78
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2D26B80 Offset: 0x2D26B80 VA: 0x2D26B80
	public void <>iFixBaseProxy_OnUIDestory() { }
}
