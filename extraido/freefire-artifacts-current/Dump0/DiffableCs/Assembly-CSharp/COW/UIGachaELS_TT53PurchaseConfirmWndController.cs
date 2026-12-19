// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53PurchaseConfirmWndController : UIPopupWindowController // TypeDefIndex: 20622
{

	// Fields
	private UIGachaELS_TT53PurchaseConfirmWndView m_View; // 0xF0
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

	// RVA: 0x3191C00 Offset: 0x3191C00 VA: 0x3191C00
	public void set_DrawType(UIModelGacha.GachaDrawType value) { }

	// RVA: 0x3191C68 Offset: 0x3191C68 VA: 0x3191C68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3192064 Offset: 0x3192064 VA: 0x3192064
	public static ResourceID GetResourceID() { }

	// RVA: 0x3192118 Offset: 0x3192118 VA: 0x3192118
	public void RefreshUIData(bool isRepurchase, uint chestID, UIGachaBuyBtnController.BuyBtnState buyBtnState = 0) { }

	// RVA: 0x3192B10 Offset: 0x3192B10 VA: 0x3192B10
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x31925BC Offset: 0x31925BC VA: 0x31925BC
	private bool PaysWithGems(UIGachaBuyBtnController.BuyBtnState buyBtnState, EInventory.CurrencyType type) { }

	// RVA: 0x3192A80 Offset: 0x3192A80 VA: 0x3192A80
	private void SetCDNBG() { }

	// RVA: 0x3192648 Offset: 0x3192648 VA: 0x3192648
	private void ShowDrawInfo() { }

	// RVA: 0x3192CF0 Offset: 0x3192CF0 VA: 0x3192CF0
	private void OnPurchaseBtnClick() { }

	// RVA: 0x3192F4C Offset: 0x3192F4C VA: 0x3192F4C
	private bool OnPurchaseBtnClickByEnter() { }

	// RVA: 0x3192FB4 Offset: 0x3192FB4 VA: 0x3192FB4
	private void OnNoShowBtnClick() { }

	// RVA: 0x3193034 Offset: 0x3193034 VA: 0x3193034
	private void OnCloseBtnClick() { }

	// RVA: 0x3193170 Offset: 0x3193170 VA: 0x3193170 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3193244 Offset: 0x3193244 VA: 0x3193244 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3193350 Offset: 0x3193350 VA: 0x3193350
	public void .ctor() { }

	// RVA: 0x3193358 Offset: 0x3193358 VA: 0x3193358
	private static void .cctor() { }

	// RVA: 0x31933B4 Offset: 0x31933B4 VA: 0x31933B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31933BC Offset: 0x31933BC VA: 0x31933BC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31933C4 Offset: 0x31933C4 VA: 0x31933C4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
