// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2VeteranDiscountDetailController : UIMallV2DetailController // TypeDefIndex: 17737
{

	// Fields
	protected UIMallV2VeteranDiscountStoreContainerController m_containerCtrl; // 0x68
	private List<VeteranStoreDesc> m_ShowItems; // 0x70

	// Methods

	// RVA: 0x2413904 Offset: 0x2413904 VA: 0x2413904
	public void .ctor(UIMallV2Controller v2Controller, UIMallV2View mallV2View) { }

	// RVA: 0x24139A8 Offset: 0x24139A8 VA: 0x24139A8 Slot: 4
	public override void Init() { }

	// RVA: 0x2413A70 Offset: 0x2413A70 VA: 0x2413A70 Slot: 15
	public override void Clear() { }

	// RVA: 0x2413B5C Offset: 0x2413B5C VA: 0x2413B5C Slot: 5
	public override List<uint> GetSecondTabList(uint firstTabID) { }

	// RVA: 0x2413CB8 Offset: 0x2413CB8 VA: 0x2413CB8 Slot: 24
	protected override void FilterShowItemList() { }

	// RVA: 0x2413D14 Offset: 0x2413D14 VA: 0x2413D14 Slot: 30
	public override void SelectItemIndex(int index) { }

	// RVA: 0x2413DE0 Offset: 0x2413DE0 VA: 0x2413DE0 Slot: 18
	public override List<PopMenuData> GetFilterPopMenuData() { }

	// RVA: 0x2413E40 Offset: 0x2413E40 VA: 0x2413E40 Slot: 19
	public override List<PopMenuData> GetSortPopMenuData() { }

	// RVA: 0x2413EA0 Offset: 0x2413EA0 VA: 0x2413EA0 Slot: 29
	public override void OnlyRefreshList(bool resetScroll = false) { }

	// RVA: 0x2413FB0 Offset: 0x2413FB0 VA: 0x2413FB0 Slot: 17
	public override UIEasyListItemController GetMallItemController(Transform parent) { }

	// RVA: 0x2414018 Offset: 0x2414018 VA: 0x2414018 Slot: 31
	public override void SelectItemId(uint itemId) { }

	// RVA: 0x241415C Offset: 0x241415C VA: 0x241415C Slot: 7
	public override void SetSecondtIndex(uint secondTabId) { }

	// RVA: 0x24141F4 Offset: 0x24141F4 VA: 0x24141F4 Slot: 13
	public override void InitDetailListView() { }

	// RVA: 0x2414360 Offset: 0x2414360 VA: 0x2414360 Slot: 6
	public override List<UIMallV2SecondTabItemViewData> InitSecondTabData(uint firstTabID) { }

	// RVA: 0x2414544 Offset: 0x2414544 VA: 0x2414544 Slot: 27
	protected override void CheckIsEmptyView() { }

	// RVA: 0x24145B0 Offset: 0x24145B0 VA: 0x24145B0 Slot: 25
	protected override void SortShowItemList() { }

	// RVA: 0x24148A0 Offset: 0x24148A0 VA: 0x24148A0
	public int SortVeteranDiscountItem(VeteranStoreDesc x, VeteranStoreDesc y) { }

	// RVA: 0x2414AEC Offset: 0x2414AEC VA: 0x2414AEC Slot: 12
	protected override void InitFilterAndSortView() { }

	// RVA: 0x2414BE4 Offset: 0x2414BE4 VA: 0x2414BE4 Slot: 16
	public override void SelectMallItem(uint selectStoreID, uint selectedItemId) { }

	// RVA: 0x2415100 Offset: 0x2415100 VA: 0x2415100 Slot: 33
	public override void RefreshMallViewAndSelectItem() { }

	// RVA: 0x241521C Offset: 0x241521C VA: 0x241521C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x2415224 Offset: 0x2415224 VA: 0x2415224
	public void <>iFixBaseProxy_InitFilterAndSortView() { }

	// RVA: 0x241522C Offset: 0x241522C VA: 0x241522C
	public void <>iFixBaseProxy_SelectMallItem(uint P0, uint P1) { }

	// RVA: 0x2415234 Offset: 0x2415234 VA: 0x2415234
	public void <>iFixBaseProxy_RefreshMallViewAndSelectItem() { }
}
