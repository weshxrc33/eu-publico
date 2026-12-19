// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTDMLikeEquipItemController : UIBaseController // TypeDefIndex: 22112
{

	// Fields
	private UIHudInGameShopItemViewExt m_View; // 0xB0
	private TDMLikeShopConfigData m_Data; // 0xB8
	private bool m_Selected; // 0xC0
	private uint m_Price; // 0xC4
	private uint m_LimitCnt; // 0xC8
	private uint m_PurchaseCnt; // 0xCC

	// Methods

	// RVA: 0x3930A9C Offset: 0x3930A9C VA: 0x3930A9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3930B48 Offset: 0x3930B48 VA: 0x3930B48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3931064 Offset: 0x3931064 VA: 0x3931064 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39313B4 Offset: 0x39313B4 VA: 0x39313B4
	private void Update() { }

	// RVA: 0x3931504 Offset: 0x3931504 VA: 0x3931504
	private void OnItemBtnClick() { }

	// RVA: 0x3931674 Offset: 0x3931674 VA: 0x3931674
	public void SetUIData(TDMLikeShopConfigData data) { }

	// RVA: 0x3931D34 Offset: 0x3931D34 VA: 0x3931D34
	private void RefreshPrice(int playerCoin) { }

	// RVA: 0x3931A8C Offset: 0x3931A8C VA: 0x3931A8C
	private void CheckLimitation() { }

	// RVA: 0x3931DB0 Offset: 0x3931DB0 VA: 0x3931DB0
	private uint GetLimitCount() { }

	// RVA: 0x3931E80 Offset: 0x3931E80 VA: 0x3931E80
	private void OnItemPurchased(UiHudCsshopItemPurchasedContext ctx) { }

	// RVA: 0x39318E4 Offset: 0x39318E4 VA: 0x39318E4
	private void CheckPriceValid() { }

	// RVA: 0x3931A38 Offset: 0x3931A38 VA: 0x3931A38
	private void CheckItemsValid() { }

	// RVA: 0x3931F54 Offset: 0x3931F54 VA: 0x3931F54
	private void OnItemSelected(uint itemId) { }

	// RVA: 0x39315F4 Offset: 0x39315F4 VA: 0x39315F4
	private void SetSelected(bool v) { }

	// RVA: 0x3931FEC Offset: 0x3931FEC VA: 0x3931FEC
	private void OnCoinChanged(int data) { }

	// RVA: 0x393205C Offset: 0x393205C VA: 0x393205C
	private void OnPurchaseSuccess(UiCspurchaseSuccessContext data) { }

	// RVA: 0x3932158 Offset: 0x3932158 VA: 0x3932158
	private void HandlePurchasedPkgs(List<MIJNAINKCED> pkgs) { }

	// RVA: 0x3932298 Offset: 0x3932298 VA: 0x3932298
	public void .ctor() { }

	// RVA: 0x3932320 Offset: 0x3932320 VA: 0x3932320
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3932328 Offset: 0x3932328 VA: 0x3932328
	public void <>iFixBaseProxy_OnUIDestory() { }
}
