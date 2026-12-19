// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMallV2PrimeItemController : UIMallV2ItemBaseController // TypeDefIndex: 18269
{

	// Fields
	private UIMallV2PrimeItemView m_View; // 0x290
	protected PrimeStoreItemDesc m_PrimeStoreInfo; // 0x298
	private uint m_CurrentDataItemID; // 0x2A0
	private UIModelPrime m_ModelPrime; // 0x2A8

	// Properties
	public uint CurrentDataItemID { get; }

	// Methods

	// RVA: 0x26D9A00 Offset: 0x26D9A00 VA: 0x26D9A00
	public uint get_CurrentDataItemID() { }

	// RVA: 0x26D9A60 Offset: 0x26D9A60 VA: 0x26D9A60
	public static ResourceID GetResourceID() { }

	// RVA: 0x26D9B0C Offset: 0x26D9B0C VA: 0x26D9B0C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26D9E24 Offset: 0x26D9E24 VA: 0x26D9E24 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x26D9D9C Offset: 0x26D9D9C VA: 0x26D9D9C
	private void InitWidget() { }

	// RVA: 0x26D9FE8 Offset: 0x26D9FE8 VA: 0x26D9FE8 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x26DA04C Offset: 0x26DA04C VA: 0x26DA04C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x26DA0B0 Offset: 0x26DA0B0 VA: 0x26DA0B0 Slot: 65
	protected override void SendClothClickEvent() { }

	// RVA: 0x26DA1B8 Offset: 0x26DA1B8 VA: 0x26DA1B8
	public void SetItemSelectedView(bool show) { }

	// RVA: 0x26DA234 Offset: 0x26DA234 VA: 0x26DA234 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x26DA65C Offset: 0x26DA65C VA: 0x26DA65C
	private void RefreshCDNShow() { }

	// RVA: 0x26DB02C Offset: 0x26DB02C VA: 0x26DB02C
	public void RefreshSoldOutTips() { }

	// RVA: 0x26DA488 Offset: 0x26DA488 VA: 0x26DA488
	public void RefreshItemBG() { }

	// RVA: 0x26DABE8 Offset: 0x26DABE8 VA: 0x26DABE8
	public void RefreshOwnTitleState() { }

	// RVA: 0x26DA910 Offset: 0x26DA910 VA: 0x26DA910
	public void RefreshIPTag() { }

	// RVA: 0x26DAA8C Offset: 0x26DAA8C VA: 0x26DAA8C
	public void RefreshPrimeTag() { }

	// RVA: 0x26DAD30 Offset: 0x26DAD30 VA: 0x26DAD30
	public void RefreshUnFreeItemView(uint item_id, uint gems_price, uint discount_value) { }

	// RVA: 0x26DB180 Offset: 0x26DB180 VA: 0x26DB180
	public void .ctor() { }

	// RVA: 0x26DB188 Offset: 0x26DB188 VA: 0x26DB188
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26DB190 Offset: 0x26DB190 VA: 0x26DB190
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x26DB198 Offset: 0x26DB198 VA: 0x26DB198
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x26DB1A0 Offset: 0x26DB1A0 VA: 0x26DB1A0
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x26DB1A8 Offset: 0x26DB1A8 VA: 0x26DB1A8
	public void <>iFixBaseProxy_SendClothClickEvent() { }

	// RVA: 0x26DB1B0 Offset: 0x26DB1B0 VA: 0x26DB1B0
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
