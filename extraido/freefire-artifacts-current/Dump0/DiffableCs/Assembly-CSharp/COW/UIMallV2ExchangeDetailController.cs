// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2ExchangeDetailController : UIMallV2DetailController // TypeDefIndex: 17697
{

	// Fields
	private List<ExchangeStoreItemDesc> m_OriginExchangeItems; // 0x68
	private List<ExchangeStoreItemDesc> m_ShowItems; // 0x70
	protected UIEasyList m_CurrentItemEasyList; // 0x78

	// Methods

	// RVA: 0x23DCE20 Offset: 0x23DCE20 VA: 0x23DCE20
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23DCEC4 Offset: 0x23DCEC4 VA: 0x23DCEC4 Slot: 4
	public override void Init() { }

	// RVA: 0x23DCF8C Offset: 0x23DCF8C VA: 0x23DCF8C Slot: 5
	public override List<uint> GetSecondTabList(uint m_CurFirstTabID) { }

	// RVA: 0x23DCFFC Offset: 0x23DCFFC VA: 0x23DCFFC Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabId) { }

	// RVA: 0x23DD328 Offset: 0x23DD328 VA: 0x23DD328 Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x23DD538 Offset: 0x23DD538 VA: 0x23DD538
	private void GenerateValidSortType() { }

	// RVA: 0x23DD830 Offset: 0x23DD830 VA: 0x23DD830 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x23DD9AC Offset: 0x23DD9AC VA: 0x23DD9AC Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x23DDA90 Offset: 0x23DDA90 VA: 0x23DDA90 Slot: 33
	public override void RefreshMallViewAndSelectItem() { }

	// RVA: 0x23DDC18 Offset: 0x23DDC18 VA: 0x23DDC18 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x23DD6CC Offset: 0x23DD6CC VA: 0x23DD6CC
	private void RefreshExchangeNum(uint currentId) { }

	// RVA: 0x23DE474 Offset: 0x23DE474 VA: 0x23DE474 Slot: 36
	public override void ShowTopUpTips(Vector3 pos) { }

	// RVA: 0x23DE660 Offset: 0x23DE660 VA: 0x23DE660 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x23DE73C Offset: 0x23DE73C VA: 0x23DE73C Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x23DE7D8 Offset: 0x23DE7D8 VA: 0x23DE7D8 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x23DE930 Offset: 0x23DE930 VA: 0x23DE930
	private int StoreItemDefaultSort(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x23DEC48 Offset: 0x23DEC48 VA: 0x23DEC48
	private int StoreItemIdSort(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x23DECFC Offset: 0x23DECFC VA: 0x23DECFC
	private int StoreItemQualitySort(ExchangeStoreItemDesc x, ExchangeStoreItemDesc y) { }

	// RVA: 0x23DF0D4 Offset: 0x23DF0D4 VA: 0x23DF0D4 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x23DF140 Offset: 0x23DF140 VA: 0x23DF140 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x23DF248 Offset: 0x23DF248 VA: 0x23DF248 Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x23DF378 Offset: 0x23DF378 VA: 0x23DF378 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x23DF4B0 Offset: 0x23DF4B0 VA: 0x23DF4B0 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x23DF580 Offset: 0x23DF580 VA: 0x23DF580 Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x23DF6C4 Offset: 0x23DF6C4 VA: 0x23DF6C4 Slot: 15
	public override void Clear() { }

	// RVA: 0x23DF7A0 Offset: 0x23DF7A0 VA: 0x23DF7A0
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x23DF7A8 Offset: 0x23DF7A8 VA: 0x23DF7A8
	public void <>iFixBaseProxy_RefreshMallViewAndSelectItem() { }

	// RVA: 0x23DF7B0 Offset: 0x23DF7B0 VA: 0x23DF7B0
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x23DF7B8 Offset: 0x23DF7B8 VA: 0x23DF7B8
	public void <>iFixBaseProxy_ShowTopUpTips(Vector3 P0) { }

	// RVA: 0x23DF7C0 Offset: 0x23DF7C0 VA: 0x23DF7C0
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }
}
