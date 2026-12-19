// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2GiftWishListDetailController : UIMallV2DetailController // TypeDefIndex: 17711
{

	// Fields
	private List<GiftItem> m_ShowItems; // 0x68
	private UIEasyList m_CurrentItemEasyList; // 0x70

	// Methods

	// RVA: 0x23F2A80 Offset: 0x23F2A80 VA: 0x23F2A80
	public void SetShowItems(List<GiftItem> wishListGiftItems) { }

	// RVA: 0x23F2B68 Offset: 0x23F2B68 VA: 0x23F2B68
	private void RefreshListView() { }

	// RVA: 0x23F2BF8 Offset: 0x23F2BF8 VA: 0x23F2BF8
	private int StoreItemOwnedSort(GiftItem x, GiftItem y) { }

	// RVA: 0x23F2D2C Offset: 0x23F2D2C VA: 0x23F2D2C
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23F2DD0 Offset: 0x23F2DD0 VA: 0x23F2DD0 Slot: 4
	public override void Init() { }

	// RVA: 0x23F2E98 Offset: 0x23F2E98 VA: 0x23F2E98 Slot: 15
	public override void Clear() { }

	// RVA: 0x23F2F74 Offset: 0x23F2F74 VA: 0x23F2F74 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x23F3128 Offset: 0x23F3128 VA: 0x23F3128 Slot: 14
	protected override UIEasyList GetCurEasyList() { }

	// RVA: 0x23F3218 Offset: 0x23F3218 VA: 0x23F3218 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x23F3420 Offset: 0x23F3420 VA: 0x23F3420 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x23F3504 Offset: 0x23F3504 VA: 0x23F3504 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x23F35A0 Offset: 0x23F35A0 VA: 0x23F35A0 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x23F3688 Offset: 0x23F3688 VA: 0x23F3688 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x23F3758 Offset: 0x23F3758 VA: 0x23F3758 Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x23F389C Offset: 0x23F389C VA: 0x23F389C Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x23F39AC Offset: 0x23F39AC VA: 0x23F39AC Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x23F3B08 Offset: 0x23F3B08 VA: 0x23F3B08 Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x23F3CEC Offset: 0x23F3CEC VA: 0x23F3CEC Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x23F3D84 Offset: 0x23F3D84 VA: 0x23F3D84 Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x23F3E7C Offset: 0x23F3E7C VA: 0x23F3E7C Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x23F3EE4 Offset: 0x23F3EE4 VA: 0x23F3EE4 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x23F3F4C Offset: 0x23F3F4C VA: 0x23F3F4C Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x23F3FFC Offset: 0x23F3FFC VA: 0x23F3FFC Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x23F40AC Offset: 0x23F40AC VA: 0x23F40AC Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x23F4108 Offset: 0x23F4108 VA: 0x23F4108
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x23F4110 Offset: 0x23F4110 VA: 0x23F4110
	public UIEasyList <>iFixBaseProxy_GetCurEasyList() { }

	// RVA: 0x23F4118 Offset: 0x23F4118 VA: 0x23F4118
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x23F4120 Offset: 0x23F4120 VA: 0x23F4120
	public void <>iFixBaseProxy_InitFilterAndSortView() { }

	// RVA: 0x23F4128 Offset: 0x23F4128 VA: 0x23F4128
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x23F4130 Offset: 0x23F4130 VA: 0x23F4130
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }
}
