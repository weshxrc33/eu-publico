// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisPurchaseConfirmWndController : UIGachaPurchaseConfirmWndController // TypeDefIndex: 17139
{

	// Fields
	private UIModelIchis m_ModelIchis; // 0x128
	private uint m_IchisChestId; // 0x130
	private uint m_IchisChestSubId; // 0x134
	private int m_IchisMultiLevel; // 0x138

	// Methods

	// RVA: 0x20DFB08 Offset: 0x20DFB08 VA: 0x20DFB08
	public static ResourceID GetResourceID() { }

	// RVA: 0x20DFBB4 Offset: 0x20DFBB4 VA: 0x20DFBB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20DFC78 Offset: 0x20DFC78 VA: 0x20DFC78
	public void RefreshIchisData(bool isRepurchase, uint chestId, uint chestSubId, int multiLevel, UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x20DFD34 Offset: 0x20DFD34 VA: 0x20DFD34 Slot: 79
	protected override EInventory.CurrencyType GetCurrencyType(uint chestID) { }

	// RVA: 0x20DFDD8 Offset: 0x20DFDD8 VA: 0x20DFDD8 Slot: 80
	protected override uint GetCurrentPrice(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x20DFF50 Offset: 0x20DFF50 VA: 0x20DFF50 Slot: 81
	protected override bool IsForceGemDisplay(uint chestID) { }

	// RVA: 0x20DFFB4 Offset: 0x20DFFB4 VA: 0x20DFFB4 Slot: 82
	protected override void RefreshMixedPayment(uint chestID, EInventory.CurrencyType currencyType) { }

	// RVA: 0x20E0208 Offset: 0x20E0208 VA: 0x20E0208 Slot: 86
	protected override bool GetMixedCouponPrice(uint chestID, uint exchangeType, out uint couponCnt, out uint price) { }

	// RVA: 0x20E030C Offset: 0x20E030C VA: 0x20E030C Slot: 88
	protected override void ShowDrawInfo() { }

	// RVA: 0x20E05A8 Offset: 0x20E05A8 VA: 0x20E05A8 Slot: 89
	protected override void RefreshIcon() { }

	// RVA: 0x20E0704 Offset: 0x20E0704 VA: 0x20E0704 Slot: 90
	protected override void DoPurchase() { }

	// RVA: 0x20E0828 Offset: 0x20E0828 VA: 0x20E0828
	public void .ctor() { }

	// RVA: 0x20E08B0 Offset: 0x20E08B0 VA: 0x20E08B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20E08B8 Offset: 0x20E08B8 VA: 0x20E08B8
	public EInventory.CurrencyType <>iFixBaseProxy_GetCurrencyType(uint P0) { }

	// RVA: 0x20E08C0 Offset: 0x20E08C0 VA: 0x20E08C0
	public uint <>iFixBaseProxy_GetCurrentPrice(uint P0, UIModelGacha.GachaDrawType P1) { }

	// RVA: 0x20E08C8 Offset: 0x20E08C8 VA: 0x20E08C8
	public bool <>iFixBaseProxy_IsForceGemDisplay(uint P0) { }

	// RVA: 0x20E08D0 Offset: 0x20E08D0 VA: 0x20E08D0
	public void <>iFixBaseProxy_RefreshMixedPayment(uint P0, EInventory.CurrencyType P1) { }

	// RVA: 0x20E08D8 Offset: 0x20E08D8 VA: 0x20E08D8
	public bool <>iFixBaseProxy_GetMixedCouponPrice(uint P0, uint P1, out uint P2, out uint P3) { }

	// RVA: 0x20E08E0 Offset: 0x20E08E0 VA: 0x20E08E0
	public void <>iFixBaseProxy_ShowDrawInfo() { }

	// RVA: 0x20E08E8 Offset: 0x20E08E8 VA: 0x20E08E8
	public void <>iFixBaseProxy_RefreshIcon() { }

	// RVA: 0x20E08F0 Offset: 0x20E08F0 VA: 0x20E08F0
	public void <>iFixBaseProxy_DoPurchase() { }
}
