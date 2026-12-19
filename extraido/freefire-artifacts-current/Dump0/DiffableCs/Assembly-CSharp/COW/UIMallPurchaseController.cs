// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallPurchaseController : UIMallPurchaseBaseController // TypeDefIndex: 17655
{

	// Fields
	private bool m_IsOffer; // 0x150
	private bool m_IsQuickPurchase; // 0x151
	private bool m_IsShowMysteryMallDiscountLink; // 0x152
	private bool m_IsShowLuckyWheelDiscountLink; // 0x153
	private StoreDesc m_StoreDesc; // 0x158
	private Action<string> m_SuccessCallback; // 0x160
	public int m_TargetPlanIndex; // 0x168
	public uint m_TargetSlot; // 0x16C
	private bool m_IngnoreShowRewardPop; // 0x170
	private EInventory.CurrencyType m_CurrencyType; // 0x174

	// Methods

	// RVA: 0x23CAFB0 Offset: 0x23CAFB0 VA: 0x23CAFB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x23CB05C Offset: 0x23CB05C VA: 0x23CB05C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23CB31C Offset: 0x23CB31C VA: 0x23CB31C
	private void OnGemsPurchaseBtnClick() { }

	// RVA: 0x23CB454 Offset: 0x23CB454 VA: 0x23CB454
	private void OnGoldPurchaseBtnClick() { }

	// RVA: 0x23CB384 Offset: 0x23CB384 VA: 0x23CB384
	private void PurchaseItem() { }

	// RVA: 0x23CB4BC Offset: 0x23CB4BC VA: 0x23CB4BC
	private void Purchase() { }

	// RVA: 0x23CB700 Offset: 0x23CB700 VA: 0x23CB700
	public void RefreshData(StoreDesc storeDesc, bool showVoucherContainer = false, bool isOffer = false, bool enableInput = false, int maxCount = 0, int defaultValue = 1, Action<string> successCallback, bool inputExceedNotify = false, bool isQuickPurchase = false, bool forceShowMaxBtn = false, bool showSpecialConfirmCon = false, int targetPlanIndex = -1, uint targetSlot = 0, bool canOverflow = false, bool ingnoreRewardWnd = false) { }

	[IDTag(0)]
	// RVA: 0x23CBC18 Offset: 0x23CBC18 VA: 0x23CBC18
	public void SetUIData(BaseItemInfo baseItemInfo, uint coinsPrice, uint gemsprice, EventDelegate onPurchase, bool showVoucherContainer = false, int defaultCount = 1, bool showSpecialConfirmCon = false) { }

	[IDTag(1)]
	// RVA: 0x23CC2B0 Offset: 0x23CC2B0 VA: 0x23CC2B0
	public void SetUIData(string itemName, ResourceID image, uint quality, EInventory.CurrencyType currencyType = 1, uint price = 0, EventDelegate onPurchase, bool showVoucherContainer = false, bool showSpecialConfirmCon = false) { }

	// RVA: 0x23CBD18 Offset: 0x23CBD18 VA: 0x23CBD18
	private void SetPriceData(EventDelegate onPurchase, int defaultCount = 1) { }

	// RVA: 0x23CC448 Offset: 0x23CC448 VA: 0x23CC448
	public void RefreshGoToDiscountView(bool isShowMysteryMall, bool isShowLuckyWheel) { }

	// RVA: 0x23CC93C Offset: 0x23CC93C VA: 0x23CC93C
	public void OnGoToDiscountBtnClick() { }

	// RVA: 0x23CCA64 Offset: 0x23CCA64 VA: 0x23CCA64
	public void .ctor() { }

	// RVA: 0x23CCA7C Offset: 0x23CCA7C VA: 0x23CCA7C
	public void <>iFixBaseProxy_OnUIInit() { }
}
