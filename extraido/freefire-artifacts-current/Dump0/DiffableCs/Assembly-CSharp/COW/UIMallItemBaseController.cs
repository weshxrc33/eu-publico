// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallItemBaseController : UIEasyListItemController // TypeDefIndex: 17652
{

	// Fields
	protected CSSharedItemData m_ItemData; // 0xC8
	protected UIModelMall m_ModelMall; // 0xD0
	protected UIModelGift m_ModelGift; // 0xD8
	protected UIModelRankingItem m_ModelRankingItem; // 0xE0
	protected UIModelLadderMatch m_LadderModel; // 0xE8
	protected CSSharedItemData m_EffectedItemData; // 0xF0
	protected FullScreenAnimParams m_AnimParams; // 0xF8
	protected bool m_IsUniqueAndOwned; // 0x100
	protected bool m_HavePurchaseTimes; // 0x101
	protected uint m_ItemIconGrey; // 0x104
	protected uint m_ItemIconWhite; // 0x108
	protected bool m_NeedClearCache; // 0x10C
	protected bool m_IsItemABReady; // 0x10D
	protected bool m_ShowInstallmentInfo; // 0x10E
	protected ShowBoostAvatarParams m_ShowBoostAvatarParams; // 0x110
	protected BaseItemInfo m_BaseItemInfo; // 0x118
	private UIStandardItemMAXBItemTagController m_ItemTagController; // 0x120
	protected bool m_NeedRefreshUIOnPreview; // 0x128
	protected UIButton ItemBtn; // 0x130
	protected UIWidget ItemWidget; // 0x138
	protected GameObject NormalContainer; // 0x140
	protected BaseItemView2 BaseInfoView; // 0x148
	protected GameObject HighLightBG; // 0x150
	protected UISprite BG; // 0x158
	protected UISprite BGQualityLine; // 0x160
	protected UISprite SpriteQualityPlus; // 0x168
	protected UISprite SpriteOrangeQualityPlus; // 0x170
	protected GameObject BG_grey; // 0x178
	protected GameObject LimitedTitle; // 0x180
	protected GameObject PreviewFemale; // 0x188
	protected GameObject PreviewMale; // 0x190
	protected Transform GoldContainer; // 0x198
	protected UILabel GoldPriceLabel; // 0x1A0
	protected Transform DiamondContainer; // 0x1A8
	protected UILabel DiamondPriceLabel; // 0x1B0
	protected Transform ExchangeContainer; // 0x1B8
	protected UILabel ExchangePriceLabel; // 0x1C0
	protected UISprite ExchangeIcon; // 0x1C8
	protected GameObject UniquedTitle; // 0x1D0
	protected GameObject OtherChannelContainer; // 0x1D8
	protected UILabel DiscountTag; // 0x1E0
	protected UISprite RankIcon; // 0x1E8
	protected GameObject DefaultContainer; // 0x1F0
	protected UILabel ClanLevelTitle; // 0x1F8
	protected Transform ClanDiamondContainer; // 0x200
	protected UILabel ClanDiamondPriceLabel; // 0x208
	protected GameObject OverDueTitle; // 0x210
	protected GameObject Default; // 0x218
	protected UINetworkTexture NetworkTexture; // 0x220
	protected UIGrid PriceContainer; // 0x228
	protected UISprite IPTag; // 0x230
	protected GameObject PreviewCommon; // 0x238
	protected GameObject GemsAndGoldContainer; // 0x240
	protected UILabel DualCurrencyGemsPrice; // 0x248
	protected UILabel DualCurrencyGoldPrice; // 0x250
	protected UILabel OriginalGemsPriceLabel; // 0x258
	protected UILabel OtherChannelTitle; // 0x260
	protected UISprite OtherChannelIcon; // 0x268
	protected Transform ApadtTrans; // 0x270
	protected UILabel PurchaseLimitLabel; // 0x278
	protected UILabel PeriodLimitLabel; // 0x280

	// Methods

	// RVA: 0x23C47DC Offset: 0x23C47DC VA: 0x23C47DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23C49C4 Offset: 0x23C49C4 VA: 0x23C49C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23C4AE4 Offset: 0x23C4AE4 VA: 0x23C4AE4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x23C4B48 Offset: 0x23C4B48 VA: 0x23C4B48 Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x23C4BC8 Offset: 0x23C4BC8 VA: 0x23C4BC8 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x23C4DE4 Offset: 0x23C4DE4 VA: 0x23C4DE4 Slot: 64
	protected virtual void SendItemClickEvent() { }

	// RVA: 0x23C4E40 Offset: 0x23C4E40 VA: 0x23C4E40 Slot: 65
	protected virtual void SendClothClickEvent() { }

	// RVA: 0x23C4E9C Offset: 0x23C4E9C VA: 0x23C4E9C Slot: 66
	protected virtual void OnClothItemClick() { }

	// RVA: 0x23C4F78 Offset: 0x23C4F78 VA: 0x23C4F78 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x23C4FFC Offset: 0x23C4FFC VA: 0x23C4FFC Slot: 67
	public virtual void SetHighLightBGState(bool show) { }

	// RVA: 0x23C5070 Offset: 0x23C5070 VA: 0x23C5070
	public void RefreshTag(EInventory.StoreTag tag_type, uint tag_value, ulong expireTime) { }

	// RVA: 0x23C541C Offset: 0x23C541C VA: 0x23C541C
	public void HideAllTag() { }

	// RVA: 0x23C57F4 Offset: 0x23C57F4 VA: 0x23C57F4 Slot: 68
	protected virtual bool CanShowDiscountTag() { }

	// RVA: 0x23C5854 Offset: 0x23C5854 VA: 0x23C5854 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23C5984 Offset: 0x23C5984 VA: 0x23C5984 Slot: 69
	protected virtual void RefreshItemView() { }

	// RVA: 0x23C5BAC Offset: 0x23C5BAC VA: 0x23C5BAC Slot: 70
	protected virtual void ResetState() { }

	// RVA: 0x23C5A00 Offset: 0x23C5A00 VA: 0x23C5A00
	private void SetIPTag() { }

	// RVA: 0x23C5C08 Offset: 0x23C5C08 VA: 0x23C5C08
	protected void InitItemData(uint itemID) { }

	// RVA: 0x23C5E74 Offset: 0x23C5E74 VA: 0x23C5E74 Slot: 71
	protected virtual void SetLimitedTitleState() { }

	// RVA: 0x23C5F58 Offset: 0x23C5F58 VA: 0x23C5F58 Slot: 72
	protected virtual void SetUniquedTitleState() { }

	// RVA: 0x23C6040 Offset: 0x23C6040 VA: 0x23C6040 Slot: 73
	protected virtual void SetPreviewTitle() { }

	// RVA: 0x23C6210 Offset: 0x23C6210 VA: 0x23C6210 Slot: 74
	public virtual void RefreshItemBGState() { }

	// RVA: 0x23C62DC Offset: 0x23C62DC VA: 0x23C62DC
	private void AnimationEventHandler(string data) { }

	// RVA: 0x23C6568 Offset: 0x23C6568 VA: 0x23C6568 Slot: 75
	protected virtual void OnStartToggleMove() { }

	// RVA: 0x23C65C4 Offset: 0x23C65C4 VA: 0x23C65C4 Slot: 76
	protected virtual void OnFinishToggleMove() { }

	// RVA: 0x23C5604 Offset: 0x23C5604 VA: 0x23C5604
	public UIStandardItemMAXBItemTagController GetItemTagCtrl(bool ensureCreated) { }

	// RVA: 0x23C6620 Offset: 0x23C6620 VA: 0x23C6620
	public void .ctor() { }

	// RVA: 0x23C6640 Offset: 0x23C6640 VA: 0x23C6640
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x23C6648 Offset: 0x23C6648 VA: 0x23C6648
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x23C6650 Offset: 0x23C6650 VA: 0x23C6650
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23C6658 Offset: 0x23C6658 VA: 0x23C6658
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x23C6660 Offset: 0x23C6660 VA: 0x23C6660
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x23C6668 Offset: 0x23C6668 VA: 0x23C6668
	public void <>iFixBaseProxy_OnItemBtnClick2() { }
}
