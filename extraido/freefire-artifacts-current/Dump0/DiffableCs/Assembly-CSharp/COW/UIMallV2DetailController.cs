// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIMallV2DetailController // TypeDefIndex: 17681
{

	// Fields
	protected UIMallV2Controller m_ParentController; // 0x10
	protected UIMallV2View m_View; // 0x18
	protected UIModelMall m_ModelMall; // 0x20
	protected UIMallV2ItemType m_ItemType; // 0x28
	protected UIMallV2FilterMenuType m_FilterMenuType; // 0x2C
	protected UIMallV2FilterMenuType m_SortMenuType; // 0x30
	protected uint m_FilterType; // 0x34
	protected uint m_SortType; // 0x38
	protected uint m_FilterWeaponId; // 0x3C
	protected bool m_IsDescendOrder; // 0x40
	protected HashSet<uint> m_ValidFilterType; // 0x48
	protected HashSet<uint> m_ValidWeaponId; // 0x50
	protected bool m_HasGemsSort; // 0x58
	protected bool m_HasCoinsSort; // 0x59
	protected bool m_HasWeaponProp; // 0x5A
	protected uint m_CurrentTabId; // 0x5C
	protected uint m_CurrentStoreId; // 0x60
	protected uint m_CurrentItemId; // 0x64

	// Methods

	// RVA: 0x23D2D68 Offset: 0x23D2D68 VA: 0x23D2D68
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x23D2E48 Offset: 0x23D2E48 VA: 0x23D2E48 Slot: 4
	public virtual void Init() { }

	//  Slot: 5
	public abstract List<uint> GetSecondTabList(uint firstTabID);

	// RVA: 0x23D2F28 Offset: 0x23D2F28 VA: 0x23D2F28
	protected void OnClickSecondTab(int index) { }

	//  Slot: 6
	public abstract List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID);

	// RVA: 0x23D2FA4 Offset: 0x23D2FA4 VA: 0x23D2FA4
	public void UnSelectItem(uint itemID) { }

	//  Slot: 7
	public abstract void SetSecondtIndex(uint secondTabId);

	// RVA: 0x23D3008 Offset: 0x23D3008 VA: 0x23D3008 Slot: 8
	protected virtual void SetDetailViewModel(uint secondTabId) { }

	// RVA: 0x23D30BC Offset: 0x23D30BC VA: 0x23D30BC Slot: 9
	protected virtual void SetMallItemType(uint secondTabId) { }

	// RVA: 0x23D3124 Offset: 0x23D3124 VA: 0x23D3124 Slot: 10
	protected virtual void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x23D318C Offset: 0x23D318C VA: 0x23D318C Slot: 11
	protected virtual void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x23D3200 Offset: 0x23D3200 VA: 0x23D3200
	protected void DeleteValidSortType(List<PopMenuData> popMenuList) { }

	// RVA: 0x23D33FC Offset: 0x23D33FC VA: 0x23D33FC Slot: 12
	protected virtual void InitFilterAndSortView() { }

	// RVA: 0x23D3898 Offset: 0x23D3898 VA: 0x23D3898
	protected void ResetFilterCondition() { }

	// RVA: 0x23D3920 Offset: 0x23D3920 VA: 0x23D3920
	public void ResetFilterAndReloadList() { }

	//  Slot: 13
	public abstract void InitDetailListView();

	// RVA: 0x23D3A08 Offset: 0x23D3A08 VA: 0x23D3A08
	protected void HideAllContainer() { }

	// RVA: 0x23D3A70 Offset: 0x23D3A70 VA: 0x23D3A70 Slot: 14
	protected virtual UIEasyList GetCurEasyList() { }

	//  Slot: 15
	public abstract void Clear();

	// RVA: 0x23D3C6C Offset: 0x23D3C6C VA: 0x23D3C6C Slot: 16
	public virtual void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x23D3CE8 Offset: 0x23D3CE8 VA: 0x23D3CE8
	public void SetLabelLimitedCountText(uint limited_purchase_times, uint purchase_times) { }

	//  Slot: 17
	public abstract UIEasyListItemController GetMallItemController(Transform parent);

	//  Slot: 18
	public abstract List<PopMenuData> GetFilterPopMenuData();

	//  Slot: 19
	public abstract List<PopMenuData> GetSortPopMenuData();

	// RVA: 0x23D3F00 Offset: 0x23D3F00 VA: 0x23D3F00
	protected int WeanponPropIndex(uint rare) { }

	// RVA: 0x23D3F8C Offset: 0x23D3F8C VA: 0x23D3F8C Slot: 20
	public virtual void ReloadListByWeaponIdFilter(uint filterWeaponId) { }

	// RVA: 0x23D400C Offset: 0x23D400C VA: 0x23D400C Slot: 21
	internal virtual void ReloadListByFilterType(uint filterType) { }

	// RVA: 0x23D4090 Offset: 0x23D4090 VA: 0x23D4090 Slot: 22
	internal virtual void ReloadListBySortType(uint sortType) { }

	// RVA: 0x23D4110 Offset: 0x23D4110 VA: 0x23D4110 Slot: 23
	internal virtual void ReloadListByIsDescend(bool isDescend) { }

	//  Slot: 24
	protected abstract void FilterShowItemList();

	//  Slot: 25
	protected abstract void SortShowItemList();

	// RVA: 0x23D4190 Offset: 0x23D4190 VA: 0x23D4190 Slot: 26
	public virtual void ReloadListViewByFilterAndSort() { }

	//  Slot: 27
	protected abstract void CheckIsEmptyView();

	// RVA: 0x23D425C Offset: 0x23D425C VA: 0x23D425C Slot: 28
	public virtual void ReloadListViewBySort() { }

	//  Slot: 29
	public abstract void OnlyRefreshList(bool resetScroll = false);

	//  Slot: 30
	public abstract void SelectItemIndex(int index);

	//  Slot: 31
	public abstract void SelectItemId(uint itemId);

	// RVA: 0x23D42F0 Offset: 0x23D42F0 VA: 0x23D42F0 Slot: 32
	public virtual void RefreshMallItemView() { }

	// RVA: 0x23D437C Offset: 0x23D437C VA: 0x23D437C Slot: 33
	public virtual void RefreshMallViewAndSelectItem() { }

	// RVA: 0x23D43F0 Offset: 0x23D43F0 VA: 0x23D43F0 Slot: 34
	public virtual void NavigationToClothItem(int wardrobeType) { }

	// RVA: 0x23D4518 Offset: 0x23D4518 VA: 0x23D4518 Slot: 35
	public virtual MallV2ClothPreviewData GetClothPreviewData(bool isFemale) { }

	// RVA: 0x23D458C Offset: 0x23D458C VA: 0x23D458C
	public void CheckClothGenderFilter(bool isFemale) { }

	// RVA: 0x23D4740 Offset: 0x23D4740 VA: 0x23D4740 Slot: 36
	public virtual void ShowTopUpTips(Vector3 pos) { }
}
