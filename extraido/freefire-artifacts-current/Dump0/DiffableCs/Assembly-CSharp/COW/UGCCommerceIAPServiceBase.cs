// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UGCCommerceIAPServiceBase : IUGCCommerceIAPService // TypeDefIndex: 25073
{

	// Fields
	[CompilerGenerated]
	private List<WorkshopProductInfo> <StoreItemList>k__BackingField; // 0x10

	// Properties
	public List<WorkshopProductInfo> StoreItemList { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4599944 Offset: 0x4599944 VA: 0x4599944 Slot: 4
	public List<WorkshopProductInfo> get_StoreItemList() { }

	[CompilerGenerated]
	// RVA: 0x459994C Offset: 0x459994C VA: 0x459994C Slot: 5
	public void set_StoreItemList(List<WorkshopProductInfo> value) { }

	//  Slot: 16
	public abstract List<WorkshopProductInfo> RequestStoreData();

	//  Slot: 17
	public abstract void RequestPurchase(WorkshopProductInfo data, uint count, uint price);

	//  Slot: 18
	public abstract void RequestExchange(uint gems, uint itemTokens, WorkshopProductInfo data, uint count, uint price);

	//  Slot: 19
	public abstract UIUGCPaymentController OpenUGCPayment(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams param);

	//  Slot: 20
	public abstract bool OpenInsufficientDiamondsFromExchange(UIUGCHudInternalPurchaseExchangeController ctrl, EInsufficientDiamondsGotoType type, int needGems);

	//  Slot: 21
	public abstract int GetUserGems();

	//  Slot: 22
	public abstract int GetUserToken();

	//  Slot: 23
	public abstract int GetItemTokenCount();

	//  Slot: 24
	public abstract void SetTokenCount(int tokenCount);

	// RVA: 0x4599954 Offset: 0x4599954 VA: 0x4599954 Slot: 25
	public virtual void Clearup() { }

	// RVA: 0x4599A04 Offset: 0x4599A04 VA: 0x4599A04
	protected void .ctor() { }
}
