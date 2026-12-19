// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonInAppPurchaseBtnController : UIBaseController // TypeDefIndex: 20185
{

	// Fields
	private const string PERCENT_OFF_FORMAT_STRING = "-{0}%";
	private bool m_Ready; // 0xAA
	private UICommonInAppPurchaseBtnView m_View; // 0xB0

	// Methods

	// RVA: 0x2FAD310 Offset: 0x2FAD310 VA: 0x2FAD310
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FAD3BC Offset: 0x2FAD3BC VA: 0x2FAD3BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FAD6FC Offset: 0x2FAD6FC VA: 0x2FAD6FC
	private void SetPurchasableBackground(bool isPurchasable) { }

	// RVA: 0x2FAD7FC Offset: 0x2FAD7FC VA: 0x2FAD7FC
	private void SetPriceInfoGroup(UICommonInAppPurchaseBtnController.EPriceInfoGroup group) { }

	// RVA: 0x2FAD924 Offset: 0x2FAD924 VA: 0x2FAD924
	private void RefreshDiscountVFX(bool display) { }

	// RVA: 0x2FAD54C Offset: 0x2FAD54C VA: 0x2FAD54C
	private void SetupDefaultState() { }

	// RVA: 0x2FAD9E8 Offset: 0x2FAD9E8 VA: 0x2FAD9E8
	private void SetPurchasePrice(int originalPriceProductID, int discountPriceProductID, string fallbackOriginalPrice, string fallbackDiscountPrice) { }

	// RVA: 0x2FADE50 Offset: 0x2FADE50 VA: 0x2FADE50
	private void SetRebatePercentage(bool hasDiscount, uint rebatePercentage) { }

	// RVA: 0x2FADF7C Offset: 0x2FADF7C VA: 0x2FADF7C
	private bool ValidityCheck(uint rebatePercentage) { }

	// RVA: 0x2FAE0B0 Offset: 0x2FAE0B0 VA: 0x2FAE0B0
	private void SetDepth(int depth) { }

	// RVA: 0x2FAE288 Offset: 0x2FAE288 VA: 0x2FAE288
	private void SetBackgroundWidth(int width) { }

	// RVA: 0x2FAE320 Offset: 0x2FAE320 VA: 0x2FAE320
	private void BindOnPurchaseButtonClick(EventDelegate.Callback onPurchaseBtnClick) { }

	// RVA: 0x2FAE3FC Offset: 0x2FAE3FC VA: 0x2FAE3FC
	public void SetDisableMsgKey(string locKey) { }

	// RVA: 0x2FAE4C8 Offset: 0x2FAE4C8 VA: 0x2FAE4C8
	public void SetViewData(int depth, int width, EventDelegate.Callback onPurchaseBtnClick) { }

	// RVA: 0x2FAE570 Offset: 0x2FAE570 VA: 0x2FAE570
	public void UpdatePurchasePrice(int originalPriceProductID, int discountPriceProductID, uint rebatePercentage, string fallbackOriginalPrice, string fallbackDiscountPrice) { }

	// RVA: 0x2FAE658 Offset: 0x2FAE658 VA: 0x2FAE658
	public void SetButtonDisabled() { }

	// RVA: 0x2FAE6D4 Offset: 0x2FAE6D4 VA: 0x2FAE6D4
	public void .ctor() { }

	// RVA: 0x2FAE75C Offset: 0x2FAE75C VA: 0x2FAE75C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPriceInfoGroup // TypeDefIndex: 20184
{

	// Fields
	public int value__; // 0x0
	public const UICommonInAppPurchaseBtnController.EPriceInfoGroup Disabled = 0;
	public const UICommonInAppPurchaseBtnController.EPriceInfoGroup WithDiscount = 1;
	public const UICommonInAppPurchaseBtnController.EPriceInfoGroup Pending = 2;
	public const UICommonInAppPurchaseBtnController.EPriceInfoGroup WithoutDiscount = 3;
}
