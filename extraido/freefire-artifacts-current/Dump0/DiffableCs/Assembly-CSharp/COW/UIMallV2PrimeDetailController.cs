// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2PrimeDetailController : UIMallV2PrimeBaseDetailController // TypeDefIndex: 18265
{

	// Fields
	private List<PrimeStoreItemDesc> m_PrimeStoreItems; // 0x70
	private UIMallV2PrimeContainerController m_PrimeContainerController; // 0x78

	// Methods

	// RVA: 0x26D4C30 Offset: 0x26D4C30 VA: 0x26D4C30
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x26D4CD4 Offset: 0x26D4CD4 VA: 0x26D4CD4 Slot: 15
	public override void Clear() { }

	// RVA: 0x26D4DC0 Offset: 0x26D4DC0 VA: 0x26D4DC0 Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x26D4F1C Offset: 0x26D4F1C VA: 0x26D4F1C Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x26D4F84 Offset: 0x26D4F84 VA: 0x26D4F84 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x26D4FEC Offset: 0x26D4FEC VA: 0x26D4FEC Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x26D5058 Offset: 0x26D5058 VA: 0x26D5058 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x26D51DC Offset: 0x26D51DC VA: 0x26D51DC Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x26D53C0 Offset: 0x26D53C0 VA: 0x26D53C0 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x26D54B4 Offset: 0x26D54B4 VA: 0x26D54B4 Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x26D55AC Offset: 0x26D55AC VA: 0x26D55AC Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x26D56E8 Offset: 0x26D56E8 VA: 0x26D56E8 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x26D57B4 Offset: 0x26D57B4 VA: 0x26D57B4 Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x26D584C Offset: 0x26D584C VA: 0x26D584C Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x26D58B8 Offset: 0x26D58B8 VA: 0x26D58B8 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x26D5914 Offset: 0x26D5914 VA: 0x26D5914
	public int SortPrimeStoreItem(PrimeStoreItemDesc x, PrimeStoreItemDesc y) { }

	// RVA: 0x26D5B18 Offset: 0x26D5B18 VA: 0x26D5B18 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x26D5C00 Offset: 0x26D5C00 VA: 0x26D5C00 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x26D6200 Offset: 0x26D6200 VA: 0x26D6200
	public void <>iFixBaseProxy_Clear() { }

	// RVA: 0x26D6208 Offset: 0x26D6208 VA: 0x26D6208
	public List<uint> <>iFixBaseProxy_GetSecondTabList(uint P0) { }

	// RVA: 0x26D6210 Offset: 0x26D6210 VA: 0x26D6210
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x26D6218 Offset: 0x26D6218 VA: 0x26D6218
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }

	// RVA: 0x26D6220 Offset: 0x26D6220 VA: 0x26D6220
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }

	// RVA: 0x26D6228 Offset: 0x26D6228 VA: 0x26D6228
	public void <>iFixBaseProxy_InitDetailListView() { }

	// RVA: 0x26D6230 Offset: 0x26D6230 VA: 0x26D6230
	public List<UIMallV2SecondTabItemViewData> <>iFixBaseProxy_InitSecondTabData(uint P0) { }

	// RVA: 0x26D6238 Offset: 0x26D6238 VA: 0x26D6238
	public void <>iFixBaseProxy_OnlyRefreshList(bool P0) { }

	// RVA: 0x26D6240 Offset: 0x26D6240 VA: 0x26D6240
	public void <>iFixBaseProxy_InitFilterAndSortView() { }

	// RVA: 0x26D6248 Offset: 0x26D6248 VA: 0x26D6248
	public void <>iFixBaseProxy_SelectItemId(uint P0) { }

	// RVA: 0x26D6250 Offset: 0x26D6250 VA: 0x26D6250
	public void <>iFixBaseProxy_SelectItemIndex(int P0) { }

	// RVA: 0x26D6258 Offset: 0x26D6258 VA: 0x26D6258
	public void <>iFixBaseProxy_SetSecondtIndex(uint P0) { }

	// RVA: 0x26D6260 Offset: 0x26D6260 VA: 0x26D6260
	public void <>iFixBaseProxy_CheckIsEmptyView() { }

	// RVA: 0x26D6268 Offset: 0x26D6268 VA: 0x26D6268
	public void <>iFixBaseProxy_FilterShowItemList() { }

	// RVA: 0x26D6270 Offset: 0x26D6270 VA: 0x26D6270
	public void <>iFixBaseProxy_SortShowItemList() { }

	// RVA: 0x26D6278 Offset: 0x26D6278 VA: 0x26D6278
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }
}
