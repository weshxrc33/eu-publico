// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedCardPoolItemController : UIBaseController // TypeDefIndex: 16562
{

	// Fields
	private UIDrawShopUnlimitedCardPoolItemView m_View; // 0xB0
	protected UIModelGacha m_ModelGacha; // 0xB8
	protected UIModelDrawShop m_ModelDrawShop; // 0xC0
	private uint m_DrawShopId; // 0xC8
	private uint m_Index; // 0xCC
	private uint m_GoodsId; // 0xD0
	private BaseItemInfo m_ItemInfo; // 0xD8
	private bool m_IsRemove; // 0xE0
	private bool m_IsRare; // 0xE1
	private UIModelDrawShop.RepeatChangeItemInfo m_RepeatChangeInfo; // 0xE8
	private bool m_IsVoucher2; // 0xF0
	private bool m_IsStateSkinSpritesInited; // 0xF1
	private List<object> m_SelectedSkinSprites; // 0xF8
	private List<object> m_OwnedSkinSprites; // 0x100
	public UIDrawShopUnlimitedCardPoolItemController.ViewSettingData m_ViewSettingData; // 0x108
	private readonly Dictionary<VFXCreateHelper, ResourceID> m_CardPoolVFXResIds; // 0x238

	// Methods

	// RVA: 0x1E29734 Offset: 0x1E29734 VA: 0x1E29734
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E297E0 Offset: 0x1E297E0 VA: 0x1E297E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E29DA0 Offset: 0x1E29DA0 VA: 0x1E29DA0 Slot: 56
	protected virtual void InitViewSettingData() { }

	[IDTag(1)]
	// RVA: 0x1E2A180 Offset: 0x1E2A180 VA: 0x1E2A180
	public void SetViewData(uint drawShopId, uint indexId, uint goodsId, BaseItemInfo itemInfo, bool isRemove, bool isRare) { }

	[IDTag(0)]
	// RVA: 0x1E25700 Offset: 0x1E25700 VA: 0x1E25700
	public void SetViewData(uint drawShopId, uint indexId, uint goodsId, BaseItemInfo itemInfo, bool isRemove, bool isRare, UIModelDrawShop.RepeatChangeItemInfo repeatChangeInfo) { }

	// RVA: 0x1E2A43C Offset: 0x1E2A43C VA: 0x1E2A43C
	private void RefreshCardPoolVFXResources() { }

	// RVA: 0x1E2AC20 Offset: 0x1E2AC20 VA: 0x1E2AC20
	private void ApplyCardPoolVFX(VFXCreateHelper helper, ResourceID resId) { }

	// RVA: 0x1E2A9D8 Offset: 0x1E2A9D8 VA: 0x1E2A9D8
	private ResourceID GetVFXResourceID(string protocolVFXName, string localVFXName) { }

	// RVA: 0x1E2AE0C Offset: 0x1E2AE0C VA: 0x1E2AE0C
	private void ReplayCardPoolVFX(VFXCreateHelper vfxHelper) { }

	// RVA: 0x1E2A784 Offset: 0x1E2A784 VA: 0x1E2A784
	private void RefreshItemDisplay() { }

	// RVA: 0x1E2B96C Offset: 0x1E2B96C VA: 0x1E2B96C Slot: 57
	protected virtual void RefreshQualityBG(uint quality) { }

	// RVA: 0x1E2B0B4 Offset: 0x1E2B0B4 VA: 0x1E2B0B4
	private void RefreshQualityBGCdn(uint quality) { }

	// RVA: 0x1E2BC48 Offset: 0x1E2BC48 VA: 0x1E2BC48
	private string GetQualityBgCdnUrl(uint quality) { }

	// RVA: 0x1E2BF8C Offset: 0x1E2BF8C VA: 0x1E2BF8C
	private string GetWheelQualityBgCdn(DrawShopWheelChangeSkinDesc skinDesc, uint quality) { }

	// RVA: 0x1E2BDEC Offset: 0x1E2BDEC VA: 0x1E2BDEC
	private string GetTowerQualityBgCdn(DrawShopTowerChangeSkinDesc skinDesc, uint quality) { }

	// RVA: 0x1E2B390 Offset: 0x1E2B390 VA: 0x1E2B390
	private void RefreshOwnBgCdn() { }

	// RVA: 0x1E2C12C Offset: 0x1E2C12C VA: 0x1E2C12C
	private string GetOwnBgCdnUrl() { }

	// RVA: 0x1E2B648 Offset: 0x1E2B648 VA: 0x1E2B648
	private void RefreshClaimedStateGetCdn() { }

	// RVA: 0x1E2C2AC Offset: 0x1E2C2AC VA: 0x1E2C2AC
	private string GetClaimedStateGetCdnUrl() { }

	// RVA: 0x1E2A284 Offset: 0x1E2A284 VA: 0x1E2A284
	private void EnsureSkinDataInited() { }

	// RVA: 0x1E2C400 Offset: 0x1E2C400 VA: 0x1E2C400
	private void CacheStateSkinSprites(GameObject container, string[] spriteNameList, List<object> output) { }

	// RVA: 0x1E2C680 Offset: 0x1E2C680 VA: 0x1E2C680
	private bool IsSpriteNameInList(string spriteName, string[] spriteNameList) { }

	// RVA: 0x1E2AF04 Offset: 0x1E2AF04 VA: 0x1E2AF04
	private void RefreshChangeSkinDisplay(uint quality) { }

	// RVA: 0x1E2C834 Offset: 0x1E2C834 VA: 0x1E2C834
	private bool IsBRCardPoolSkin() { }

	// RVA: 0x1E2C8F0 Offset: 0x1E2C8F0 VA: 0x1E2C8F0
	private void RefreshStateSkinSprites(List<object> spriteDataList, bool isBRSkin, string brSpriteName) { }

	// RVA: 0x1E2CB1C Offset: 0x1E2CB1C VA: 0x1E2CB1C
	private string GetBRQualitySpriteName(uint quality) { }

	// RVA: 0x1E2CC64 Offset: 0x1E2CC64 VA: 0x1E2CC64
	private void SetSkinSprite(UISprite sprite, string spriteName) { }

	// RVA: 0x1E2BB90 Offset: 0x1E2BB90 VA: 0x1E2BB90
	private void SetQualitySpriteName(string spriteName) { }

	// RVA: 0x1E2CD28 Offset: 0x1E2CD28 VA: 0x1E2CD28 Slot: 58
	public virtual void RefreshItemState() { }

	// RVA: 0x1E2D1F0 Offset: 0x1E2D1F0 VA: 0x1E2D1F0
	private bool HasRepeatChangeItem() { }

	// RVA: 0x1E2D25C Offset: 0x1E2D25C VA: 0x1E2D25C
	private bool HasRepeatChangeItem2() { }

	// RVA: 0x1E2CF58 Offset: 0x1E2CF58 VA: 0x1E2CF58
	private void RefreshRepeatChangeDisplay(bool isOwned) { }

	// RVA: 0x1E2D324 Offset: 0x1E2D324 VA: 0x1E2D324
	private void SetRepeatChangeVoucherDisplay(uint itemId, uint itemNum) { }

	// RVA: 0x1E2D488 Offset: 0x1E2D488 VA: 0x1E2D488
	private void StartVoucherCarousel() { }

	// RVA: 0x1E2D2C8 Offset: 0x1E2D2C8 VA: 0x1E2D2C8
	private void StopVoucherCarousel() { }

	// RVA: 0x1E29C0C Offset: 0x1E29C0C VA: 0x1E29C0C
	protected void SetVoucherTweenEnabled(bool enabled) { }

	// RVA: 0x1E2D4E4 Offset: 0x1E2D4E4 VA: 0x1E2D4E4
	protected void VoucherCarousel() { }

	// RVA: 0x1E2D638 Offset: 0x1E2D638 VA: 0x1E2D638
	protected void ChangeItemSelectedState(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	// RVA: 0x1E2B900 Offset: 0x1E2B900 VA: 0x1E2B900
	protected void RefreshItemSelectedState(bool isSelected) { }

	// RVA: 0x1E26194 Offset: 0x1E26194 VA: 0x1E26194
	public void ClearSelectedState() { }

	// RVA: 0x1E2D720 Offset: 0x1E2D720 VA: 0x1E2D720
	protected void OnItemBtnClick() { }

	// RVA: 0x1E26D9C Offset: 0x1E26D9C VA: 0x1E26D9C
	public void PlayAnimation() { }

	// RVA: 0x1E28BF0 Offset: 0x1E28BF0 VA: 0x1E28BF0
	public void PlayQuickRefreshVFX() { }

	// RVA: 0x1E2D8A0 Offset: 0x1E2D8A0 VA: 0x1E2D8A0
	private GameObject GetQuickRefreshVFX() { }

	// RVA: 0x1E28D40 Offset: 0x1E28D40 VA: 0x1E28D40
	public void SetMaskActive(bool active) { }

	// RVA: 0x1E2778C Offset: 0x1E2778C VA: 0x1E2778C
	public void SetVisible(bool visible) { }

	// RVA: 0x1E27DD0 Offset: 0x1E27DD0 VA: 0x1E27DD0
	public void PlayEntranceAnimation() { }

	// RVA: 0x1E283A4 Offset: 0x1E283A4 VA: 0x1E283A4
	public void StopAnimationAndReset() { }

	// RVA: 0x1E2DA8C Offset: 0x1E2DA8C VA: 0x1E2DA8C
	protected void OnAnimEvtOccur(string param) { }

	// RVA: 0x1E2D950 Offset: 0x1E2D950 VA: 0x1E2D950
	private void RequestRefreshItem() { }

	// RVA: 0x1E2DBD0 Offset: 0x1E2DBD0 VA: 0x1E2DBD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E2DDDC Offset: 0x1E2DDDC VA: 0x1E2DDDC
	public void .ctor() { }

	// RVA: 0x1E2DF18 Offset: 0x1E2DF18 VA: 0x1E2DF18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E2DF20 Offset: 0x1E2DF20 VA: 0x1E2DF20
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class StateSkinSpriteData // TypeDefIndex: 16560
{

	// Fields
	public UISprite Sprite; // 0x10
	public string OriginalSpriteName; // 0x18

	// Methods

	// RVA: 0x1E2C758 Offset: 0x1E2C758 VA: 0x1E2C758
	public void .ctor(UISprite sprite) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public struct ViewSettingData // TypeDefIndex: 16561
{

	// Fields
	public UIButton ItemBtn; // 0x0
	public BaseItemView2 RewardItem; // 0x8
	public UISprite Sprite; // 0x10
	public GameObject MaxState; // 0x18
	public GameObject OwnState; // 0x20
	public UILabel MaxNumberLabel; // 0x28
	public UILabel OwnLabel; // 0x30
	public Transform BigPrizeVFX; // 0x38
	public VFXCreateHelper BigPrizeVFXHelper; // 0x40
	public Transform ClickVFX; // 0x48
	public UIButton FullScreenPreviewBtn; // 0x50
	public GameObject SelectedContainer; // 0x58
	public Animation Ani; // 0x60
	public AnimEvtForwarderIncludeParam AnimEvtForwarder; // 0x68
	public AnimatedAlpha AnimatedAlpha; // 0x70
	public Transform Pos; // 0x78
	public GameObject ClaimedState; // 0x80
	public GameObject RedDot; // 0x88
	public GameObject Mask; // 0x90
	public GameObject ExchangeVoucher; // 0x98
	public UILabel VoucherCntLabel; // 0xA0
	public TweenAlpha VoucherTweenAlpha; // 0xA8
	public TweenAlphaWatcher VoucherTweenWatcher; // 0xB0
	public UISprite ExchangeItemTopLeftIcon; // 0xB8
	public GameObject UIFX_Saoguang; // 0xC0
	public VFXCreateHelper UIFX_SaoguangVFXHelper; // 0xC8
	public VFXCreateHelper UIFX_BoomVFXHelper; // 0xD0
	public VFXCreateHelper UIFX_GlowVFXHelper; // 0xD8
	public VFXCreateHelper UIFX_SelectVFXHelper; // 0xE0
	public VFXCreateHelper UIFX_DownVFXHelper; // 0xE8
	public UINetworkTexture QualityCDNBG; // 0xF0
	public GameObject QualityCDNBGameObject; // 0xF8
	public GameObject OwnBg; // 0x100
	public GameObject OwnBgCDNGameObject; // 0x108
	public UINetworkTexture OwnBgCDN; // 0x110
	public GameObject ClaimedStateGet; // 0x118
	public GameObject ClaimedStateGetCDNGameObject; // 0x120
	public UINetworkTexture ClaimedStateGetCDN; // 0x128
}
