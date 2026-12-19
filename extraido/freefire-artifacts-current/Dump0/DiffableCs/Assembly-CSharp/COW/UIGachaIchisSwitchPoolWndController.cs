// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisSwitchPoolWndController : UIPopupWindowController // TypeDefIndex: 17144
{

	// Fields
	private UIGachaIchisSwitchPoolWndView m_View; // 0xF0
	private UIModelIchis m_ModelIchis; // 0xF8
	private UIGachaIchisNormalTableController m_TableCtrl; // 0x100
	private Action m_OnConfirm; // 0x108
	private uint m_ChestId; // 0x110
	private uint m_ChestSubId; // 0x114
	private uint m_JackPot; // 0x118
	private bool m_HasPreviewData; // 0x11C

	// Methods

	// RVA: 0x20E621C Offset: 0x20E621C VA: 0x20E621C
	public static ResourceID GetResourceID() { }

	// RVA: 0x20E62D0 Offset: 0x20E62D0 VA: 0x20E62D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20E68F8 Offset: 0x20E68F8 VA: 0x20E68F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20E696C Offset: 0x20E696C VA: 0x20E696C
	public void SetConfirmCallback(Action callback) { }

	// RVA: 0x20E69DC Offset: 0x20E69DC VA: 0x20E69DC
	public void SetPoolPreviewData(uint chestId, uint chestSubId, uint jackPot) { }

	// RVA: 0x20E6A74 Offset: 0x20E6A74 VA: 0x20E6A74
	private void OnConfirmClick() { }

	// RVA: 0x20E6AFC Offset: 0x20E6AFC VA: 0x20E6AFC
	private void OnCancelClick() { }

	// RVA: 0x20E66A0 Offset: 0x20E66A0 VA: 0x20E66A0
	private void RefreshPoolPreview() { }

	// RVA: 0x20E6B60 Offset: 0x20E6B60 VA: 0x20E6B60
	public void .ctor() { }

	// RVA: 0x20E6B68 Offset: 0x20E6B68 VA: 0x20E6B68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20E6B70 Offset: 0x20E6B70 VA: 0x20E6B70
	public void <>iFixBaseProxy_OnUIDestory() { }
}
