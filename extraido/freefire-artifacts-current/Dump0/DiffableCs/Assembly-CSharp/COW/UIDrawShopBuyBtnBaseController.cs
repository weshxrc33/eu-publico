// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public abstract class UIDrawShopBuyBtnBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16494
{

	// Fields
	private const string JackpotOwnedConfirmButtonTextKey = "T_55_ZT_GACHA_CONFIRM_PURCHASE";
	protected UIDrawShopBuyBtnBaseViewSetting m_ViewSetting; // 0xB0
	protected UIModelDrawShop m_ModelDrawShop; // 0xB8
	protected UIModelInventory m_ModelInventory; // 0xC0
	protected UIModelPrime m_ModelPrime; // 0xC8
	protected const string DIAMOND_CURRENCY_ICON = "UI_Icon_bigdiamond";
	protected uint m_CurrentChestId; // 0xD0
	protected bool m_IsInPurchaseFlow; // 0xD4
	protected UIModelDrawShop.DrawShopUniversalData m_CachedUniversalData; // 0xD8
	protected UIModelDrawShop.DrawShopContentDataBase m_CachedContentData; // 0xE0
	private Vector3 m_OriginalSingleBtnPos; // 0xE8
	private Vector3 m_OriginalMultiBtnPos; // 0xF4
	private Vector3 m_OriginalSingleDiscountTagPos; // 0x100
	private Vector3 m_OriginalMultiDiscountTagPos; // 0x10C
	private GameObject m_SingleBuyBtnVFX; // 0x118
	private GameObject m_MultiBuyBtnVFX; // 0x120

	// Methods

	//  Slot: 58
	protected abstract void InitViewSetting();

	// RVA: 0x1DE085C Offset: 0x1DE085C VA: 0x1DE085C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1DE0E44 Offset: 0x1DE0E44 VA: 0x1DE0E44 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1DE0EC8 Offset: 0x1DE0EC8 VA: 0x1DE0EC8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1DE11AC Offset: 0x1DE11AC VA: 0x1DE11AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1DE09F0 Offset: 0x1DE09F0 VA: 0x1DE09F0
	private void RegisterButtonEvents() { }

	// RVA: 0x1DE0C70 Offset: 0x1DE0C70 VA: 0x1DE0C70
	private void CacheOriginalUIInfo() { }

	// RVA: 0x1DE0FB4 Offset: 0x1DE0FB4 VA: 0x1DE0FB4
	public void RefreshBtnState(uint chestId) { }

	// RVA: 0x1DE15F4 Offset: 0x1DE15F4 VA: 0x1DE15F4 Slot: 59
	protected virtual bool LoadAndCacheData() { }

	// RVA: 0x1DE1774 Offset: 0x1DE1774 VA: 0x1DE1774
	protected UIModelDrawShop.DrawShopUniversalData GetCachedUniversalData() { }

	// RVA: 0x1DE17CC Offset: 0x1DE17CC VA: 0x1DE17CC
	protected UIModelDrawShop.DrawShopContentDataBase GetCachedContentData() { }

	// RVA: 0x1DE1824 Offset: 0x1DE1824 VA: 0x1DE1824
	public void SetExitPurchaseState() { }

	// RVA: 0x1DE187C Offset: 0x1DE187C VA: 0x1DE187C
	public bool IsInPurchaseFlow() { }

	// RVA: 0x1DE18D4 Offset: 0x1DE18D4 VA: 0x1DE18D4
	protected bool ShouldConfirmJackpotOwned(bool isRepurchase) { }

	// RVA: 0x1DE1968 Offset: 0x1DE1968 VA: 0x1DE1968
	protected void ShowJackpotOwnedConfirmWnd(Action onConfirm) { }

	// RVA: 0x1DE1C00 Offset: 0x1DE1C00 VA: 0x1DE1C00
	protected void OnSingleBuyClick() { }

	// RVA: 0x1DE1DBC Offset: 0x1DE1DBC VA: 0x1DE1DBC
	protected void OnMultiBuyClick() { }

	// RVA: 0x1DE1F78 Offset: 0x1DE1F78 VA: 0x1DE1F78 Slot: 60
	public virtual void OnSingleBuy(bool isRepurchase) { }

	// RVA: 0x1DE22E4 Offset: 0x1DE22E4 VA: 0x1DE22E4 Slot: 61
	public virtual void OnMultiBuy(bool isRepurchase) { }

	// RVA: 0x1DE2510 Offset: 0x1DE2510 VA: 0x1DE2510 Slot: 62
	protected virtual UIModelDrawShop.EDrawShopBuyBtnState CalcBuyBtnState(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DE2214 Offset: 0x1DE2214 VA: 0x1DE2214
	protected bool IsStateFree(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE227C Offset: 0x1DE227C VA: 0x1DE227C
	protected bool IsStateCouponOnly(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE256C Offset: 0x1DE256C VA: 0x1DE256C
	protected bool IsStateMixed(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE25D4 Offset: 0x1DE25D4 VA: 0x1DE25D4
	protected bool IsStateDiscount(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE21A4 Offset: 0x1DE21A4 VA: 0x1DE21A4
	protected bool IsStateNeedCurrency(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE2644 Offset: 0x1DE2644 VA: 0x1DE2644 Slot: 63
	protected virtual bool CheckCurrencyEnough(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE2778 Offset: 0x1DE2778 VA: 0x1DE2778 Slot: 64
	protected virtual bool CheckCouponEnough(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DE27D8 Offset: 0x1DE27D8 VA: 0x1DE27D8 Slot: 65
	protected virtual bool CalcMixedPurchaseInfo(UIModelDrawShop.EDrawShopDrawType drawType, int exchangeIndex, out uint couponDrawCount, out uint couponCost, out uint currencyCost) { }

	// RVA: 0x1DE13A8 Offset: 0x1DE13A8 VA: 0x1DE13A8
	private void RefreshSingleBuyBtn(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE2B2C Offset: 0x1DE2B2C VA: 0x1DE2B2C
	private void ResetSingleBtnState() { }

	// RVA: 0x1DE3290 Offset: 0x1DE3290 VA: 0x1DE3290
	private void ShowSingleFreeBuyUI() { }

	// RVA: 0x1DE343C Offset: 0x1DE343C VA: 0x1DE343C
	private void ShowSingleCouponBuyUI(UIModelDrawShop.DrawShopUniversalData universalData, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE39D0 Offset: 0x1DE39D0 VA: 0x1DE39D0 Slot: 66
	protected virtual void ShowSingleNormalBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DE3C78 Offset: 0x1DE3C78 VA: 0x1DE3C78 Slot: 67
	protected virtual UIDrawShopBuyBtnBaseController.DiscountDisplayInfo GetDiscountDisplayInfo(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DE3DEC Offset: 0x1DE3DEC VA: 0x1DE3DEC Slot: 68
	protected virtual void ShowSingleDiscountBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DE4594 Offset: 0x1DE4594 VA: 0x1DE4594
	private void ShowSingleLimitInfo(uint totalCount, int usedCount, UIModelDrawShop.EDrawShopDiscountType discountType) { }

	// RVA: 0x1DE4894 Offset: 0x1DE4894 VA: 0x1DE4894 Slot: 69
	protected virtual void RefreshMultiBuyBtn(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE55F8 Offset: 0x1DE55F8 VA: 0x1DE55F8 Slot: 70
	protected virtual void UpdateSingleBuyLabel() { }

	// RVA: 0x1DE5720 Offset: 0x1DE5720 VA: 0x1DE5720 Slot: 71
	protected virtual void UpdateMultiBuyLabel() { }

	// RVA: 0x1DE4ACC Offset: 0x1DE4ACC VA: 0x1DE4ACC
	public void ResetMultiBtnState() { }

	// RVA: 0x1DE52F4 Offset: 0x1DE52F4 VA: 0x1DE52F4
	private void ShowMultiCouponBuyUI(UIModelDrawShop.DrawShopUniversalData universalData, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE5B54 Offset: 0x1DE5B54 VA: 0x1DE5B54 Slot: 72
	protected virtual void ShowMultiNormalBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DE5D98 Offset: 0x1DE5D98 VA: 0x1DE5D98 Slot: 73
	protected virtual void ShowMultiMixedBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DE624C Offset: 0x1DE624C VA: 0x1DE624C Slot: 74
	protected virtual void ShowMultiDiscountBuyUI(UIModelDrawShop.DrawShopUniversalData universalData) { }

	// RVA: 0x1DE6A44 Offset: 0x1DE6A44 VA: 0x1DE6A44
	private void ShowMultiLimitInfo(uint totalCount, int usedCount, UIModelDrawShop.EDrawShopDiscountType discountType) { }

	// RVA: 0x1DE2878 Offset: 0x1DE2878 VA: 0x1DE2878
	private void UpdateFreeCountdownLabel(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE6D44 Offset: 0x1DE6D44 VA: 0x1DE6D44
	private bool WillShowSingleLimitContainer(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE6EFC Offset: 0x1DE6EFC VA: 0x1DE6EFC Slot: 75
	protected virtual void ApplySingleBtnSkin() { }

	// RVA: 0x1DE6F50 Offset: 0x1DE6F50 VA: 0x1DE6F50 Slot: 76
	protected virtual void ApplyMultiBtnSkin() { }

	// RVA: 0x1DE6FA4 Offset: 0x1DE6FA4 VA: 0x1DE6FA4 Slot: 77
	protected virtual void ApplySingleBtnSkinByState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE7000 Offset: 0x1DE7000 VA: 0x1DE7000 Slot: 78
	protected virtual void ApplyMultiBtnSkinByState(UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE705C Offset: 0x1DE705C VA: 0x1DE705C Slot: 79
	protected virtual void ResetSingleBtnSkin() { }

	// RVA: 0x1DE70B0 Offset: 0x1DE70B0 VA: 0x1DE70B0 Slot: 80
	protected virtual void ResetMultiBtnSkin() { }

	// RVA: 0x1DE36C4 Offset: 0x1DE36C4 VA: 0x1DE36C4
	private void ResetSingleDiscountTagAnim() { }

	// RVA: 0x1DE5848 Offset: 0x1DE5848 VA: 0x1DE5848
	private void ResetMultiDiscountTagAnim() { }

	// RVA: 0x1DE7104 Offset: 0x1DE7104 VA: 0x1DE7104
	private void ApplySingleDiscountTagAnim(UIModelDrawShop.DrawShopChangeSkinDesc skinDesc) { }

	// RVA: 0x1DE72A4 Offset: 0x1DE72A4 VA: 0x1DE72A4
	private void ApplyMultiDiscountTagAnim(UIModelDrawShop.DrawShopChangeSkinDesc skinDesc) { }

	// RVA: 0x1DE7444 Offset: 0x1DE7444 VA: 0x1DE7444
	private void ApplySingleBtnVFX(UIModelDrawShop.DrawShopChangeSkinDesc skinDesc) { }

	// RVA: 0x1DE75D4 Offset: 0x1DE75D4 VA: 0x1DE75D4
	private void ApplyMultiBtnVFX(UIModelDrawShop.DrawShopChangeSkinDesc skinDesc) { }

	// RVA: 0x1DE38D0 Offset: 0x1DE38D0 VA: 0x1DE38D0
	private void DestroySingleBtnVFX() { }

	// RVA: 0x1DE5A54 Offset: 0x1DE5A54 VA: 0x1DE5A54
	private void DestroyMultiBtnVFX() { }

	// RVA: 0x1DE1348 Offset: 0x1DE1348 VA: 0x1DE1348
	private void DestroyVFX() { }

	// RVA: 0x1DE7764 Offset: 0x1DE7764 VA: 0x1DE7764 Slot: 81
	protected virtual void PurchaseSingle(bool isRepurchase) { }

	// RVA: 0x1DE77C0 Offset: 0x1DE77C0 VA: 0x1DE77C0 Slot: 82
	protected virtual void PurchaseMulti(bool isRepurchase) { }

	// RVA: 0x1DE781C Offset: 0x1DE781C VA: 0x1DE781C Slot: 83
	protected virtual void OnPurchaseSuccess(bool isRepurchase) { }

	// RVA: 0x1DE7884 Offset: 0x1DE7884 VA: 0x1DE7884 Slot: 84
	protected virtual void OnPurchaseFailed() { }

	// RVA: 0x1DE78DC Offset: 0x1DE78DC VA: 0x1DE78DC Slot: 85
	protected virtual void ShowInsufficientCurrencyHint(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE7A70 Offset: 0x1DE7A70 VA: 0x1DE7A70 Slot: 86
	protected virtual uint GetRequiredCurrency(UIModelDrawShop.EDrawShopDrawType drawType, UIModelDrawShop.EDrawShopBuyBtnState state) { }

	// RVA: 0x1DE7AF4 Offset: 0x1DE7AF4 VA: 0x1DE7AF4 Slot: 87
	protected virtual void OnCouponInsufficient(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DE3BAC Offset: 0x1DE3BAC VA: 0x1DE3BAC
	protected string GetCurrencyIconName(UIModelDrawShop.EDrawShopCoinType coinType) { }

	// RVA: 0x1DE7B50 Offset: 0x1DE7B50 VA: 0x1DE7B50 Slot: 88
	protected virtual string GetCouponIconName(uint itemId) { }

	// RVA: 0x1DE7BE4 Offset: 0x1DE7BE4 VA: 0x1DE7BE4 Slot: 89
	protected virtual ResourceID GetCouponIconResourceId(uint itemId) { }

	// RVA: 0x1DE7CEC Offset: 0x1DE7CEC VA: 0x1DE7CEC Slot: 90
	protected virtual void OnRefreshBuyBtn() { }

	// RVA: 0x1DE7D40 Offset: 0x1DE7D40 VA: 0x1DE7D40 Slot: 91
	protected virtual void RefreshPrimeGemsCurrencyIcon() { }

	// RVA: 0x1DE7EA0 Offset: 0x1DE7EA0 VA: 0x1DE7EA0
	protected bool HasUsablePrimeGems() { }

	// RVA: 0x1DE80A4 Offset: 0x1DE80A4 VA: 0x1DE80A4
	protected int GetUsablePrimeGems() { }

	// RVA: 0x1DE8110 Offset: 0x1DE8110 VA: 0x1DE8110
	protected bool IsPrimeGemsEnough(UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DE7F4C Offset: 0x1DE7F4C VA: 0x1DE7F4C
	protected void RefreshPrimeGemsIcon(UISprite icon, UIModelDrawShop.EDrawShopDrawType drawType) { }

	// RVA: 0x1DE8210 Offset: 0x1DE8210 VA: 0x1DE8210
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1DE8298 Offset: 0x1DE8298 VA: 0x1DE8298
	private void <UpdateFreeCountdownLabel>b__62_0() { }

	// RVA: 0x1DE82E8 Offset: 0x1DE82E8 VA: 0x1DE82E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1DE82F0 Offset: 0x1DE82F0 VA: 0x1DE82F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected struct DiscountDisplayInfo // TypeDefIndex: 16493
{

	// Fields
	public bool HasDiscount; // 0x0
	public uint Price; // 0x4
	public uint LimitNum; // 0x8
	public int UsedCount; // 0xC
	public UIModelDrawShop.EDrawShopDiscountType DiscountType; // 0x10
}
