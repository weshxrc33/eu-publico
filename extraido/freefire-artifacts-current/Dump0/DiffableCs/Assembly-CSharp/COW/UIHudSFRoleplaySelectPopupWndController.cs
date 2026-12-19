// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSFRoleplaySelectPopupWndController : UIPopupWindowController // TypeDefIndex: 19152
{

	// Fields
	private UIHudSFRoleplaySelectPopupWndView m_View; // 0xF0
	private UIClickMask m_ClickMask; // 0xF8
	private Action m_ClickMaskTriggerHandler; // 0x100
	private readonly List<UIHudSFRoleplaySelectItemController> m_ItemCtrls; // 0x108
	private readonly List<UIHudSFRoleCabinRoleInfoItem> m_CabinItemCtrls; // 0x110

	// Methods

	// RVA: 0x2A5DBF8 Offset: 0x2A5DBF8 VA: 0x2A5DBF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A5DCAC Offset: 0x2A5DCAC VA: 0x2A5DCAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A5DF30 Offset: 0x2A5DF30 VA: 0x2A5DF30 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2A5E05C Offset: 0x2A5E05C VA: 0x2A5E05C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2A5E12C Offset: 0x2A5E12C VA: 0x2A5E12C
	private void SetupClickMask() { }

	// RVA: 0x2A5DFE0 Offset: 0x2A5DFE0 VA: 0x2A5DFE0
	private void TryDestroyClickMask() { }

	// RVA: 0x2A5E240 Offset: 0x2A5E240 VA: 0x2A5E240
	private void OnClickMaskTriggered() { }

	// RVA: 0x2A5E390 Offset: 0x2A5E390 VA: 0x2A5E390
	public void SetViewData() { }

	// RVA: 0x2A5E82C Offset: 0x2A5E82C VA: 0x2A5E82C
	public void SetCabinViewData() { }

	// RVA: 0x2A5ECCC Offset: 0x2A5ECCC VA: 0x2A5ECCC
	public void .ctor() { }

	// RVA: 0x2A5EDB4 Offset: 0x2A5EDB4 VA: 0x2A5EDB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A5EDBC Offset: 0x2A5EDBC VA: 0x2A5EDBC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2A5EDC4 Offset: 0x2A5EDC4 VA: 0x2A5EDC4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
