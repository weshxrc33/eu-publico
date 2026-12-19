// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallMutiGoodsPurchaseController : UIMallPurchaseBaseController // TypeDefIndex: 17659
{

	// Fields
	private bool m_IsOffer; // 0x150
	private bool m_ShowVoucherContainer; // 0x151
	private bool m_IsShowMysteryMallDiscountLink; // 0x152
	private bool m_IsShowLuckyWheelDiscountLink; // 0x153
	private StoreDesc m_StoreDesc; // 0x158
	private Action<string> m_SuccessCallback; // 0x160
	private List<StoreDesc> m_StoreList; // 0x168
	private UIMallMultiGoodsContainerController m_ItemContainer; // 0x170
	private EInventory.CurrencyType m_CurrencyType; // 0x178

	// Methods

	// RVA: 0x23CE080 Offset: 0x23CE080 VA: 0x23CE080
	public static ResourceID GetResourceID() { }

	// RVA: 0x23CE12C Offset: 0x23CE12C VA: 0x23CE12C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23CE458 Offset: 0x23CE458 VA: 0x23CE458 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23CE56C Offset: 0x23CE56C VA: 0x23CE56C
	private void OnItemSelected(int index) { }

	// RVA: 0x23CEBFC Offset: 0x23CEBFC VA: 0x23CEBFC
	private void OnGemsPurchaseBtnClick() { }

	// RVA: 0x23CED34 Offset: 0x23CED34 VA: 0x23CED34
	private void OnGoldPurchaseBtnClick() { }

	// RVA: 0x23CEC64 Offset: 0x23CEC64 VA: 0x23CEC64
	private void PurchaseItem() { }

	// RVA: 0x23CED9C Offset: 0x23CED9C VA: 0x23CED9C
	private void Purchase() { }

	[IDTag(1)]
	// RVA: 0x23CEFBC Offset: 0x23CEFBC VA: 0x23CEFBC
	public void RefreshData(List<StoreDesc> toreDescs, bool showVoucherContainer = false, bool isOffer = false) { }

	[IDTag(0)]
	// RVA: 0x23CE664 Offset: 0x23CE664 VA: 0x23CE664
	public void RefreshData(StoreDesc storeDesc, bool showVoucherContainer = false, bool isOffer = false, bool enableInput = false, int maxCount = 0, int defaultValue = 1, Action<string> successCallback, bool inputExceedNotify = false, bool showSpecialConfirmCon = false) { }

	// RVA: 0x23CF078 Offset: 0x23CF078 VA: 0x23CF078
	public void SetUIData(BaseItemInfo baseItemInfo, uint coinsPrice, uint gemsprice, EventDelegate onPurchase, bool showVoucherContainer = false, int defaultCount = 1, bool showSpecialConfirmCon = false) { }

	// RVA: 0x23CF184 Offset: 0x23CF184 VA: 0x23CF184
	private void SetPriceData(EventDelegate onPurchase, int defaultCount = 1) { }

	// RVA: 0x23CF724 Offset: 0x23CF724 VA: 0x23CF724
	private void RefreshGoToDiscountView() { }

	// RVA: 0x23CFCC4 Offset: 0x23CFCC4 VA: 0x23CFCC4
	public void OnGoToDiscountBtnClick() { }

	// RVA: 0x23CFDEC Offset: 0x23CFDEC VA: 0x23CFDEC
	public void .ctor() { }

	// RVA: 0x23CFDFC Offset: 0x23CFDFC VA: 0x23CFDFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23CFE00 Offset: 0x23CFE00 VA: 0x23CFE00
	public void <>iFixBaseProxy_OnUIDestory() { }
}
