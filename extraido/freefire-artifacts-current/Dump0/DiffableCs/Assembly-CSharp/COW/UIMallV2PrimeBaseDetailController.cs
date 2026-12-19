// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2PrimeBaseDetailController : UIMallV2DetailController // TypeDefIndex: 18264
{

	// Fields
	public UIModelPrime m_ModelPrime; // 0x68

	// Methods

	// RVA: 0x26D421C Offset: 0x26D421C VA: 0x26D421C
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x26D4224 Offset: 0x26D4224 VA: 0x26D4224 Slot: 4
	public override void Init() { }

	// RVA: 0x26D433C Offset: 0x26D433C VA: 0x26D433C Slot: 15
	public override void Clear() { }

	// RVA: 0x26D4398 Offset: 0x26D4398 VA: 0x26D4398 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x26D43F8 Offset: 0x26D43F8 VA: 0x26D43F8 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x26D4460 Offset: 0x26D4460 VA: 0x26D4460 Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x26D44C8 Offset: 0x26D44C8 VA: 0x26D44C8 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x26D4528 Offset: 0x26D4528 VA: 0x26D4528 Slot: 10
	protected override void SetFilterMenuType(uint secondTabId) { }

	// RVA: 0x26D4590 Offset: 0x26D4590 VA: 0x26D4590 Slot: 11
	protected override void SetSortrMenuType(uint secondTabId) { }

	// RVA: 0x26D45F8 Offset: 0x26D45F8 VA: 0x26D45F8 Slot: 9
	protected override void SetMallItemType(uint secondTabId) { }

	// RVA: 0x26D4664 Offset: 0x26D4664 VA: 0x26D4664 Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x26D46CC Offset: 0x26D46CC VA: 0x26D46CC Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x26D4730 Offset: 0x26D4730 VA: 0x26D4730 Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x26D4828 Offset: 0x26D4828 VA: 0x26D4828 Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x26D488C Offset: 0x26D488C VA: 0x26D488C Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x26D48F0 Offset: 0x26D48F0 VA: 0x26D48F0 Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x26D4988 Offset: 0x26D4988 VA: 0x26D4988 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x26D49F4 Offset: 0x26D49F4 VA: 0x26D49F4 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x26D4A50 Offset: 0x26D4A50 VA: 0x26D4A50 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x26D4AAC Offset: 0x26D4AAC VA: 0x26D4AAC Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x26D4B08 Offset: 0x26D4B08 VA: 0x26D4B08
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x26D4B10 Offset: 0x26D4B10 VA: 0x26D4B10
	public void <>iFixBaseProxy_SetFilterMenuType(uint P0) { }

	// RVA: 0x26D4B18 Offset: 0x26D4B18 VA: 0x26D4B18
	public void <>iFixBaseProxy_SetSortrMenuType(uint P0) { }

	// RVA: 0x26D4B20 Offset: 0x26D4B20 VA: 0x26D4B20
	public void <>iFixBaseProxy_SetMallItemType(uint P0) { }

	// RVA: 0x26D4B28 Offset: 0x26D4B28 VA: 0x26D4B28
	public void <>iFixBaseProxy_InitFilterAndSortView() { }
}
