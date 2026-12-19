// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisWeaponStoreController : UIBaseController, IEasyList // TypeDefIndex: 18000
{

	// Fields
	private UIHudMetropolisWeaponStoreView m_View; // 0xB0
	private bool m_SelectCollect; // 0xB8
	private int m_SelectWeaponType; // 0xBC
	private FMetroWeaponData m_SelectData; // 0xC0
	private UIHudMetropolisWeaponStoreController.EActionType m_ActionType; // 0xC8
	private UIHudMetropolisWeaponStoreController.EActionType m_LevelupType; // 0xCC
	private UIModelMetropolis m_ModelMetropolis; // 0xD0
	private List<UIHudMetropolisStoreTabItem> m_TabList; // 0xD8
	private UIHudMetropolisStoreTabItem m_CollectTab; // 0xE0

	// Methods

	// RVA: 0x2547158 Offset: 0x2547158 VA: 0x2547158
	public static ResourceID GetResourceID() { }

	// RVA: 0x2547204 Offset: 0x2547204 VA: 0x2547204 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2547E90 Offset: 0x2547E90 VA: 0x2547E90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2547CA0 Offset: 0x2547CA0 VA: 0x2547CA0
	private void RefreshClickTab() { }

	// RVA: 0x2548118 Offset: 0x2548118 VA: 0x2548118 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x25481F8 Offset: 0x25481F8 VA: 0x25481F8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2542808 Offset: 0x2542808 VA: 0x2542808
	public void OnClickTab(bool collect, int weaponType) { }

	// RVA: 0x2548BE8 Offset: 0x2548BE8 VA: 0x2548BE8
	private void OnClickCloseBtn() { }

	// RVA: 0x2548C5C Offset: 0x2548C5C VA: 0x2548C5C
	private void OnClickActionBtn() { }

	// RVA: 0x25490C0 Offset: 0x25490C0 VA: 0x25490C0
	private void OnClickLevelBtn() { }

	// RVA: 0x2547DC4 Offset: 0x2547DC4 VA: 0x2547DC4
	private void OnCurCoinChanged(int data) { }

	// RVA: 0x254937C Offset: 0x254937C VA: 0x254937C
	private void OnUpdateStore(int itemType) { }

	// RVA: 0x25493F8 Offset: 0x25493F8 VA: 0x25493F8
	private void OnLocalPlayerFactionChange(int value) { }

	// RVA: 0x2549468 Offset: 0x2549468 VA: 0x2549468
	private void OnSelectWeapon(UiMetropolisSelectWeaponContext data) { }

	// RVA: 0x25495AC Offset: 0x25495AC VA: 0x25495AC
	private void OnCollectWeapon(FMetroItemData data) { }

	// RVA: 0x2548268 Offset: 0x2548268 VA: 0x2548268
	private void RefreshItemList() { }

	// RVA: 0x2547870 Offset: 0x2547870 VA: 0x2547870
	private void RefreshTabInfo() { }

	// RVA: 0x25487D4 Offset: 0x25487D4 VA: 0x25487D4
	private void RefreshActionType() { }

	// RVA: 0x2547F30 Offset: 0x2547F30 VA: 0x2547F30
	private void RefreshCollectTabVisiable() { }

	// RVA: 0x25496EC Offset: 0x25496EC VA: 0x25496EC
	private int SortWeaponList(FMetroWeaponData weapon1, FMetroWeaponData weapon2) { }

	// RVA: 0x2549874 Offset: 0x2549874 VA: 0x2549874
	public void .ctor() { }

	// RVA: 0x2549934 Offset: 0x2549934 VA: 0x2549934
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x254993C Offset: 0x254993C VA: 0x254993C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EActionType // TypeDefIndex: 17999
{

	// Fields
	public int value__; // 0x0
	public const UIHudMetropolisWeaponStoreController.EActionType Select = 0;
	public const UIHudMetropolisWeaponStoreController.EActionType NotEnough = 1;
	public const UIHudMetropolisWeaponStoreController.EActionType Unlock = 2;
	public const UIHudMetropolisWeaponStoreController.EActionType Obtain = 3;
}
