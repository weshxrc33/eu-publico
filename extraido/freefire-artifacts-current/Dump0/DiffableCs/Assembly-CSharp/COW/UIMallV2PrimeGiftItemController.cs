// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2PrimeGiftItemController : UIMallV2ItemBaseController // TypeDefIndex: 18268
{

	// Fields
	private UIMallV2PrimeItemView m_View; // 0x290
	protected PrimeStoreItemDesc m_PrimeStoreInfo; // 0x298
	private uint m_CurrentDataItemID; // 0x2A0
	private UIModelPrime m_ModelPrime; // 0x2A8

	// Properties
	public uint CurrentDataItemID { get; }

	// Methods

	// RVA: 0x26D810C Offset: 0x26D810C VA: 0x26D810C
	public uint get_CurrentDataItemID() { }

	// RVA: 0x26D816C Offset: 0x26D816C VA: 0x26D816C
	public static ResourceID GetResourceID() { }

	// RVA: 0x26D8218 Offset: 0x26D8218 VA: 0x26D8218 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26D8530 Offset: 0x26D8530 VA: 0x26D8530 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x26D84A8 Offset: 0x26D84A8 VA: 0x26D84A8
	private void InitWidget() { }

	// RVA: 0x26D86F4 Offset: 0x26D86F4 VA: 0x26D86F4 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x26D8758 Offset: 0x26D8758 VA: 0x26D8758 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x26D87BC Offset: 0x26D87BC VA: 0x26D87BC Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x26D88C4 Offset: 0x26D88C4 VA: 0x26D88C4
	public void SetItemSelectedView(bool show) { }

	// RVA: 0x26D8940 Offset: 0x26D8940 VA: 0x26D8940 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x26D8D68 Offset: 0x26D8D68 VA: 0x26D8D68
	private void RefreshCDNShow() { }

	// RVA: 0x26D9718 Offset: 0x26D9718 VA: 0x26D9718
	public void RefreshSoldOutTips() { }

	// RVA: 0x26D8B94 Offset: 0x26D8B94 VA: 0x26D8B94
	public void RefreshItemBG() { }

	// RVA: 0x26D9308 Offset: 0x26D9308 VA: 0x26D9308
	public void RefreshOwnTitleState() { }

	// RVA: 0x26D901C Offset: 0x26D901C VA: 0x26D901C
	public void RefreshIPTag() { }

	// RVA: 0x26D986C Offset: 0x26D986C VA: 0x26D986C
	public void RefreshPrimeTag() { }

	// RVA: 0x26D9198 Offset: 0x26D9198 VA: 0x26D9198
	public void RefreshTag() { }

	// RVA: 0x26D9410 Offset: 0x26D9410 VA: 0x26D9410
	public void RefreshUnFreeItemView(uint item_id, uint gems_price, uint discount_value) { }

	// RVA: 0x26D99C8 Offset: 0x26D99C8 VA: 0x26D99C8
	public void .ctor() { }

	// RVA: 0x26D99D0 Offset: 0x26D99D0 VA: 0x26D99D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26D99D8 Offset: 0x26D99D8 VA: 0x26D99D8
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x26D99E0 Offset: 0x26D99E0 VA: 0x26D99E0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x26D99E8 Offset: 0x26D99E8 VA: 0x26D99E8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x26D99F0 Offset: 0x26D99F0 VA: 0x26D99F0
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x26D99F8 Offset: 0x26D99F8 VA: 0x26D99F8
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
