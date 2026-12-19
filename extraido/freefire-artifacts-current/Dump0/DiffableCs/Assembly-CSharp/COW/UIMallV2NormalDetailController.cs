// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2NormalDetailController : UIMallV2DetailController // TypeDefIndex: 17723
{

	// Fields
	private List<StoreDesc> m_OriginStoreItems; // 0x68
	private List<StoreDesc> m_ShowItems; // 0x70
	protected UIEasyList m_CurrentItemEasyList; // 0x78

	// Methods

	// RVA: 0x23FEDB8 Offset: 0x23FEDB8 VA: 0x23FEDB8
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23FEE5C Offset: 0x23FEE5C VA: 0x23FEE5C Slot: 4
	public override void Init() { }

	// RVA: 0x23FEF24 Offset: 0x23FEF24 VA: 0x23FEF24 Slot: 5
	public override List<uint> GetSecondTabList(uint m_CurFirstTabID) { }

	// RVA: 0x23FEF98 Offset: 0x23FEF98 VA: 0x23FEF98 Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabId) { }

	// RVA: 0x23FF2BC Offset: 0x23FF2BC VA: 0x23FF2BC Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x23FF468 Offset: 0x23FF468 VA: 0x23FF468
	private void InitOriginStoreItems() { }

	// RVA: 0x23FF8F4 Offset: 0x23FF8F4 VA: 0x23FF8F4
	private void RemovePreItemNotOwnedStoreItem() { }

	// RVA: 0x23FFA74 Offset: 0x23FFA74 VA: 0x23FFA74 Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x23FFBB8 Offset: 0x23FFBB8 VA: 0x23FFBB8 Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x23FFD80 Offset: 0x23FFD80 VA: 0x23FFD80 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x23FFE54 Offset: 0x23FFE54 VA: 0x23FFE54 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x23FFFD0 Offset: 0x23FFFD0 VA: 0x23FFFD0 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x24000B8 Offset: 0x24000B8 VA: 0x24000B8 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x2400154 Offset: 0x2400154 VA: 0x2400154 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x2400344 Offset: 0x2400344 VA: 0x2400344 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x2400568 Offset: 0x2400568 VA: 0x2400568 Slot: 15
	public override void Clear() { }

	// RVA: 0x2400644 Offset: 0x2400644 VA: 0x2400644 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x2400714 Offset: 0x2400714 VA: 0x2400714 Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x2400858 Offset: 0x2400858 VA: 0x2400858 Slot: 33
	public override void RefreshMallViewAndSelectItem() { }

	// RVA: 0x24009E0 Offset: 0x24009E0 VA: 0x24009E0 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x2400EF0 Offset: 0x2400EF0 VA: 0x2400EF0 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x2401258 Offset: 0x2401258 VA: 0x2401258
	private int StoreItemDefaultSort(StoreDesc x, StoreDesc y) { }

	// RVA: 0x24013E4 Offset: 0x24013E4 VA: 0x24013E4
	private int StoreItemIdSort(StoreDesc x, StoreDesc y) { }

	// RVA: 0x2401498 Offset: 0x2401498 VA: 0x2401498
	private int StoreItemDiamondSort(StoreDesc x, StoreDesc y) { }

	// RVA: 0x2401640 Offset: 0x2401640 VA: 0x2401640
	private int StoreItemGoldSort(StoreDesc x, StoreDesc y) { }

	// RVA: 0x24017CC Offset: 0x24017CC VA: 0x24017CC
	private int StoreItemQualitySort(StoreDesc x, StoreDesc y) { }

	// RVA: 0x2401A0C Offset: 0x2401A0C VA: 0x2401A0C
	private int StoreItemWeaponAttributeSort(StoreDesc x, StoreDesc y) { }

	// RVA: 0x2401C50 Offset: 0x2401C50 VA: 0x2401C50
	private void FilterShowListByWeaponToken() { }

	// RVA: 0x2401F24 Offset: 0x2401F24 VA: 0x2401F24
	private void FilterShowListByWeapon() { }

	// RVA: 0x2402374 Offset: 0x2402374 VA: 0x2402374
	private void FilterShowListByGender() { }

	// RVA: 0x2402648 Offset: 0x2402648 VA: 0x2402648
	private void FilterShowListByAvatar() { }

	// RVA: 0x2402A58 Offset: 0x2402A58 VA: 0x2402A58 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x23FF5B4 Offset: 0x23FF5B4 VA: 0x23FF5B4
	private void GenerateValidSortType() { }

	// RVA: 0x23FF7C8 Offset: 0x23FF7C8 VA: 0x23FF7C8
	private void GenerateValidFilterList() { }

	// RVA: 0x2403088 Offset: 0x2403088 VA: 0x2403088
	private void GenerateValidAvatarFilter() { }

	// RVA: 0x2402EEC Offset: 0x2402EEC VA: 0x2402EEC
	private void GenerateValidWeaponTokenFilter() { }

	// RVA: 0x2402D50 Offset: 0x2402D50 VA: 0x2402D50
	private void GenerateValidWeaponFilter() { }

	// RVA: 0x2402BB4 Offset: 0x2402BB4 VA: 0x2402BB4
	private void GenerateValidGnederFilter() { }

	// RVA: 0x2403350 Offset: 0x2403350 VA: 0x2403350 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x2403458 Offset: 0x2403458 VA: 0x2403458
	private void SetFilterTypePopMenu(List<PopMenuData> popMenuList) { }

	// RVA: 0x24037D8 Offset: 0x24037D8 VA: 0x24037D8
	private void SetWeaponIdPopMenu(List<PopMenuData> popMenuList) { }

	// RVA: 0x24035F8 Offset: 0x24035F8 VA: 0x24035F8
	private void SetWeaponFilterPopMenu(List<PopMenuData> popMenuList) { }

	// RVA: 0x2403978 Offset: 0x2403978 VA: 0x2403978
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x2403980 Offset: 0x2403980 VA: 0x2403980
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }

	// RVA: 0x2403988 Offset: 0x2403988 VA: 0x2403988
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x2403990 Offset: 0x2403990 VA: 0x2403990
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }

	// RVA: 0x2403998 Offset: 0x2403998 VA: 0x2403998
	public void <>iFixBaseProxy_RefreshMallViewAndSelectItem() { }

	// RVA: 0x24039A0 Offset: 0x24039A0 VA: 0x24039A0
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 17722
{

	// Fields
	public UIMallV2NormalDetailController <>4__this; // 0x10
	public ulong curTime; // 0x18

	// Methods

	// RVA: 0x24039A8 Offset: 0x24039A8 VA: 0x24039A8
	public void .ctor() { }

	// RVA: 0x24039B0 Offset: 0x24039B0 VA: 0x24039B0
	internal bool <RemovePreItemNotOwnedStoreItem>b__0(StoreDesc item) { }
}
