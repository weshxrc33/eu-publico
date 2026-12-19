// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2ItemBaseController : UIEasyListItemController // TypeDefIndex: 17713
{

	// Fields
	protected CSSharedItemData m_ItemData; // 0xC8
	protected UIModelMall m_ModelMall; // 0xD0
	protected UIModelGift m_ModelGift; // 0xD8
	protected UIModelRankingItem m_ModelRankingItem; // 0xE0
	protected UIModelLadderMatch m_LadderModel; // 0xE8
	protected CSSharedItemData m_EffectedItemData; // 0xF0
	protected bool m_IsUniqueAndOwned; // 0xF8
	protected bool m_HavePurchaseTimes; // 0xF9
	protected bool m_ReachItemLimitedCount; // 0xFA
	protected uint m_ItemIconGrey; // 0xFC
	protected uint m_ItemIconWhite; // 0x100
	protected bool m_NeedClearCache; // 0x104
	protected bool m_IsItemABReady; // 0x105
	protected bool m_ShowInstallmentInfo; // 0x106
	protected ShowBoostAvatarParams m_ShowBoostAvatarParams; // 0x108
	protected BaseItemInfo m_BaseItemInfo; // 0x110
	private UIStandardItemMAXCItemTagController m_ItemTagController; // 0x118
	protected bool m_NeedRefreshUIOnPreview; // 0x120
	protected UIButton ItemBtn; // 0x128
	protected UIWidget ItemWidget; // 0x130
	protected GameObject NormalContainer; // 0x138
	protected BaseItemView2 BaseInfoView; // 0x140
	protected GameObject HighLightBG; // 0x148
	protected UISprite BG; // 0x150
	protected UISprite BGQualityLine; // 0x158
	protected UISprite SpriteQualityPlus; // 0x160
	protected UISprite SpriteOrangeQualityPlus; // 0x168
	protected GameObject BG_grey; // 0x170
	protected GameObject LimitedTitle; // 0x178
	protected GameObject CountLimitedTitle; // 0x180
	protected GameObject PreviewFemale; // 0x188
	protected GameObject PreviewMale; // 0x190
	protected UISprite Descargar; // 0x198
	protected Transform GoldContainer; // 0x1A0
	protected UILabel GoldPriceLabel; // 0x1A8
	protected Transform DiamondContainer; // 0x1B0
	protected UILabel DiamondPriceLabel; // 0x1B8
	protected Transform ExchangeContainer; // 0x1C0
	protected UILabel ExchangePriceLabel; // 0x1C8
	protected UISprite ExchangeIcon; // 0x1D0
	protected GameObject UniquedTitle; // 0x1D8
	protected GameObject OtherChannelContainer; // 0x1E0
	protected UILabel DiscountTag; // 0x1E8
	protected UISprite RankIcon; // 0x1F0
	protected GameObject DefaultContainer; // 0x1F8
	protected UILabel ClanLevelTitle; // 0x200
	protected Transform ClanDiamondContainer; // 0x208
	protected UILabel ClanDiamondPriceLabel; // 0x210
	protected GameObject OverDueTitle; // 0x218
	protected GameObject Default; // 0x220
	protected UINetworkTexture NetworkTexture; // 0x228
	protected UIGrid PriceContainer; // 0x230
	protected UISprite IPTag; // 0x238
	protected GameObject PreviewCommon; // 0x240
	protected GameObject GemsAndGoldContainer; // 0x248
	protected UILabel DualCurrencyGemsPrice; // 0x250
	protected UILabel DualCurrencyGoldPrice; // 0x258
	protected UILabel OriginalGemsPriceLabel; // 0x260
	protected UILabel OtherChannelTitle; // 0x268
	protected UISprite OtherChannelIcon; // 0x270
	protected Transform ApadtTrans; // 0x278
	protected GameObject PrimeTips; // 0x280
	protected GameObject PrimeLock; // 0x288

	// Methods

	// RVA: 0x23F55D4 Offset: 0x23F55D4 VA: 0x23F55D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23F57BC Offset: 0x23F57BC VA: 0x23F57BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23F58DC Offset: 0x23F58DC VA: 0x23F58DC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x23F5940 Offset: 0x23F5940 VA: 0x23F5940 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x23F59C0 Offset: 0x23F59C0 VA: 0x23F59C0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x23EC760 Offset: 0x23EC760 VA: 0x23EC760 Slot: 64
	protected virtual void SendItemClickEvent() { }

	// RVA: 0x23EE5DC Offset: 0x23EE5DC VA: 0x23EE5DC Slot: 65
	protected virtual void SendClothClickEvent() { }

	// RVA: 0x23F5BA8 Offset: 0x23F5BA8 VA: 0x23F5BA8 Slot: 66
	protected virtual void OnClothItemClick() { }

	// RVA: 0x23EE054 Offset: 0x23EE054 VA: 0x23EE054 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x23F5C7C Offset: 0x23F5C7C VA: 0x23F5C7C Slot: 67
	public virtual void SetHighLightBGState(bool show) { }

	// RVA: 0x23ED4D8 Offset: 0x23ED4D8 VA: 0x23ED4D8
	public void RefreshTag(EInventory.StoreTag tag_type, uint tag_value, ulong expireTime) { }

	// RVA: 0x23F5CF0 Offset: 0x23F5CF0 VA: 0x23F5CF0
	public void HideAllTag(UIStandardItemMAXCItemTagController itemTagCtrl) { }

	// RVA: 0x23EEBB0 Offset: 0x23EEBB0 VA: 0x23EEBB0 Slot: 68
	protected virtual bool CanShowDiscountTag() { }

	// RVA: 0x23EDE78 Offset: 0x23EDE78 VA: 0x23EDE78 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23ECBF8 Offset: 0x23ECBF8 VA: 0x23ECBF8 Slot: 69
	protected virtual void RefreshItemView() { }

	// RVA: 0x23F5F38 Offset: 0x23F5F38 VA: 0x23F5F38
	private void RepositionItemIcon() { }

	// RVA: 0x23EEC70 Offset: 0x23EEC70 VA: 0x23EEC70 Slot: 70
	protected virtual void ResetState() { }

	// RVA: 0x23EC9D4 Offset: 0x23EC9D4 VA: 0x23EC9D4
	protected void InitItemData(uint itemID, uint displayRare = 0) { }

	// RVA: 0x23F608C Offset: 0x23F608C VA: 0x23F608C Slot: 71
	protected virtual void SetLimitedTitleState() { }

	// RVA: 0x23F6170 Offset: 0x23F6170 VA: 0x23F6170 Slot: 72
	protected virtual void SetCountLimitedTitleState() { }

	// RVA: 0x23EDA48 Offset: 0x23EDA48 VA: 0x23EDA48 Slot: 73
	protected virtual void SetUniquedTitleState() { }

	// RVA: 0x23F624C Offset: 0x23F624C VA: 0x23F624C Slot: 74
	protected virtual void SetPreviewTitle() { }

	// RVA: 0x23F641C Offset: 0x23F641C VA: 0x23F641C Slot: 75
	protected virtual void RefrehPrimeItemShowState() { }

	// RVA: 0x23EED58 Offset: 0x23EED58 VA: 0x23EED58 Slot: 76
	public virtual void RefreshItemBGState() { }

	// RVA: 0x23F6568 Offset: 0x23F6568 VA: 0x23F6568
	protected void SetOtherChannelState(StoreDesc storeDesc) { }

	// RVA: 0x23F6788 Offset: 0x23F6788 VA: 0x23F6788
	private void AnimationEventHandler(string data) { }

	// RVA: 0x23EE25C Offset: 0x23EE25C VA: 0x23EE25C Slot: 77
	protected virtual void OnStartToggleMove() { }

	// RVA: 0x23EE7D4 Offset: 0x23EE7D4 VA: 0x23EE7D4 Slot: 78
	protected virtual void OnFinishToggleMove() { }

	// RVA: 0x23EE2B8 Offset: 0x23EE2B8 VA: 0x23EE2B8
	public UIStandardItemMAXCItemTagController GetItemTagCtrl(bool ensureCreated) { }

	// RVA: 0x23F6A14 Offset: 0x23F6A14 VA: 0x23F6A14
	public void .ctor() { }

	// RVA: 0x23F6A30 Offset: 0x23F6A30 VA: 0x23F6A30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23F6A38 Offset: 0x23F6A38 VA: 0x23F6A38
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x23F6A40 Offset: 0x23F6A40 VA: 0x23F6A40
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x23F6A48 Offset: 0x23F6A48 VA: 0x23F6A48
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x23F6A50 Offset: 0x23F6A50 VA: 0x23F6A50
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x23F6A58 Offset: 0x23F6A58 VA: 0x23F6A58
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
