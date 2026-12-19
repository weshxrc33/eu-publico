// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSceneEditShopChosenPanelController : UIBaseController, IEasyList // TypeDefIndex: 21983
{

	// Fields
	private UIHudSceneEditShopChosenPanelView m_View; // 0xB0
	private EKELKHEEKIF m_ShopManager; // 0xB8
	private List<uint> m_SortedMainTypeList; // 0xC0
	private List<List<uint>> m_SortedSubTypeList; // 0xC8
	private List<UIHudSceneEditItemPanelTabView> m_CachedMainTabViewList; // 0xD0
	private List<UIHudSceneEditItemPanelTabView> m_CachedSubTabViewList; // 0xD8
	private bool m_Inited; // 0xE0
	private uint m_CurrentSelectedModeWithTemplate; // 0xE4

	// Methods

	// RVA: 0x38B1838 Offset: 0x38B1838 VA: 0x38B1838
	public static ResourceID GetResourceID() { }

	// RVA: 0x38B18E4 Offset: 0x38B18E4 VA: 0x38B18E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38B1C60 Offset: 0x38B1C60 VA: 0x38B1C60 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x38B1D3C Offset: 0x38B1D3C VA: 0x38B1D3C
	private void RefreshUI() { }

	// RVA: 0x38B1F24 Offset: 0x38B1F24 VA: 0x38B1F24
	private void CalModeRelatedItem() { }

	// RVA: 0x38B2454 Offset: 0x38B2454 VA: 0x38B2454
	private void RefreshItemUI() { }

	// RVA: 0x38B285C Offset: 0x38B285C VA: 0x38B285C
	private void OnSelectMainTab(UIToggleButton button) { }

	// RVA: 0x38B2E0C Offset: 0x38B2E0C VA: 0x38B2E0C
	private void OnSelectSubTab(UIToggleButton button) { }

	// RVA: 0x38B2FD4 Offset: 0x38B2FD4 VA: 0x38B2FD4 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x38B30B4 Offset: 0x38B30B4 VA: 0x38B30B4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x38B3124 Offset: 0x38B3124 VA: 0x38B3124
	public void .ctor() { }

	// RVA: 0x38B32A8 Offset: 0x38B32A8 VA: 0x38B32A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38B32B0 Offset: 0x38B32B0 VA: 0x38B32B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 21982
{

	// Fields
	public uint optionId; // 0x10

	// Methods

	// RVA: 0x38B2E04 Offset: 0x38B2E04 VA: 0x38B2E04
	public void .ctor() { }

	// RVA: 0x38B32B8 Offset: 0x38B32B8 VA: 0x38B32B8
	internal bool <OnSelectMainTab>b__0(uint e) { }
}
