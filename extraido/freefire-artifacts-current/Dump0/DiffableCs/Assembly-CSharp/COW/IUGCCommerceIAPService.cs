// Dll : Assembly-CSharp.dll
// Namespace: COW
internal interface IUGCCommerceIAPService // TypeDefIndex: 25072
{

	// Properties
	public abstract List<WorkshopProductInfo> StoreItemList { get; set; }

	// Methods

	//  Slot: 0
	public abstract List<WorkshopProductInfo> get_StoreItemList();

	//  Slot: 1
	public abstract void set_StoreItemList(List<WorkshopProductInfo> value);

	//  Slot: 2
	public abstract List<WorkshopProductInfo> RequestStoreData();

	//  Slot: 3
	public abstract void RequestPurchase(WorkshopProductInfo data, uint count, uint price);

	//  Slot: 4
	public abstract void RequestExchange(uint gems, uint itemTokens, WorkshopProductInfo data, uint count, uint price);

	//  Slot: 5
	public abstract UIUGCPaymentController OpenUGCPayment(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams param);

	//  Slot: 6
	public abstract bool OpenInsufficientDiamondsFromExchange(UIUGCHudInternalPurchaseExchangeController ctrl, EInsufficientDiamondsGotoType type, int needGems);

	//  Slot: 7
	public abstract int GetUserGems();

	//  Slot: 8
	public abstract int GetUserToken();

	//  Slot: 9
	public abstract int GetItemTokenCount();

	//  Slot: 10
	public abstract void SetTokenCount(int tokenCount);

	//  Slot: 11
	public abstract void Clearup();
}
