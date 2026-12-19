// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaPurchaseConfirmWndController : UIPopupWindowController // TypeDefIndex: 20741
{

	// Fields
	protected UIGachaPurchaseConfirmWndView m_View; // 0xF0
	protected UIModelGacha.GachaDrawType m_DrawType; // 0xF8
	protected UIModelGacha m_ModelGacha; // 0x100
	protected UIModelPrime m_ModelPrime; // 0x108
	protected bool m_IsRepurchase; // 0x110
	protected uint m_GachaID; // 0x114
	protected UIGachaBuyBtnController.BuyBtnState m_BuyBtnState; // 0x118
	protected bool m_IsCloseByPurchase; // 0x11C
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x120
	private static Color GemChestNameColor; // 0x0
	private static Color CoinChestNameColor; // 0x10
	protected const string DIAMOND_ICON = "UI_Icon_bigdiamond";

	// Properties
	public UIModelGacha.GachaDrawType DrawType { set; }

	// Methods

	// RVA: 0x320D49C Offset: 0x320D49C VA: 0x320D49C
	public void set_DrawType(UIModelGacha.GachaDrawType value) { }

	// RVA: 0x320D4FC Offset: 0x320D4FC VA: 0x320D4FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x320D878 Offset: 0x320D878 VA: 0x320D878 Slot: 78
	protected virtual Type GetViewType() { }

	// RVA: 0x320D940 Offset: 0x320D940 VA: 0x320D940 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x320DA58 Offset: 0x320DA58 VA: 0x320DA58
	public static ResourceID GetResourceID() { }

	// RVA: 0x320DB04 Offset: 0x320DB04 VA: 0x320DB04
	public void RefreshUIData(bool isRepurchase, uint chestID, UIGachaBuyBtnController.BuyBtnState buyBtnState = 0) { }

	// RVA: 0x320E150 Offset: 0x320E150 VA: 0x320E150
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x320E328 Offset: 0x320E328 VA: 0x320E328 Slot: 79
	protected virtual EInventory.CurrencyType GetCurrencyType(uint chestID) { }

	// RVA: 0x320E394 Offset: 0x320E394 VA: 0x320E394 Slot: 80
	protected virtual uint GetCurrentPrice(uint chestID, UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x320E418 Offset: 0x320E418 VA: 0x320E418 Slot: 81
	protected virtual bool IsForceGemDisplay(uint chestID) { }

	// RVA: 0x320E490 Offset: 0x320E490 VA: 0x320E490 Slot: 82
	protected virtual void RefreshMixedPayment(uint chestID, EInventory.CurrencyType currencyType) { }

	// RVA: 0x320DFFC Offset: 0x320DFFC VA: 0x320DFFC
	protected bool UsePrimeGemsPayment(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID, EInventory.CurrencyType type) { }

	// RVA: 0x320E6C4 Offset: 0x320E6C4 VA: 0x320E6C4
	private uint GetGemCost(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID) { }

	// RVA: 0x320DF4C Offset: 0x320DF4C VA: 0x320DF4C
	protected bool PaysWithGems(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID, EInventory.CurrencyType type) { }

	// RVA: 0x320E7D8 Offset: 0x320E7D8 VA: 0x320E7D8 Slot: 83
	protected virtual void RefreshPrimeGemsPayment(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID) { }

	// RVA: 0x320EA70 Offset: 0x320EA70 VA: 0x320EA70 Slot: 84
	protected virtual void RefreshPrimeDiamondPayment(int primeUsed, int diamondUsed) { }

	// RVA: 0x320EB6C Offset: 0x320EB6C VA: 0x320EB6C Slot: 85
	protected virtual void RefreshCouponPrimeGemsPayment(uint chestID) { }

	// RVA: 0x320ED98 Offset: 0x320ED98 VA: 0x320ED98 Slot: 86
	protected virtual bool GetMixedCouponPrice(uint chestID, uint exchangeType, out uint couponCnt, out uint price) { }

	// RVA: 0x320E980 Offset: 0x320E980 VA: 0x320E980
	protected void SplitGemCost(uint gemCost, out int primeGemsUsed, out int diamondUsed) { }

	// RVA: 0x320EE40 Offset: 0x320EE40 VA: 0x320EE40 Slot: 87
	protected virtual int GetUsablePrimeGems() { }

	// RVA: 0x320EEF8 Offset: 0x320EEF8 VA: 0x320EEF8 Slot: 88
	protected virtual void ShowDrawInfo() { }

	// RVA: 0x320F42C Offset: 0x320F42C VA: 0x320F42C Slot: 89
	protected virtual void RefreshIcon() { }

	// RVA: 0x320F6D8 Offset: 0x320F6D8 VA: 0x320F6D8
	private void OnPurchaseBtnClick() { }

	// RVA: 0x320F874 Offset: 0x320F874 VA: 0x320F874 Slot: 90
	protected virtual void DoPurchase() { }

	// RVA: 0x320F9AC Offset: 0x320F9AC VA: 0x320F9AC
	private bool OnPurchaseBtnClickByEnter() { }

	// RVA: 0x320FA14 Offset: 0x320FA14 VA: 0x320FA14
	private void OnNoShowBtnClick() { }

	// RVA: 0x320FA94 Offset: 0x320FA94 VA: 0x320FA94
	private void OnCloseClick() { }

	// RVA: 0x320FBC4 Offset: 0x320FBC4 VA: 0x320FBC4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x320FC98 Offset: 0x320FC98 VA: 0x320FC98 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x320FDA4 Offset: 0x320FDA4 VA: 0x320FDA4
	public void .ctor() { }

	// RVA: 0x320FDAC Offset: 0x320FDAC VA: 0x320FDAC
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x320FE08 Offset: 0x320FE08 VA: 0x320FE08
	private void <RefreshIcon>b__34_0() { }

	// RVA: 0x320FE40 Offset: 0x320FE40 VA: 0x320FE40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x320FE48 Offset: 0x320FE48 VA: 0x320FE48
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x320FE50 Offset: 0x320FE50 VA: 0x320FE50
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x320FE58 Offset: 0x320FE58 VA: 0x320FE58
	public void <>iFixBaseProxy_OnUIDestory() { }
}
