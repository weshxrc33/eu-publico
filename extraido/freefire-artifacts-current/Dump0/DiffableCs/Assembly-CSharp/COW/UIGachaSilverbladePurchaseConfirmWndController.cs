// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladePurchaseConfirmWndController : UIPopupWindowController // TypeDefIndex: 20761
{

	// Fields
	private UIGachaSilverbladePurchaseConfirmWndView m_View; // 0xF0
	private UIModelGacha.GachaDrawType m_DrawType; // 0xF8
	private UIModelGacha m_ModelGacha; // 0x100
	private UIModelPrime m_ModelPrime; // 0x108
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x110
	private bool m_IsRepurchase; // 0x118
	private uint m_GachaID; // 0x11C
	private UIGachaBuyBtnController.BuyBtnState m_BuyBtnState; // 0x120
	private bool m_IsCloseByPurchase; // 0x124
	private static Color GemChestNameColor; // 0x0
	private static Color CoinChestNameColor; // 0x10

	// Properties
	public UIModelGacha.GachaDrawType DrawType { set; }

	// Methods

	// RVA: 0x3266048 Offset: 0x3266048 VA: 0x3266048
	public void set_DrawType(UIModelGacha.GachaDrawType value) { }

	// RVA: 0x32660B0 Offset: 0x32660B0 VA: 0x32660B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32664AC Offset: 0x32664AC VA: 0x32664AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3266560 Offset: 0x3266560 VA: 0x3266560
	public void RefreshUIData(bool isRepurchase, uint chestID, UIGachaBuyBtnController.BuyBtnState buyBtnState = 0) { }

	// RVA: 0x32672BC Offset: 0x32672BC VA: 0x32672BC
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x3266A78 Offset: 0x3266A78 VA: 0x3266A78
	private bool PaysWithGems(UIGachaBuyBtnController.BuyBtnState buyBtnState, EInventory.CurrencyType type) { }

	// RVA: 0x3266B04 Offset: 0x3266B04 VA: 0x3266B04
	private bool UsePrimeGemsPayment(UIGachaBuyBtnController.BuyBtnState buyBtnState, EInventory.CurrencyType type) { }

	// RVA: 0x326755C Offset: 0x326755C VA: 0x326755C
	private uint GetGemCost(UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x3266C1C Offset: 0x3266C1C VA: 0x3266C1C
	private void RefreshPrimeGemsPayment(UIGachaBuyBtnController.BuyBtnState buyBtnState) { }

	// RVA: 0x326763C Offset: 0x326763C VA: 0x326763C
	private void RefreshCouponPrimeGemsPayment() { }

	// RVA: 0x326785C Offset: 0x326785C VA: 0x326785C
	private void SplitGemCost(uint gemCost, out int primeGemsUsed, out int diamondUsed) { }

	// RVA: 0x326749C Offset: 0x326749C VA: 0x326749C
	private int GetUsablePrimeGems() { }

	// RVA: 0x326722C Offset: 0x326722C VA: 0x326722C
	private void SetCDNBG() { }

	// RVA: 0x3266DF4 Offset: 0x3266DF4 VA: 0x3266DF4
	private void ShowDrawInfo() { }

	// RVA: 0x3267954 Offset: 0x3267954 VA: 0x3267954
	private void OnPurchaseBtnClick() { }

	// RVA: 0x3267BB0 Offset: 0x3267BB0 VA: 0x3267BB0
	private bool OnPurchaseBtnClickByEnter() { }

	// RVA: 0x3267C18 Offset: 0x3267C18 VA: 0x3267C18
	private void OnNoShowBtnClick() { }

	// RVA: 0x3267C98 Offset: 0x3267C98 VA: 0x3267C98
	private void OnCloseBtnClick() { }

	// RVA: 0x3267DD4 Offset: 0x3267DD4 VA: 0x3267DD4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3267EA8 Offset: 0x3267EA8 VA: 0x3267EA8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3267FB4 Offset: 0x3267FB4 VA: 0x3267FB4
	public void .ctor() { }

	// RVA: 0x3267FBC Offset: 0x3267FBC VA: 0x3267FBC
	private static void .cctor() { }

	// RVA: 0x3268018 Offset: 0x3268018 VA: 0x3268018
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3268020 Offset: 0x3268020 VA: 0x3268020
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3268028 Offset: 0x3268028 VA: 0x3268028
	public void <>iFixBaseProxy_OnUIDestory() { }
}
