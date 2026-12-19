// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIChangeWeaponPrivilegeItemController : UIEasyListItemController // TypeDefIndex: 19962
{

	// Fields
	private UIChangeWeaponPrivilegeItemView m_View; // 0xC8
	private int m_FeatureID; // 0xD0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xD8
	private UIChangeWeaponPreviewMainController m_MainController; // 0xE0
	private uint UNSELECT_LABEL_COLOR; // 0xE8
	private uint SELECT_LABEL_COLOR; // 0xEC
	private string m_NewTagKey; // 0xF0
	private int m_NewTagKeyValue; // 0xF8

	// Properties
	private UIChangeWeaponPreviewMainController MainController { get; }

	// Methods

	// RVA: 0x2E78B54 Offset: 0x2E78B54 VA: 0x2E78B54
	private UIChangeWeaponPreviewMainController get_MainController() { }

	// RVA: 0x2E78CE0 Offset: 0x2E78CE0 VA: 0x2E78CE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E78D8C Offset: 0x2E78D8C VA: 0x2E78D8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E79018 Offset: 0x2E79018 VA: 0x2E79018 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E7907C Offset: 0x2E7907C VA: 0x2E7907C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2E79450 Offset: 0x2E79450 VA: 0x2E79450
	private void RefreshViewForWeapon() { }

	// RVA: 0x2E795F4 Offset: 0x2E795F4 VA: 0x2E795F4
	private void RefreshViewForFinalShot() { }

	// RVA: 0x2E797B0 Offset: 0x2E797B0 VA: 0x2E797B0
	private void RefreshViewForFlight() { }

	// RVA: 0x2E79914 Offset: 0x2E79914 VA: 0x2E79914 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2E79AE8 Offset: 0x2E79AE8 VA: 0x2E79AE8 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2E79BCC Offset: 0x2E79BCC VA: 0x2E79BCC Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x2E79CD0 Offset: 0x2E79CD0 VA: 0x2E79CD0
	public void .ctor() { }

	// RVA: 0x2E79D48 Offset: 0x2E79D48 VA: 0x2E79D48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E79D50 Offset: 0x2E79D50 VA: 0x2E79D50
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2E79D58 Offset: 0x2E79D58 VA: 0x2E79D58
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2E79D60 Offset: 0x2E79D60 VA: 0x2E79D60
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x2E79D68 Offset: 0x2E79D68 VA: 0x2E79D68
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
