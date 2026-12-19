// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCCommerceIAPServiceRelease : UGCCommerceIAPServiceBase // TypeDefIndex: 25078
{

	// Fields
	private UIModelUser m_ModelUser; // 0x18
	private UIModelInventory m_ModelInventory; // 0x20
	private UIModelUGCCommerceIAP m_ModelCommerceIAP; // 0x28
	private ulong m_RefreshStoreDataTime; // 0x30
	private int m_RefreshStoreDataSeconds; // 0x38

	// Methods

	// RVA: 0x459C1B8 Offset: 0x459C1B8 VA: 0x459C1B8
	public void .ctor(UIModelUGCCommerceIAP model) { }

	// RVA: 0x459C2C8 Offset: 0x459C2C8 VA: 0x459C2C8 Slot: 25
	public override void Clearup() { }

	// RVA: 0x459C330 Offset: 0x459C330 VA: 0x459C330 Slot: 16
	public override List<WorkshopProductInfo> RequestStoreData() { }

	// RVA: 0x459C904 Offset: 0x459C904 VA: 0x459C904 Slot: 17
	public override void RequestPurchase(WorkshopProductInfo data, uint count, uint price) { }

	// RVA: 0x459CCF0 Offset: 0x459CCF0 VA: 0x459CCF0 Slot: 18
	public override void RequestExchange(uint gems, uint itemTokens, WorkshopProductInfo data, uint count, uint price) { }

	// RVA: 0x459D270 Offset: 0x459D270 VA: 0x459D270 Slot: 19
	public override UIUGCPaymentController OpenUGCPayment(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams param) { }

	// RVA: 0x459D60C Offset: 0x459D60C VA: 0x459D60C Slot: 20
	public override bool OpenInsufficientDiamondsFromExchange(UIUGCHudInternalPurchaseExchangeController ctrl, EInsufficientDiamondsGotoType type, int needGems) { }

	// RVA: 0x459DABC Offset: 0x459DABC VA: 0x459DABC Slot: 21
	public override int GetUserGems() { }

	// RVA: 0x459DB24 Offset: 0x459DB24 VA: 0x459DB24 Slot: 22
	public override int GetUserToken() { }

	// RVA: 0x459DC48 Offset: 0x459DC48 VA: 0x459DC48 Slot: 23
	public override int GetItemTokenCount() { }

	// RVA: 0x459DCB8 Offset: 0x459DCB8 VA: 0x459DCB8 Slot: 24
	public override void SetTokenCount(int tokenCount) { }

	// RVA: 0x459DDC8 Offset: 0x459DDC8 VA: 0x459DDC8
	public void <>iFixBaseProxy_Clearup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 25077
{

	// Fields
	public UGCCommerceIAPServiceRelease <>4__this; // 0x10
	public WorkshopProductInfo data; // 0x18
	public uint count; // 0x20
	public uint price; // 0x24

	// Methods

	// RVA: 0x459CFF4 Offset: 0x459CFF4 VA: 0x459CFF4
	public void .ctor() { }

	// RVA: 0x459DDCC Offset: 0x459DDCC VA: 0x459DDCC
	internal void <RequestExchange>b__0() { }
}
