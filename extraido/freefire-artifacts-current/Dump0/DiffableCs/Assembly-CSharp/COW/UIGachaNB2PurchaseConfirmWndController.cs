// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2PurchaseConfirmWndController : UIPopupWindowController // TypeDefIndex: 14682
{

	// Fields
	private UIGachaNB2PurchaseConfirmWndView m_View; // 0xF0
	private UIModelGacha.GachaDrawType m_DrawType; // 0xF8
	private UIModelGacha m_ModelGacha; // 0x100
	private bool m_IsRepurchase; // 0x108
	private uint m_GachaID; // 0x10C
	private UIGachaBuyBtnController.BuyBtnState m_BuyBtnState; // 0x110
	private static Color GemChestNameColor; // 0x0
	private static Color CoinChestNameColor; // 0x10

	// Properties
	public UIModelGacha.GachaDrawType DrawType { set; }

	// Methods

	// RVA: 0x16AAC38 Offset: 0x16AAC38 VA: 0x16AAC38
	public void set_DrawType(UIModelGacha.GachaDrawType value) { }

	// RVA: 0x16AAC98 Offset: 0x16AAC98 VA: 0x16AAC98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16AB054 Offset: 0x16AB054 VA: 0x16AB054
	public static ResourceID GetResourceID() { }

	// RVA: 0x16AB100 Offset: 0x16AB100 VA: 0x16AB100
	public void RefreshUIData(bool isRepurchase, uint chestID, UIGachaBuyBtnController.BuyBtnState buyBtnState = 0) { }

	// RVA: 0x16AB55C Offset: 0x16AB55C VA: 0x16AB55C
	private bool UsePrimeGemsPayment(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID, EInventory.CurrencyType type) { }

	// RVA: 0x16ABE94 Offset: 0x16ABE94 VA: 0x16ABE94
	private bool PaysWithGems(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID, EInventory.CurrencyType type) { }

	// RVA: 0x16ABF50 Offset: 0x16ABF50 VA: 0x16ABF50
	private uint GetGemCost(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID) { }

	// RVA: 0x16AB628 Offset: 0x16AB628 VA: 0x16AB628
	private void RefreshPrimeGemsPayment(UIGachaBuyBtnController.BuyBtnState buyBtnState, uint chestID) { }

	// RVA: 0x16AC12C Offset: 0x16AC12C VA: 0x16AC12C
	private void RefreshCouponPrimeGemsPayment(uint chestID) { }

	// RVA: 0x16AC084 Offset: 0x16AC084 VA: 0x16AC084
	private bool GetMixedCouponPrice(uint chestID, uint exchangeType, out uint couponCnt, out uint price) { }

	// RVA: 0x16AC3A0 Offset: 0x16AC3A0 VA: 0x16AC3A0
	private void SplitGemCost(uint gemCost, out int primeGemsUsed, out int diamondUsed) { }

	// RVA: 0x16ABDDC Offset: 0x16ABDDC VA: 0x16ABDDC
	private int GetUsablePrimeGems() { }

	// RVA: 0x16ABC50 Offset: 0x16ABC50 VA: 0x16ABC50
	private void SetCDNBG() { }

	// RVA: 0x16AB820 Offset: 0x16AB820 VA: 0x16AB820
	private void ShowDrawInfo() { }

	// RVA: 0x16AC490 Offset: 0x16AC490 VA: 0x16AC490
	private void OnPurchaseBtnClick() { }

	// RVA: 0x16AC6DC Offset: 0x16AC6DC VA: 0x16AC6DC
	private bool OnPurchaseBtnClickByEnter() { }

	// RVA: 0x16AC73C Offset: 0x16AC73C VA: 0x16AC73C
	private void OnNoShowBtnClick() { }

	// RVA: 0x16AC7B4 Offset: 0x16AC7B4 VA: 0x16AC7B4
	private void OnCloseBtnClick() { }

	// RVA: 0x16AC8E8 Offset: 0x16AC8E8 VA: 0x16AC8E8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x16AC944 Offset: 0x16AC944 VA: 0x16AC944 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16ACA48 Offset: 0x16ACA48 VA: 0x16ACA48
	public void .ctor() { }

	// RVA: 0x16ACA50 Offset: 0x16ACA50 VA: 0x16ACA50
	private static void .cctor() { }

	// RVA: 0x16ACAAC Offset: 0x16ACAAC VA: 0x16ACAAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16ACAB4 Offset: 0x16ACAB4 VA: 0x16ACAB4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x16ACABC Offset: 0x16ACABC VA: 0x16ACABC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
