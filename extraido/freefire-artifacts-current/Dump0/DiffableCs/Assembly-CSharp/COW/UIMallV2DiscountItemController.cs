// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2DiscountItemController : UIMallV2ItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 17692
{

	// Fields
	private UIMallV2ItemAdaptorView m_View; // 0x290
	private UIStandardItemMAXCController m_ItemController; // 0x298
	private UIStandardItemMAXCPriceController m_PriceController; // 0x2A0
	private UIStandardItemMAXCItemTagController m_ItemTagController; // 0x2A8
	private DiscountStoreDesc m_DiscountItem; // 0x2B0
	private UIMallV2DiscountItemController.DiscountLevel m_DiscountLevel; // 0x2B8

	// Methods

	// RVA: 0x23D82E8 Offset: 0x23D82E8 VA: 0x23D82E8 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x23D8344 Offset: 0x23D8344 VA: 0x23D8344
	public static ResourceID GetResourceID() { }

	// RVA: 0x23D83F0 Offset: 0x23D83F0 VA: 0x23D83F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23D8A3C Offset: 0x23D8A3C VA: 0x23D8A3C Slot: 69
	protected override void RefreshItemView() { }

	// RVA: 0x23D8D84 Offset: 0x23D8D84 VA: 0x23D8D84 Slot: 76
	public override void RefreshItemBGState() { }

	// RVA: 0x23D8E20 Offset: 0x23D8E20 VA: 0x23D8E20
	private void RefreshUnFreeItemView() { }

	// RVA: 0x23D8F34 Offset: 0x23D8F34 VA: 0x23D8F34 Slot: 70
	protected override void ResetState() { }

	// RVA: 0x23D9068 Offset: 0x23D9068 VA: 0x23D9068
	public void HideAllTag() { }

	// RVA: 0x23D9360 Offset: 0x23D9360 VA: 0x23D9360 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23D9560 Offset: 0x23D9560 VA: 0x23D9560 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x23D89A4 Offset: 0x23D89A4 VA: 0x23D89A4
	private void InitCommonWidget() { }

	// RVA: 0x23D8BB0 Offset: 0x23D8BB0 VA: 0x23D8BB0
	private void SetDiscountLevel() { }

	// RVA: 0x23D8C94 Offset: 0x23D8C94 VA: 0x23D8C94
	private void RefreshItemViewByDiscountLevel() { }

	// RVA: 0x23D95C4 Offset: 0x23D95C4 VA: 0x23D95C4
	private void RefreshFreeItemView() { }

	// RVA: 0x23D9684 Offset: 0x23D9684 VA: 0x23D9684 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x23D97E4 Offset: 0x23D97E4 VA: 0x23D97E4 Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x23D98EC Offset: 0x23D98EC VA: 0x23D98EC Slot: 77
	protected override void OnStartToggleMove() { }

	// RVA: 0x23D998C Offset: 0x23D998C VA: 0x23D998C Slot: 78
	protected override void OnFinishToggleMove() { }

	// RVA: 0x23D9A4C Offset: 0x23D9A4C VA: 0x23D9A4C Slot: 80
	public void SetPosition(Vector2 position) { }

	// RVA: 0x23D9AE4 Offset: 0x23D9AE4 VA: 0x23D9AE4 Slot: 79
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x23D9B8C Offset: 0x23D9B8C VA: 0x23D9B8C Slot: 81
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x23D9C24 Offset: 0x23D9C24 VA: 0x23D9C24
	public void .ctor() { }

	// RVA: 0x23D9C2C Offset: 0x23D9C2C VA: 0x23D9C2C
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x23D9CA8 Offset: 0x23D9CA8 VA: 0x23D9CA8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23D9CB0 Offset: 0x23D9CB0 VA: 0x23D9CB0
	public void <>iFixBaseProxy_RefreshItemView() { }

	// RVA: 0x23D9CB8 Offset: 0x23D9CB8 VA: 0x23D9CB8
	public void <>iFixBaseProxy_RefreshItemBGState() { }

	// RVA: 0x23D9CC0 Offset: 0x23D9CC0 VA: 0x23D9CC0
	public void <>iFixBaseProxy_ResetState() { }

	// RVA: 0x23D9CC8 Offset: 0x23D9CC8 VA: 0x23D9CC8
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x23D9CD0 Offset: 0x23D9CD0 VA: 0x23D9CD0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x23D9CD8 Offset: 0x23D9CD8 VA: 0x23D9CD8
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x23D9CE0 Offset: 0x23D9CE0 VA: 0x23D9CE0
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x23D9CE8 Offset: 0x23D9CE8 VA: 0x23D9CE8
	public void <>iFixBaseProxy_OnStartToggleMove() { }

	// RVA: 0x23D9CF0 Offset: 0x23D9CF0 VA: 0x23D9CF0
	public void <>iFixBaseProxy_OnFinishToggleMove() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum DiscountLevel // TypeDefIndex: 17691
{

	// Fields
	public int value__; // 0x0
	public const UIMallV2DiscountItemController.DiscountLevel Free = 0;
	public const UIMallV2DiscountItemController.DiscountLevel NormalDiscount = 1;
	public const UIMallV2DiscountItemController.DiscountLevel SuperDiscount = 2;
	public const UIMallV2DiscountItemController.DiscountLevel SuperfineDiscount = 3;
}
