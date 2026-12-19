// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2NewBieOfferDetailController : UIMallV2DetailController // TypeDefIndex: 17718
{

	// Fields
	protected UIMallV2NewBieOfferContainerController m_ContainerCtrl; // 0x68
	private List<StarterStoreItemDesc> m_ShowItems; // 0x70

	// Methods

	// RVA: 0x23FA918 Offset: 0x23FA918 VA: 0x23FA918
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23FA9BC Offset: 0x23FA9BC VA: 0x23FA9BC Slot: 4
	public override void Init() { }

	// RVA: 0x23FAA84 Offset: 0x23FAA84 VA: 0x23FAA84 Slot: 15
	public override void Clear() { }

	// RVA: 0x23FAC00 Offset: 0x23FAC00 VA: 0x23FAC00 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x23FAF54 Offset: 0x23FAF54 VA: 0x23FAF54
	public int SortNewBieItem(StarterStoreItemDesc x, StarterStoreItemDesc y) { }

	// RVA: 0x23FB0EC Offset: 0x23FB0EC VA: 0x23FB0EC Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x23FB158 Offset: 0x23FB158 VA: 0x23FB158 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x23FB240 Offset: 0x23FB240 VA: 0x23FB240 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x23FB3BC Offset: 0x23FB3BC VA: 0x23FB3BC Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x23FB454 Offset: 0x23FB454 VA: 0x23FB454 Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x23FB54C Offset: 0x23FB54C VA: 0x23FB54C Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x23FAD94 Offset: 0x23FAD94 VA: 0x23FAD94
	private void RefreshCDNBG() { }

	// RVA: 0x23FB730 Offset: 0x23FB730 VA: 0x23FB730 Slot: 26
	public override void ReloadListViewByFilterAndSort() { }

	// RVA: 0x23FB7A4 Offset: 0x23FB7A4 VA: 0x23FB7A4 Slot: 33
	public override void RefreshMallViewAndSelectItem() { }

	// RVA: 0x23FB800 Offset: 0x23FB800 VA: 0x23FB800 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x23FB888 Offset: 0x23FB888 VA: 0x23FB888 Slot: 14
	protected override UIEasyList GetCurEasyList() { }

	// RVA: 0x23FB8E8 Offset: 0x23FB8E8 VA: 0x23FB8E8 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x23FB94C Offset: 0x23FB94C VA: 0x23FB94C Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x23FB9B0 Offset: 0x23FB9B0 VA: 0x23FB9B0 Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x23FBA18 Offset: 0x23FBA18 VA: 0x23FBA18 Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x23FBA84 Offset: 0x23FBA84 VA: 0x23FBA84 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x23FBAEC Offset: 0x23FBAEC VA: 0x23FBAEC Slot: 22
	internal override void ReloadListBySortType(uint sortType) { }

	// RVA: 0x23FBB50 Offset: 0x23FBB50 VA: 0x23FBB50 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x23FBBB0 Offset: 0x23FBBB0 VA: 0x23FBBB0 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x23FBC10 Offset: 0x23FBC10 VA: 0x23FBC10 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x23FBC78 Offset: 0x23FBC78 VA: 0x23FBC78 Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x23FBDCC Offset: 0x23FBDCC VA: 0x23FBDCC Slot: 21
	internal override void ReloadListByFilterType(uint filterType) { }

	// RVA: 0x23FBE30 Offset: 0x23FBE30 VA: 0x23FBE30 Slot: 23
	internal override void ReloadListByIsDescend(bool isDescend) { }

	// RVA: 0x23FBE94 Offset: 0x23FBE94 VA: 0x23FBE94 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x23FBEF0 Offset: 0x23FBEF0 VA: 0x23FBEF0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x23FBEF8 Offset: 0x23FBEF8 VA: 0x23FBEF8
	public void <>iFixBaseProxy_InitFilterAndSortView() { }

	// RVA: 0x23FBF00 Offset: 0x23FBF00 VA: 0x23FBF00
	public void <>iFixBaseProxy_ReloadListViewByFilterAndSort() { }

	// RVA: 0x23FBF08 Offset: 0x23FBF08 VA: 0x23FBF08
	public void <>iFixBaseProxy_RefreshMallViewAndSelectItem() { }

	// RVA: 0x23FBF10 Offset: 0x23FBF10 VA: 0x23FBF10
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x23FBF18 Offset: 0x23FBF18 VA: 0x23FBF18
	public UIEasyList <>iFixBaseProxy_GetCurEasyList() { }

	// RVA: 0x23FBF20 Offset: 0x23FBF20 VA: 0x23FBF20
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x23FBF28 Offset: 0x23FBF28 VA: 0x23FBF28
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }

	// RVA: 0x23FBF30 Offset: 0x23FBF30 VA: 0x23FBF30
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }

	// RVA: 0x23FBF38 Offset: 0x23FBF38 VA: 0x23FBF38
	public void <>iFixBaseProxy_ReloadListBySortType(uint P0) { }

	// RVA: 0x23FBF40 Offset: 0x23FBF40 VA: 0x23FBF40
	public void <>iFixBaseProxy_ReloadListByFilterType(uint P0) { }

	// RVA: 0x23FBF48 Offset: 0x23FBF48 VA: 0x23FBF48
	public void <>iFixBaseProxy_ReloadListByIsDescend(bool P0) { }
}
