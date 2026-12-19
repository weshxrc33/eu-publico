// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedPurchaseConfirmWndController : UIPopupWindowController // TypeDefIndex: 16567
{

	// Fields
	private UIDrawShopUnlimitedPurchaseConfirmWndView m_View; // 0xF0
	private UIModelDrawShop m_ModelDrawShop; // 0xF8
	private UIModelPrime m_ModelPrime; // 0x100
	private UIModelInventory m_ModelInventory; // 0x108
	private UIPrimePiggyBankNoticeController m_PiggyBankNotice; // 0x110
	private List<UIStandardItemMiniController> m_ItemCtrlList; // 0x118
	private UIStandardItemMAXBController m_SingleItemCtrl; // 0x120
	private uint m_ChestId; // 0x128
	private UIModelDrawShop.EDrawShopDrawType m_DrawType; // 0x12C
	private UIModelDrawShop.EDrawShopBuyBtnState m_BuyBtnState; // 0x130
	private bool m_IsSingleDraw; // 0x134
	private Action<bool> m_PurchaseCallback; // 0x138
	private uint m_MixedCouponCost; // 0x140
	private uint m_MixedCurrencyCost; // 0x144
	private uint m_SelectedItemIndex; // 0x148
	private bool m_IsRefreshingToggleValue; // 0x14C
	private const string DIAMOND_ICON = "UI_Icon_bigdiamond";
	private const string CLICK_LOG_NO_SHOW_CONFIRM_CHECK = "NoShowConfirmCheck";
	private const string CLICK_LOG_NO_SHOW_CONFIRM_UNCHECK = "NoShowConfirmUncheck";
	private const string CLICK_LOG_NO_SHOW_DRAW_ANIMATION_CHECK = "NoShowDrawAnimationCheck";
	private const string CLICK_LOG_NO_SHOW_DRAW_ANIMATION_UNCHECK = "NoShowDrawAnimationUncheck";

	// Methods

	// RVA: 0x1E2F294 Offset: 0x1E2F294 VA: 0x1E2F294
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E2F340 Offset: 0x1E2F340 VA: 0x1E2F340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E2F7EC Offset: 0x1E2F7EC VA: 0x1E2F7EC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1E2F8FC Offset: 0x1E2F8FC VA: 0x1E2F8FC
	public void RefreshUIData(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, uint selectedItemIndex = 0, UIModelDrawShop.EDrawShopBuyBtnState buyBtnState = 0, Action<bool> callback, uint mixedCouponCost = 0, uint mixedCurrencyCost = 0) { }

	// RVA: 0x1E309D8 Offset: 0x1E309D8 VA: 0x1E309D8
	private void RefreshItemList() { }

	// RVA: 0x1E31310 Offset: 0x1E31310 VA: 0x1E31310
	private List<BaseItemInfo> GetDrawItemInfoList() { }

	[IDTag(0)]
	// RVA: 0x1E31724 Offset: 0x1E31724 VA: 0x1E31724
	private BaseItemInfo GetItemInfoByGoodsId(UIModelDrawShop.DrawShopWheelContentData wheelData, uint goodsId) { }

	[IDTag(1)]
	// RVA: 0x1E3191C Offset: 0x1E3191C VA: 0x1E3191C
	private BaseItemInfo GetItemInfoByGoodsId(UIModelDrawShop.DrawShopTowerContentData towerData, uint goodsId) { }

	// RVA: 0x1E310B0 Offset: 0x1E310B0 VA: 0x1E310B0
	private void ClearItemControllers() { }

	// RVA: 0x1E30068 Offset: 0x1E30068 VA: 0x1E30068
	private bool IsCouponOnlyState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E30468 Offset: 0x1E30468 VA: 0x1E30468
	private bool IsMixedState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E31B54 Offset: 0x1E31B54 VA: 0x1E31B54
	private bool IsCurrencyPaymentState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E31C00 Offset: 0x1E31C00 VA: 0x1E31C00
	private int GetExchangeIndex(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E300D0 Offset: 0x1E300D0 VA: 0x1E300D0
	private void ShowCouponOnlyPayment(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E304D0 Offset: 0x1E304D0 VA: 0x1E304D0
	private void ShowMixedPayment(uint chestId, UIModelDrawShop.EDrawShopBuyBtnState state, UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x1E30748 Offset: 0x1E30748 VA: 0x1E30748
	private void ShowCurrencyPayment(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x1E2FE60 Offset: 0x1E2FE60 VA: 0x1E2FE60
	private bool PaysWithGems(UIModelDrawShop.EDrawShopBuyBtnState state, UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x1E2FEF4 Offset: 0x1E2FEF4 VA: 0x1E2FEF4
	private bool UsePrimeGemsPayment(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state, UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x1E32278 Offset: 0x1E32278 VA: 0x1E32278
	private uint GetGemCost(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E30244 Offset: 0x1E30244 VA: 0x1E30244
	private void ShowPrimeGemsPayment(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E32358 Offset: 0x1E32358 VA: 0x1E32358
	private void ShowCouponPrimeGemsPayment(uint chestId, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1E32768 Offset: 0x1E32768 VA: 0x1E32768
	private void SetMixed3TicketIcon(uint chestId, int exchangeIndex) { }

	// RVA: 0x1E326D0 Offset: 0x1E326D0 VA: 0x1E326D0
	private void SplitGemCost(uint gemCost, out int primeUsed, out int diamondUsed) { }

	// RVA: 0x1E3220C Offset: 0x1E3220C VA: 0x1E3220C
	private int GetUsablePrimeGems() { }

	// RVA: 0x1E30ED8 Offset: 0x1E30ED8 VA: 0x1E30ED8
	private void RefreshPiggyBankNotice(bool paysWithGems) { }

	// RVA: 0x1E31C6C Offset: 0x1E31C6C VA: 0x1E31C6C
	private uint GetTicketCost(uint chestId, UIModelDrawShop.EDrawShopDrawType drawType, int exchangeIndex = 1) { }

	// RVA: 0x1E31D20 Offset: 0x1E31D20 VA: 0x1E31D20
	private void SetTicketIcon(uint chestId, int exchangeIndex = 1) { }

	// RVA: 0x1E31EE8 Offset: 0x1E31EE8 VA: 0x1E31EE8
	private void SetMixedTicketIcon(uint chestId, int exchangeIndex) { }

	// RVA: 0x1E320B0 Offset: 0x1E320B0 VA: 0x1E320B0
	private void SetMixedCurrencyIcon(UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x1E328CC Offset: 0x1E328CC VA: 0x1E328CC
	private void OnPurchaseBtnClick() { }

	// RVA: 0x1E32ABC Offset: 0x1E32ABC VA: 0x1E32ABC
	private bool OnPurchaseBtnClickByEnter() { }

	// RVA: 0x1E32B1C Offset: 0x1E32B1C VA: 0x1E32B1C
	private void OnNoShowBtnClick() { }

	// RVA: 0x1E308B4 Offset: 0x1E308B4 VA: 0x1E308B4
	private void RefreshNoShowAnimationToggle() { }

	// RVA: 0x1E32CC0 Offset: 0x1E32CC0 VA: 0x1E32CC0
	private void SetNoShowAnimationToggleVisible(bool visible) { }

	// RVA: 0x1E32DCC Offset: 0x1E32DCC VA: 0x1E32DCC
	private GameObject GetNoShowAnimationToggleRoot() { }

	// RVA: 0x1E32F6C Offset: 0x1E32F6C VA: 0x1E32F6C
	private void OnNoShowAnimationToggleClick() { }

	// RVA: 0x1E33188 Offset: 0x1E33188 VA: 0x1E33188
	private void OnCloseClick() { }

	// RVA: 0x1E332B0 Offset: 0x1E332B0 VA: 0x1E332B0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E33314 Offset: 0x1E33314 VA: 0x1E33314 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E33418 Offset: 0x1E33418 VA: 0x1E33418
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E334A4 Offset: 0x1E334A4 VA: 0x1E334A4
	private void <OnPurchaseBtnClick>b__50_0(bool success) { }

	// RVA: 0x1E334C0 Offset: 0x1E334C0 VA: 0x1E334C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E334C8 Offset: 0x1E334C8 VA: 0x1E334C8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1E334D0 Offset: 0x1E334D0 VA: 0x1E334D0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1E334D8 Offset: 0x1E334D8 VA: 0x1E334D8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
