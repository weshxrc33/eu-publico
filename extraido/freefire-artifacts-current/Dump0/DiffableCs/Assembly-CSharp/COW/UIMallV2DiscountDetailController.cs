// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2DiscountDetailController : UIMallV2DetailController // TypeDefIndex: 17690
{

	// Fields
	protected UIMallV2DiscountContainerController m_containerCtrl; // 0x68
	private List<DiscountStoreDesc> m_ShowItems; // 0x70
	private List<DiscountStoreDesc> m_FreeItems; // 0x78

	// Methods

	// RVA: 0x23D638C Offset: 0x23D638C VA: 0x23D638C
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23D6454 Offset: 0x23D6454 VA: 0x23D6454 Slot: 4
	public override void Init() { }

	// RVA: 0x23D651C Offset: 0x23D651C VA: 0x23D651C Slot: 15
	public override void Clear() { }

	// RVA: 0x23D6608 Offset: 0x23D6608 VA: 0x23D6608 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x23D6774 Offset: 0x23D6774 VA: 0x23D6774
	public int SortDiscountItem(DiscountStoreDesc x, DiscountStoreDesc y) { }

	// RVA: 0x23D6A54 Offset: 0x23D6A54 VA: 0x23D6A54 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x23D6AC0 Offset: 0x23D6AC0 VA: 0x23D6AC0 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x23D6F3C Offset: 0x23D6F3C VA: 0x23D6F3C Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x23D704C Offset: 0x23D704C VA: 0x23D704C Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x23D70E4 Offset: 0x23D70E4 VA: 0x23D70E4 Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x23D71DC Offset: 0x23D71DC VA: 0x23D71DC Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x23D73C0 Offset: 0x23D73C0 VA: 0x23D73C0 Slot: 26
	public override void ReloadListViewByFilterAndSort() { }

	// RVA: 0x23D7434 Offset: 0x23D7434 VA: 0x23D7434 Slot: 33
	public override void RefreshMallViewAndSelectItem() { }

	// RVA: 0x23D7550 Offset: 0x23D7550 VA: 0x23D7550 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x23D7AD0 Offset: 0x23D7AD0 VA: 0x23D7AD0 Slot: 14
	protected override UIEasyList GetCurEasyList() { }

	// RVA: 0x23D7B30 Offset: 0x23D7B30 VA: 0x23D7B30 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x23D7BFC Offset: 0x23D7BFC VA: 0x23D7BFC Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x23D7D40 Offset: 0x23D7D40 VA: 0x23D7D40 Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x23D7DA8 Offset: 0x23D7DA8 VA: 0x23D7DA8 Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x23D7E14 Offset: 0x23D7E14 VA: 0x23D7E14 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x23D7E7C Offset: 0x23D7E7C VA: 0x23D7E7C Slot: 22
	internal override void ReloadListBySortType(uint sortType) { }

	// RVA: 0x23D7EE0 Offset: 0x23D7EE0 VA: 0x23D7EE0 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x23D7F40 Offset: 0x23D7F40 VA: 0x23D7F40 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x23D7FA0 Offset: 0x23D7FA0 VA: 0x23D7FA0 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x23D8008 Offset: 0x23D8008 VA: 0x23D8008 Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x23D8164 Offset: 0x23D8164 VA: 0x23D8164 Slot: 21
	internal override void ReloadListByFilterType(uint filterType) { }

	// RVA: 0x23D81C8 Offset: 0x23D81C8 VA: 0x23D81C8 Slot: 23
	internal override void ReloadListByIsDescend(bool isDescend) { }

	// RVA: 0x23D822C Offset: 0x23D822C VA: 0x23D822C Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x23D8288 Offset: 0x23D8288 VA: 0x23D8288
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x23D8290 Offset: 0x23D8290 VA: 0x23D8290
	public void <>iFixBaseProxy_InitFilterAndSortView() { }

	// RVA: 0x23D8298 Offset: 0x23D8298 VA: 0x23D8298
	public void <>iFixBaseProxy_ReloadListViewByFilterAndSort() { }

	// RVA: 0x23D82A0 Offset: 0x23D82A0 VA: 0x23D82A0
	public void <>iFixBaseProxy_RefreshMallViewAndSelectItem() { }

	// RVA: 0x23D82A8 Offset: 0x23D82A8 VA: 0x23D82A8
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x23D82B0 Offset: 0x23D82B0 VA: 0x23D82B0
	public UIEasyList <>iFixBaseProxy_GetCurEasyList() { }

	// RVA: 0x23D82B8 Offset: 0x23D82B8 VA: 0x23D82B8
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x23D82C0 Offset: 0x23D82C0 VA: 0x23D82C0
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }

	// RVA: 0x23D82C8 Offset: 0x23D82C8 VA: 0x23D82C8
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }

	// RVA: 0x23D82D0 Offset: 0x23D82D0 VA: 0x23D82D0
	public void <>iFixBaseProxy_ReloadListBySortType(uint P0) { }

	// RVA: 0x23D82D8 Offset: 0x23D82D8 VA: 0x23D82D8
	public void <>iFixBaseProxy_ReloadListByFilterType(uint P0) { }

	// RVA: 0x23D82E0 Offset: 0x23D82E0 VA: 0x23D82E0
	public void <>iFixBaseProxy_ReloadListByIsDescend(bool P0) { }
}
