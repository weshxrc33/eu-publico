// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAntiAddictionBRBindRequestWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 19732
{

	// Fields
	private UIAntiAddictionBRBindRequestWndView m_View; // 0xF0
	private UIModelAntiAddiction m_AntiAddictionModel; // 0xF8

	// Methods

	// RVA: 0x2D16208 Offset: 0x2D16208 VA: 0x2D16208
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D162BC Offset: 0x2D162BC VA: 0x2D162BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D165B4 Offset: 0x2D165B4 VA: 0x2D165B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D16618 Offset: 0x2D16618 VA: 0x2D16618 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D166F8 Offset: 0x2D166F8 VA: 0x2D166F8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D16768 Offset: 0x2D16768 VA: 0x2D16768
	public void RefreshRequestList() { }

	// RVA: 0x2D1691C Offset: 0x2D1691C VA: 0x2D1691C Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D16A60 Offset: 0x2D16A60 VA: 0x2D16A60 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D16AD8 Offset: 0x2D16AD8 VA: 0x2D16AD8
	public void .ctor() { }

	// RVA: 0x2D16AE0 Offset: 0x2D16AE0 VA: 0x2D16AE0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D16AE8 Offset: 0x2D16AE8 VA: 0x2D16AE8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
