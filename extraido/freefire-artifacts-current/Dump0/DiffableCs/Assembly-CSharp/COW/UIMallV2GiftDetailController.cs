// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2GiftDetailController : UIMallV2DetailController // TypeDefIndex: 17704
{

	// Fields
	private UIModelGift m_ModelGift; // 0x68
	private List<GiftItem> m_OriginGiftItems; // 0x70
	private List<GiftItem> m_ShowItems; // 0x78
	protected UIEasyList m_CurrentItemEasyList; // 0x80
	protected Dictionary<int, uint> m_ClothToTabIdDict; // 0x88
	private MallV2ClothPreviewData m_MaleClothPreviewData; // 0x90
	private MallV2ClothPreviewData m_FemaleClothPreviewData; // 0x98

	// Methods

	// RVA: 0x23E77D0 Offset: 0x23E77D0 VA: 0x23E77D0
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23E7A80 Offset: 0x23E7A80 VA: 0x23E7A80 Slot: 4
	public override void Init() { }

	// RVA: 0x23E7BAC Offset: 0x23E7BAC VA: 0x23E7BAC Slot: 5
	public override List<uint> GetSecondTabList(uint m_CurFirstTabID) { }

	// RVA: 0x23E7C20 Offset: 0x23E7C20 VA: 0x23E7C20 Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabId) { }

	// RVA: 0x23E7F44 Offset: 0x23E7F44 VA: 0x23E7F44 Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x23E846C Offset: 0x23E846C VA: 0x23E846C Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x23E85E8 Offset: 0x23E85E8 VA: 0x23E85E8 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x23E86D0 Offset: 0x23E86D0 VA: 0x23E86D0 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x23E876C Offset: 0x23E876C VA: 0x23E876C Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x23E887C Offset: 0x23E887C VA: 0x23E887C Slot: 33
	public override void RefreshMallViewAndSelectItem() { }

	// RVA: 0x23E8A04 Offset: 0x23E8A04 VA: 0x23E8A04 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x23E8CE8 Offset: 0x23E8CE8 VA: 0x23E8CE8 Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x23E8DEC Offset: 0x23E8DEC VA: 0x23E8DEC Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x23E8FD8 Offset: 0x23E8FD8 VA: 0x23E8FD8 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x23E908C Offset: 0x23E908C VA: 0x23E908C Slot: 15
	public override void Clear() { }

	// RVA: 0x23E9168 Offset: 0x23E9168 VA: 0x23E9168 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x23E9270 Offset: 0x23E9270 VA: 0x23E9270 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x23E9380 Offset: 0x23E9380 VA: 0x23E9380 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x23E9450 Offset: 0x23E9450 VA: 0x23E9450 Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x23E9594 Offset: 0x23E9594 VA: 0x23E9594 Slot: 34
	public override void NavigationToClothItem(int wardrobeType) { }

	// RVA: 0x23E96B0 Offset: 0x23E96B0 VA: 0x23E96B0 Slot: 35
	public override MallV2ClothPreviewData GetClothPreviewData(bool isFemale) { }

	// RVA: 0x23E972C Offset: 0x23E972C VA: 0x23E972C
	private int StoreItemSort(GiftItem x, GiftItem y) { }

	// RVA: 0x23E9CC0 Offset: 0x23E9CC0 VA: 0x23E9CC0
	private int StoreItemDefaultSort(GiftItem x, GiftItem y) { }

	// RVA: 0x23E9D9C Offset: 0x23E9D9C VA: 0x23E9D9C
	private int StoreItemIdSort(GiftItem x, GiftItem y) { }

	// RVA: 0x23E9920 Offset: 0x23E9920 VA: 0x23E9920
	private int StoreItemDiamondSort(GiftItem x, GiftItem y) { }

	// RVA: 0x23E99FC Offset: 0x23E99FC VA: 0x23E99FC
	private int StoreItemGoldSort(GiftItem x, GiftItem y) { }

	// RVA: 0x23E9AD8 Offset: 0x23E9AD8 VA: 0x23E9AD8
	private int StoreItemQualitySort(GiftItem x, GiftItem y) { }

	// RVA: 0x23E9E50 Offset: 0x23E9E50 VA: 0x23E9E50 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x23EA9A4 Offset: 0x23EA9A4 VA: 0x23EA9A4
	private void FilterShowListByAvatar() { }

	// RVA: 0x23EA6D0 Offset: 0x23EA6D0 VA: 0x23EA6D0
	private void FilterShowListByWeaponToken() { }

	// RVA: 0x23EA280 Offset: 0x23EA280 VA: 0x23EA280
	private void FilterShowListByWeapon() { }

	// RVA: 0x23E9FAC Offset: 0x23E9FAC VA: 0x23E9FAC
	private void FilterShowListByGender() { }

	// RVA: 0x23E812C Offset: 0x23E812C VA: 0x23E812C
	private void GenerateValidSortType() { }

	// RVA: 0x23E8340 Offset: 0x23E8340 VA: 0x23E8340
	protected void GenerateValidFilterList() { }

	// RVA: 0x23EB2C8 Offset: 0x23EB2C8 VA: 0x23EB2C8
	private void GenerateValidAvatarFilter() { }

	// RVA: 0x23EB12C Offset: 0x23EB12C VA: 0x23EB12C
	private void GenerateValidWeaponTokenFilter() { }

	// RVA: 0x23EAF90 Offset: 0x23EAF90 VA: 0x23EAF90
	private void GenerateValidWeaponFilter() { }

	// RVA: 0x23EADF4 Offset: 0x23EADF4 VA: 0x23EADF4
	private void GenerateValidGnederFilter() { }

	// RVA: 0x23EB590 Offset: 0x23EB590 VA: 0x23EB590 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x23EB698 Offset: 0x23EB698 VA: 0x23EB698
	private void SetFilterTypePopMenu(List<PopMenuData> popMenuList) { }

	// RVA: 0x23EBA18 Offset: 0x23EBA18 VA: 0x23EBA18
	private void SetWeaponIdPopMenu(List<PopMenuData> popMenuList) { }

	// RVA: 0x23EB838 Offset: 0x23EB838 VA: 0x23EB838
	private void SetWeaponFilterPopMenu(List<PopMenuData> popMenuList) { }

	// RVA: 0x23EBBB8 Offset: 0x23EBBB8 VA: 0x23EBBB8
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x23EBBC0 Offset: 0x23EBBC0 VA: 0x23EBBC0
	public void <>iFixBaseProxy_RefreshMallViewAndSelectItem() { }

	// RVA: 0x23EBBC8 Offset: 0x23EBBC8 VA: 0x23EBBC8
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x23EBBD0 Offset: 0x23EBBD0 VA: 0x23EBBD0
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }

	// RVA: 0x23EBBD8 Offset: 0x23EBBD8 VA: 0x23EBBD8
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x23EBBE0 Offset: 0x23EBBE0 VA: 0x23EBBE0
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }

	// RVA: 0x23EBBE8 Offset: 0x23EBBE8 VA: 0x23EBBE8
	public void <>iFixBaseProxy_NavigationToClothItem(int P0) { }

	// RVA: 0x23EBBF0 Offset: 0x23EBBF0 VA: 0x23EBBF0
	public MallV2ClothPreviewData <>iFixBaseProxy_GetClothPreviewData(bool P0) { }
}
