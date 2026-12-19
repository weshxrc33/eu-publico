// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClothEffectPrivilegeItemController : UIEasyListItemController // TypeDefIndex: 20153
{

	// Fields
	private UIChangeWeaponPrivilegeItemView m_View; // 0xC8
	private uint m_EventID; // 0xD0
	private ClothTriggerEffectPreviewData m_Data; // 0xD8
	private UIModelTailor m_ModelTailor; // 0xE0
	private UIChangeWeaponPreviewMainController m_MainController; // 0xE8
	private uint UNSELECT_LABEL_COLOR; // 0xF0
	private uint SELECT_LABEL_COLOR; // 0xF4
	private bool m_HackNB2; // 0xF8

	// Properties
	private UIChangeWeaponPreviewMainController MainController { get; }

	// Methods

	// RVA: 0x2F6A694 Offset: 0x2F6A694 VA: 0x2F6A694
	private UIChangeWeaponPreviewMainController get_MainController() { }

	// RVA: 0x2F6A820 Offset: 0x2F6A820 VA: 0x2F6A820
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F6A8CC Offset: 0x2F6A8CC VA: 0x2F6A8CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F6AB58 Offset: 0x2F6AB58 VA: 0x2F6AB58 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2F6AED0 Offset: 0x2F6AED0 VA: 0x2F6AED0
	private void RefreshView() { }

	// RVA: 0x2F6ACB4 Offset: 0x2F6ACB4 VA: 0x2F6ACB4
	private void RefreshHackView() { }

	// RVA: 0x2F6B208 Offset: 0x2F6B208 VA: 0x2F6B208 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2F6B2EC Offset: 0x2F6B2EC VA: 0x2F6B2EC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2F6B3D0 Offset: 0x2F6B3D0 VA: 0x2F6B3D0 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x2F6B478 Offset: 0x2F6B478 VA: 0x2F6B478
	public void .ctor() { }

	// RVA: 0x2F6B48C Offset: 0x2F6B48C VA: 0x2F6B48C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F6B494 Offset: 0x2F6B494 VA: 0x2F6B494
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2F6B49C Offset: 0x2F6B49C VA: 0x2F6B49C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x2F6B4A4 Offset: 0x2F6B4A4 VA: 0x2F6B4A4
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
