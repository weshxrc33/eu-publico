// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2ShoppingMallDetailController : UIMallV2DetailController // TypeDefIndex: 17734
{

	// Fields
	protected UIMallV2ShoppingMallContainerController m_containerCtrl; // 0x68
	private UIModelShoppingMall m_ModelShoppingMall; // 0x70
	private List<ShoppingMallScreenDesc> m_ShowItems; // 0x78
	private ShoppingMallScreenDesc m_TopShowItem; // 0x80

	// Methods

	// RVA: 0x241146C Offset: 0x241146C VA: 0x241146C
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x2411510 Offset: 0x2411510 VA: 0x2411510 Slot: 4
	public override void Init() { }

	// RVA: 0x241163C Offset: 0x241163C VA: 0x241163C Slot: 15
	public override void Clear() { }

	// RVA: 0x2411728 Offset: 0x2411728 VA: 0x2411728 Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x2411884 Offset: 0x2411884 VA: 0x2411884 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x2411A28 Offset: 0x2411A28 VA: 0x2411A28 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x2411A94 Offset: 0x2411A94 VA: 0x2411A94 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x2411B9C Offset: 0x2411B9C VA: 0x2411B9C Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x2411CC8 Offset: 0x2411CC8 VA: 0x2411CC8 Slot: 16
	public override void SelectMallItem(uint selectIndexID, uint selectedItemId) { }

	// RVA: 0x2411EF0 Offset: 0x2411EF0 VA: 0x2411EF0 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x2411FE0 Offset: 0x2411FE0 VA: 0x2411FE0 Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x2412078 Offset: 0x2412078 VA: 0x2412078 Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x2412170 Offset: 0x2412170 VA: 0x2412170 Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x2412354 Offset: 0x2412354 VA: 0x2412354 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x24123B0 Offset: 0x24123B0 VA: 0x24123B0 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x2412418 Offset: 0x2412418 VA: 0x2412418 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x2412478 Offset: 0x2412478 VA: 0x2412478 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x24124D8 Offset: 0x24124D8 VA: 0x24124D8 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x2412534 Offset: 0x2412534 VA: 0x2412534
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x241253C Offset: 0x241253C VA: 0x241253C
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x2412544 Offset: 0x2412544 VA: 0x2412544
	public void <>iFixBaseProxy_InitFilterAndSortView() { }
}
