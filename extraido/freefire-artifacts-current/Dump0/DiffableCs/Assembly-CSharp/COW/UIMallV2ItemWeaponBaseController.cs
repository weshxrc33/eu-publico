// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2ItemWeaponBaseController : UIEasyListItemController // TypeDefIndex: 17714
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
	protected uint m_ItemIconGrey; // 0xFC
	protected uint m_ItemIconWhite; // 0x100
	protected bool m_NeedClearCache; // 0x104
	protected bool m_IsItemABReady; // 0x105
	protected bool m_ShowInstallmentInfo; // 0x106
	protected ShowBoostAvatarParams m_ShowBoostAvatarParams; // 0x108
	protected BaseItemInfo m_BaseItemInfo; // 0x110
	private UIStandardItemWeaponTagController m_ItemTagController; // 0x118
	protected bool m_NeedRefreshUIOnPreview; // 0x120
	protected UIButton ItemBtn; // 0x128
	protected UIWidget ItemWidget; // 0x130
	protected GameObject NormalContainer; // 0x138
	protected MallWeaponItemView BaseInfoView; // 0x140
	protected GameObject HighLightBG; // 0x148
	protected UISprite BG; // 0x150
	protected UISprite BGQualityLine; // 0x158
	protected UISprite SpriteQualityPlus; // 0x160
	protected UISprite SpriteOrangeQualityPlus; // 0x168
	protected GameObject BG_grey; // 0x170
	protected GameObject LimitedTitle; // 0x178
	protected UISprite Descargar; // 0x180
	protected Transform GoldContainer; // 0x188
	protected UILabel GoldPriceLabel; // 0x190
	protected Transform DiamondContainer; // 0x198
	protected UILabel DiamondPriceLabel; // 0x1A0
	protected Transform ExchangeContainer; // 0x1A8
	protected UILabel ExchangePriceLabel; // 0x1B0
	protected UISprite ExchangeIcon; // 0x1B8
	protected GameObject UniquedTitle; // 0x1C0
	protected GameObject OtherChannelContainer; // 0x1C8
	protected UILabel DiscountTag; // 0x1D0
	protected UISprite RankIcon; // 0x1D8
	protected GameObject DefaultContainer; // 0x1E0
	protected UILabel ClanLevelTitle; // 0x1E8
	protected Transform ClanDiamondContainer; // 0x1F0
	protected UILabel ClanDiamondPriceLabel; // 0x1F8
	protected GameObject OverDueTitle; // 0x200
	protected GameObject Default; // 0x208
	protected UINetworkTexture NetworkTexture; // 0x210
	protected UIGrid PriceContainer; // 0x218
	protected UISprite IPTag; // 0x220
	protected GameObject GemsAndGoldContainer; // 0x228
	protected UILabel DualCurrencyGemsPrice; // 0x230
	protected UILabel DualCurrencyGoldPrice; // 0x238
	protected UILabel OriginalGemsPriceLabel; // 0x240
	protected UILabel OtherChannelTitle; // 0x248
	protected UISprite OtherChannelIcon; // 0x250
	protected Transform ApadtTrans; // 0x258

	// Methods

	// RVA: 0x23F6A60 Offset: 0x23F6A60 VA: 0x23F6A60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23F6C48 Offset: 0x23F6C48 VA: 0x23F6C48 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x23F6D68 Offset: 0x23F6D68 VA: 0x23F6D68 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x23F6DCC Offset: 0x23F6DCC VA: 0x23F6DCC Slot: 58
	public override void OnItemBtnClick2() { }

	// RVA: 0x23F6E4C Offset: 0x23F6E4C VA: 0x23F6E4C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x23F7068 Offset: 0x23F7068 VA: 0x23F7068
	protected bool IsWeaponBox() { }

	// RVA: 0x23F70FC Offset: 0x23F70FC VA: 0x23F70FC Slot: 64
	protected virtual void SendItemClickEvent() { }

	// RVA: 0x23F7158 Offset: 0x23F7158 VA: 0x23F7158 Slot: 65
	protected virtual void SendClothClickEvent() { }

	// RVA: 0x23F71B4 Offset: 0x23F71B4 VA: 0x23F71B4 Slot: 66
	protected virtual void OnClothItemClick() { }

	// RVA: 0x23F7288 Offset: 0x23F7288 VA: 0x23F7288 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x23F730C Offset: 0x23F730C VA: 0x23F730C Slot: 67
	public virtual void SetHighLightBGState(bool show) { }

	// RVA: 0x23F7380 Offset: 0x23F7380 VA: 0x23F7380
	public void RefreshTag(EInventory.StoreTag tag_type, uint tag_value, ulong expireTime) { }

	// RVA: 0x23F79C8 Offset: 0x23F79C8 VA: 0x23F79C8
	public void HideAllTag(UIStandardItemWeaponTagController itemTagCtrl) { }

	// RVA: 0x23F7BC0 Offset: 0x23F7BC0 VA: 0x23F7BC0 Slot: 68
	protected virtual bool CanShowDiscountTag() { }

	// RVA: 0x23F7C20 Offset: 0x23F7C20 VA: 0x23F7C20 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23F7D50 Offset: 0x23F7D50 VA: 0x23F7D50 Slot: 69
	protected virtual void RefreshItemView() { }

	// RVA: 0x23F7DC4 Offset: 0x23F7DC4 VA: 0x23F7DC4 Slot: 70
	protected virtual void ResetState() { }

	// RVA: 0x23F7E20 Offset: 0x23F7E20 VA: 0x23F7E20
	protected void InitItemData(uint itemID, uint displayRare = 0) { }

	// RVA: 0x23F8044 Offset: 0x23F8044 VA: 0x23F8044 Slot: 71
	protected virtual void SetLimitedTitleState() { }

	// RVA: 0x23F8128 Offset: 0x23F8128 VA: 0x23F8128 Slot: 72
	protected virtual void SetUniquedTitleState() { }

	// RVA: 0x23F8210 Offset: 0x23F8210 VA: 0x23F8210 Slot: 73
	public virtual void RefreshItemBGState() { }

	// RVA: 0x23F82DC Offset: 0x23F82DC VA: 0x23F82DC
	protected void SetOtherChannelState(StoreDesc storeDesc) { }

	// RVA: 0x23F84FC Offset: 0x23F84FC VA: 0x23F84FC
	private void AnimationEventHandler(string data) { }

	// RVA: 0x23F8788 Offset: 0x23F8788 VA: 0x23F8788 Slot: 74
	protected virtual void OnStartToggleMove() { }

	// RVA: 0x23F87E4 Offset: 0x23F87E4 VA: 0x23F87E4 Slot: 75
	protected virtual void OnFinishToggleMove() { }

	// RVA: 0x23F77D8 Offset: 0x23F77D8 VA: 0x23F77D8
	public UIStandardItemWeaponTagController GetItemTagCtrl(bool ensureCreated) { }

	// RVA: 0x23F8840 Offset: 0x23F8840 VA: 0x23F8840
	public void .ctor() { }

	// RVA: 0x23F885C Offset: 0x23F885C VA: 0x23F885C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x23F8864 Offset: 0x23F8864 VA: 0x23F8864
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x23F886C Offset: 0x23F886C VA: 0x23F886C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x23F8874 Offset: 0x23F8874 VA: 0x23F8874
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x23F887C Offset: 0x23F887C VA: 0x23F887C
	public void <>iFixBaseProxy_OnItemBtnClick2() { }

	// RVA: 0x23F8884 Offset: 0x23F8884 VA: 0x23F8884
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
