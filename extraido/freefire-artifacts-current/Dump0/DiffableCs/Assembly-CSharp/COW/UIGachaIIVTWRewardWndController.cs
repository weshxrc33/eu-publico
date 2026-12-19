// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIIVTWRewardWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 20688
{

	// Fields
	public Action m_CloseAction; // 0xF0
	public Action m_OpenAction; // 0xF8
	public Action m_OKAction; // 0x100
	public bool m_BlockAllBtnExceptOKBtn; // 0x108
	public bool m_EnableFastEquip; // 0x109
	public bool m_IsBigPrice; // 0x10A
	public bool m_IsAvatarLink; // 0x10B
	public bool m_ShowPermanent; // 0x10C
	public bool m_CheckPermanentFull; // 0x10D
	public bool m_EnableOptionalSelect; // 0x10E
	public bool m_IsHyperBookUnLockHiddenPageFail; // 0x10F
	public bool m_EnableOptionalKeyShow; // 0x110
	public string m_OptionalTextKey; // 0x118
	public bool m_EnableOKBtn; // 0x120
	public bool m_HasVoucherGroup; // 0x121
	public int targetPlanIndex; // 0x124
	public uint targetSlot; // 0x128
	public const int FiveCenterIndex = 1;
	public const int TenCenterIndex = 2;
	public Dictionary<ulong, uint> itemActivityIds; // 0x130
	public uint row_id; // 0x138
	private uint m_OptionalTaskRewardID; // 0x13C
	private uint m_OptionalBundleItemRepeatChooseOrder; // 0x140
	private EOptionalBundleViewsType m_OptionalBundleViewsType; // 0x144
	private const string OptionalBundleSelectKey1 = "T_41_X_REWARDWIN_SELECT_1";
	private const string OptionalBundleSelectKey2 = "T_41_X_REWARDWIN_SELECT_2";
	private const string OptionalBundleSelectKey3 = "T_41_X_REWARDWIN_SELECT_3";
	private const string OptionalBundleSelectKey4 = "T_41_X_REWARDWIN_SELECT_4";
	private const string OptionalBundleSelectKey5 = "T_41_X_REWARDWIN_SELECT_5";
	private UIGachaIIV1_TWIIVRewardWndView m_View; // 0x148
	private UIGachaIIVTWRewardWindowStyleController m_StyleBaseController; // 0x150
	private UIGachaIIV1_TWIIVRewardWnd_BGStyleView m_StyleView; // 0x158
	private UIGachaIIVTWRewardItemController m_ExtraReward; // 0x160
	private CommonRewardItemInfo m_FreeRewardInfo; // 0x168
	private CommonRewardItemInfo m_ExtraRewardInfo; // 0x170
	private List<CommonRewardItemInfo> m_RewardInfoList; // 0x178
	private List<UIGachaIIVTWRewardItemController> m_RewardItemList; // 0x180
	private UIGachaIIVTWRewardItemHelper m_OneRewardItemHelper; // 0x188
	private List<UIGachaIIVTWRewardItemHelper> m_FiveRewardItemHelperList; // 0x190
	private UIGachaIIVTWRewardItemHelper m_FiveExtraRewardItemHelper; // 0x198
	private List<UIGachaIIVTWRewardItemHelper> m_WithExtraFiveRewardItemHelperList; // 0x1A0
	private List<UIGachaIIVTWRewardItemHelper> m_TenRewardItemHelperList; // 0x1A8
	private UIGachaIIVTWRewardItemHelper m_TenExtraRewardItemHelper; // 0x1B0
	private List<UIGachaIIVTWRewardItemHelper> m_WithExtraTenRewardItemHelperList; // 0x1B8
	private HashSet<ulong> m_WeaponSkinNeedToMergeSet; // 0x1C0
	private readonly List<CommonRewardItemInfo> m_RewardFeatureInfoList; // 0x1C8
	private readonly Dictionary<int, CommonRewardItemInfo> m_RewardFeatureIndexDic; // 0x1D0
	private readonly Dictionary<uint, OptionalBundleShowData> m_DicOrderToOptionalBundleShowData; // 0x1D8
	private UIVirtualBrandCollectionValueIncreaseWndController m_VirtualBrandCtrl; // 0x1E0
	private UIEmoteGoVault m_EmoteGoVaultCtrl; // 0x1E8
	private UIModelLoadout m_ModelLoadout; // 0x1F0
	private UIModelRandomCollection m_ModelRandomColletion; // 0x1F8
	private UIModelInventory m_ModelInventory; // 0x200
	private uint m_AllRewardScrollviewDelay; // 0x208
	private int m_CurRewardIdx; // 0x20C
	private int m_FeatureIndex; // 0x210
	private uint m_TokenID; // 0x214
	private uint m_ShowRewardDC; // 0x218
	private uint m_ScrollviewDC; // 0x21C
	private bool m_IsLastWnd; // 0x220
	public uint m_SelectAvatarID; // 0x224
	public uint m_SelectPetId; // 0x228
	public bool m_ChildWndKeepStyle; // 0x22C
	private List<ExchangedAward> m_BundleOpenedAwardList; // 0x230
	public AutoOpenBoxBundleData m_AutoOpenBoxBundleData; // 0x238
	private UIFrontEndPreviewQuickMessageLinkController m_QuickMessageLinkCtrl; // 0x240
	private UIQuickMessagePreviewController m_QuickMessagePreviewCtrl; // 0x248
	private bool m_ForceShowRewardFeaure; // 0x250
	public uint m_GachaId; // 0x254
	public GachaLuckyData m_GachaLuckyData; // 0x258
	public Dictionary<uint, uint> m_SelectPetSkinDict; // 0x260
	private const int m_MaxRewardCnt1Row = 5;
	private const uint m_FFTokenID = 271387055;
	private float m_ShowRewardSecondInterval; // 0x268
	private bool m_Instant; // 0x26C
	private bool m_First; // 0x26D
	private bool m_IsShowAll; // 0x26E
	private bool m_IsDestory; // 0x26F
	private bool m_IsCrate; // 0x270
	private bool m_UseNewItem; // 0x271
	private bool m_OnlyHasOneEmoteInSelectedItem; // 0x272
	private uint m_GoVaultEmoteItemID; // 0x274
	private bool m_ShowTween; // 0x278
	private GameObject m_FastEquipNormalBg; // 0x280
	private GameObject m_FastEquipDisableBg; // 0x288
	private UILabel m_FastEquipLabel; // 0x290
	private Color m_FastEquipNormalColor; // 0x298
	private Color m_FastEquipDisableColor; // 0x2A8
	private bool m_HasAvatar; // 0x2B8
	private bool m_IsOptionalTaskReward; // 0x2B9
	private bool m_NeedPlayPermanentMergeAnim; // 0x2BA
	public bool m_CanPlayWeaponSkinPermanentMergeAnim; // 0x2BB
	public bool m_CanPlayWeaponSkinPermanentGrowAnim; // 0x2BC
	private bool m_RefreshEasyListInHide; // 0x2BD
	private bool m_IgnoreEsc; // 0x2BE
	private UICommonRewardWndController.WndStyleEnum m_wndStyle; // 0x2C0
	private bool m_EnableShowFeature; // 0x2C4
	private bool m_EnableShowBooyahPassExp; // 0x2C5
	private UICommonRewardWndController.RepurchaseCurrencyType m_RepurchaseCurrencyType; // 0x2C8
	private UICommonRewardWndController.PurchaseDelegate m_PurchaseDelegate; // 0x2D0
	private int m_EquippedSuccessNum; // 0x2D8
	private bool m_HaveShowFailTip; // 0x2DC
	private uint m_AutoCloseDC; // 0x2E0
	private bool m_EnableOKBtnClick; // 0x2E4
	private bool m_HasABNotReadyItem; // 0x2E5
	private uint m_ShowViewDelayCall; // 0x2E8
	private uint m_EquipAvatar; // 0x2EC
	private bool m_EquipCloth; // 0x2F0
	private List<uint> m_EquipClothList; // 0x2F8
	private uint m_PermanentAnimDC; // 0x300
	private uint m_PermanentMergeDc; // 0x304
	private bool m_RepurchaseBtnClick; // 0x308
	public Dictionary<int, CommonRewardNoLimitData> m_NoLimitDataDict; // 0x310
	public Dictionary<uint, CommonRewardItemInfo> m_SelectedItemIDToInfoDict; // 0x318
	public Dictionary<int, uint> m_EquipedIndexIDToItemIDDict; // 0x320
	private Dictionary<uint, uint> m_TokenNums; // 0x328
	private List<uint> m_VoucherList; // 0x330
	private int m_VoucherIndex; // 0x338
	private bool m_VoucherInitFlag; // 0x33C
	private int OPTIONAL_REWARD_ITEM_MAX_NUM; // 0x340
	private HashSet<int> m_DeltaOwnedPetIDSet; // 0x348
	private int ForceCancelCount; // 0x350
	private bool m_HasNoForcedOpenBundle; // 0x354
	private List<uint> m_BundleIDList; // 0x358
	private List<CommonRewardItemInfo> m_OptionalBundleInfoList; // 0x360
	public Queue<uint> OpenOptionalBundleSelectedOrder; // 0x368
	public List<uint> OpenOptionalBundleRequestList; // 0x370
	public uint OpenOptionalBundleCount; // 0x378
	private UIModelCollection m_ModelCollection; // 0x380
	private UIModelGacha m_ModelGacha; // 0x388
	public bool HippoCrisisForceFastEquip; // 0x390
	private bool m_HasSendLuckyLog; // 0x391
	private GameObject m_LuckyVFX; // 0x398
	private const string m_Winterland25CanSkipDrawAnimKey = "Winterland25CanSkipDrawAnim_{0}_{1}";
	private const float NOLIMIT_EASYLIST_OFFSET_X = -63;
	private const float LEVELUP_NOLIMIT_EASYLIST_OFFSET_X = 245.2;
	private const float LEVELUP_NOLIMIT_EASYLIST_WIDTH = 500;
	private const float LEVELUP_NOLIMIT_EASYLIST_HEIGHT = 500;
	private const float SEASONLADDER_NOLIMIT_EASYLIST_WIDTH = 661;
	private const float SEASONLADDER_NOLIMIT_EASYLIST_HEIGHT = 500;
	private const float SEASONLADDER_NOLIMIT_EASYLIST_OFFEST_X = 96;
	private const float OPTIONALBUNDLE_NOLIMIT_EASYLIST_OFFEST_Y = 12;
	private const float AUTOOPEN_BUNDLEBOX_DELAYCALL_TIME = 1;
	private const float SEASONLADDER_WITHFIRSTRANK_NOLIMIT_EASYLIST_WIDTH = 700;
	private bool m_HasBigPrize; // 0x3A0
	private bool m_EquipFromFastBuild; // 0x3A1
	private bool m_EnterCarousel; // 0x3A2
	private uint m_QuickMessageMsgId; // 0x3A4

	// Properties
	public uint OptionalBundleItemRepeatChooseOrder { get; set; }
	public uint OptionalTaskRewardID { get; }
	public bool NeedPlayPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentGrowAnim { get; }
	public bool HasRepurchaseBtnClick { get; }

	// Methods

	// RVA: 0x31B4CEC Offset: 0x31B4CEC VA: 0x31B4CEC
	public uint get_OptionalBundleItemRepeatChooseOrder() { }

	// RVA: 0x31B4D4C Offset: 0x31B4D4C VA: 0x31B4D4C
	public void set_OptionalBundleItemRepeatChooseOrder(uint value) { }

	// RVA: 0x31B4DB4 Offset: 0x31B4DB4 VA: 0x31B4DB4
	public uint get_OptionalTaskRewardID() { }

	// RVA: 0x31B4E14 Offset: 0x31B4E14 VA: 0x31B4E14
	public bool get_NeedPlayPermanentMergeAnim() { }

	// RVA: 0x31B4E6C Offset: 0x31B4E6C VA: 0x31B4E6C
	public bool get_CanPlayWeaponSkinPermanentMergeAnim() { }

	// RVA: 0x31B4EC4 Offset: 0x31B4EC4 VA: 0x31B4EC4
	public bool get_CanPlayWeaponSkinPermanentGrowAnim() { }

	// RVA: 0x31B4F1C Offset: 0x31B4F1C VA: 0x31B4F1C
	public bool get_HasRepurchaseBtnClick() { }

	// RVA: 0x31B4F74 Offset: 0x31B4F74 VA: 0x31B4F74
	public static ResourceID GetResourceID() { }

	// RVA: 0x31B5028 Offset: 0x31B5028 VA: 0x31B5028 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31B6B0C Offset: 0x31B6B0C VA: 0x31B6B0C Slot: 28
	protected override void OnUIOpen() { }

	[IteratorStateMachine]
	// RVA: 0x31B6B88 Offset: 0x31B6B88 VA: 0x31B6B88
	private IEnumerator CoHideContent() { }

	// RVA: 0x31B6C28 Offset: 0x31B6C28 VA: 0x31B6C28 Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x31B6D14 Offset: 0x31B6D14 VA: 0x31B6D14 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x31B6E00 Offset: 0x31B6E00 VA: 0x31B6E00 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x31B6E8C Offset: 0x31B6E8C VA: 0x31B6E8C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x31B5B54 Offset: 0x31B5B54 VA: 0x31B5B54
	private void InitRewardItemList() { }

	// RVA: 0x31B7050 Offset: 0x31B7050 VA: 0x31B7050
	public void SetRewardsData(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, bool isLastWnd = true) { }

	// RVA: 0x31B7720 Offset: 0x31B7720 VA: 0x31B7720
	public void SetHasBigPrize(bool hasBigPrize) { }

	// RVA: 0x31B7780 Offset: 0x31B7780 VA: 0x31B7780
	public void ShowView() { }

	// RVA: 0x31B78EC Offset: 0x31B78EC VA: 0x31B78EC
	public void ShowViewNoLimit() { }

	[IDTag(0)]
	// RVA: 0x31B7C04 Offset: 0x31B7C04 VA: 0x31B7C04
	private void OnHippoCrisisPreStartPurchaseFastEquipFinished(UiHippoCrisisInventoryDragToOtherareaSuccessContext ctx) { }

	[IDTag(1)]
	// RVA: 0x31B7DB4 Offset: 0x31B7DB4 VA: 0x31B7DB4
	private void OnHippoCrisisPreStartPurchaseFastEquipFinished(UiHippoCrisisInventoryItemSplitContext ctx) { }

	// RVA: 0x31B7E50 Offset: 0x31B7E50 VA: 0x31B7E50
	public void SelectWndStyle(UICommonRewardWndController.WndStyleEnum style, object userData) { }

	// RVA: 0x31B77D8 Offset: 0x31B77D8 VA: 0x31B77D8
	private void PlayRewardWndAnim() { }

	// RVA: 0x31B8E10 Offset: 0x31B8E10 VA: 0x31B8E10
	private void PlayRewardWndAnimSound() { }

	// RVA: 0x31B9238 Offset: 0x31B9238 VA: 0x31B9238
	public void SetRewardFeatureCfgParamByERewardFeatureType(RewardWndCfg cfg) { }

	// RVA: 0x31B9360 Offset: 0x31B9360 VA: 0x31B9360
	public void EnableShowFeature(bool enableShowFeature) { }

	// RVA: 0x31B93C0 Offset: 0x31B93C0 VA: 0x31B93C0
	public void EnableShowIntervalAnim(bool enableShowOneByOneAnim = false) { }

	// RVA: 0x31B9424 Offset: 0x31B9424 VA: 0x31B9424
	public void SetFeatureRewardsParams(bool enableShowFeature, bool forceShowRewardFeaure = false, bool isShowAll = false, bool enableShowAnim = false, bool isBigPrice = false) { }

	[IDTag(1)]
	// RVA: 0x31B9730 Offset: 0x31B9730 VA: 0x31B9730
	public void EnableBuyAgain(UICommonRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, uint price, string strBtnName, UICommonRewardWndController.PurchaseDelegate purchase) { }

	[IDTag(0)]
	// RVA: 0x31B9BC0 Offset: 0x31B9BC0 VA: 0x31B9BC0
	public void EnableBuyAgain(UICommonRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, string currencyIcon, uint couponCnt, uint price, string strBtnName, UICommonRewardWndController.PurchaseDelegate purchase) { }

	// RVA: 0x31B9D70 Offset: 0x31B9D70 VA: 0x31B9D70
	public bool IsThisWeaponSkinCanbeMerged(uint itemId, int souceType) { }

	// RVA: 0x31B7134 Offset: 0x31B7134 VA: 0x31B7134
	private void InitRewardsNoLimit(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo) { }

	// RVA: 0x31B9E30 Offset: 0x31B9E30 VA: 0x31B9E30
	private bool CheckNeedToPlayMergeAnim() { }

	// RVA: 0x31BB6EC Offset: 0x31BB6EC VA: 0x31BB6EC
	public OptionalBundleShowData GetOptionalShowData(uint order) { }

	// RVA: 0x31BB7A8 Offset: 0x31BB7A8 VA: 0x31BB7A8
	public bool HasOptionalTaskActivityReward(uint itemID, out uint activityId) { }

	// RVA: 0x31BB870 Offset: 0x31BB870 VA: 0x31BB870
	public ICollection<uint> RefreshOptionalViewsNew() { }

	// RVA: 0x31BCD2C Offset: 0x31BCD2C VA: 0x31BCD2C
	private void SetExchangeTokenReturnLabel(int totalNeedOpenBundleItemNum, uint returnItemNum, string result) { }

	// RVA: 0x31BC074 Offset: 0x31BC074 VA: 0x31BC074
	private void SetOptionalBundleOwnedItemReturnData(OptionalBundleShowData data, ref uint ownedItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic) { }

	// RVA: 0x31BC244 Offset: 0x31BC244 VA: 0x31BC244
	private void SetOptionalBundleUniqueItemReturnData(OptionalBundleShowData data, ref uint noReturnDataItemNum, ref uint uniqueItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x31BD4B8 Offset: 0x31BD4B8 VA: 0x31BD4B8
	public void RefreshAllOptionalToggle() { }

	// RVA: 0x31BD6DC Offset: 0x31BD6DC VA: 0x31BD6DC
	public void RefreshAllOptionalTaskToggle() { }

	// RVA: 0x31BCFB4 Offset: 0x31BCFB4 VA: 0x31BCFB4
	private void CalOneItemReturnToken(OptionalBundleShowData data, out uint coin, out uint diamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x31BC438 Offset: 0x31BC438 VA: 0x31BC438
	private void GetReturnTokenAsStringAndPreSetLabelSymbol(UILabel label, uint coin, uint diamond, Dictionary<uint, uint> tokenDic, uint multiple, int totalNeedChangeNum, uint returnItemNum) { }

	// RVA: 0x31B9610 Offset: 0x31B9610 VA: 0x31B9610
	public void SetForceShowRewardFeaure(bool flag) { }

	// RVA: 0x31B9670 Offset: 0x31B9670 VA: 0x31B9670
	public void SetShowAll(bool flag) { }

	// RVA: 0x31B96D0 Offset: 0x31B96D0 VA: 0x31B96D0
	public void SetBigPrice(bool flag) { }

	// RVA: 0x31BAC20 Offset: 0x31BAC20 VA: 0x31BAC20
	private void CheckOnlyHasOneEmoteAndCantEquipInSelectedItem() { }

	// RVA: 0x31BD738 Offset: 0x31BD738 VA: 0x31BD738
	private bool IsEmote(CommonRewardItemInfo info) { }

	// RVA: 0x31B7A14 Offset: 0x31B7A14 VA: 0x31B7A14
	private void ShowRewardsViewNoLimit() { }

	// RVA: 0x31BDBD4 Offset: 0x31BDBD4 VA: 0x31BDBD4
	private void RefreshOKBtnFastEquip() { }

	// RVA: 0x31BD9B4 Offset: 0x31BD9B4 VA: 0x31BD9B4
	private void ShowGachaLucky() { }

	// RVA: 0x31BDE7C Offset: 0x31BDE7C VA: 0x31BDE7C
	private void ShowGachaLuckyEnterVFX() { }

	// RVA: 0x31BA0DC Offset: 0x31BA0DC VA: 0x31BA0DC
	public void MergeWeaponSkinItemInfo() { }

	// RVA: 0x31BE100 Offset: 0x31BE100 VA: 0x31BE100
	public void OnPetToggle(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x31BE190 Offset: 0x31BE190 VA: 0x31BE190
	private void OnPetToggleWithNoLimit(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x31BE5FC Offset: 0x31BE5FC VA: 0x31BE5FC
	public void OnAvatarToggle(uint selectid = 0) { }

	// RVA: 0x31BE668 Offset: 0x31BE668 VA: 0x31BE668
	public void OnAvatarToggleWithNoLimit(uint selectid = 0) { }

	// RVA: 0x31BE988 Offset: 0x31BE988 VA: 0x31BE988
	private bool CheckFeatureCanShowNoLimit(CommonRewardItemInfo info) { }

	// RVA: 0x31BEA18 Offset: 0x31BEA18 VA: 0x31BEA18
	private void ShowRewardFeatureViewNew() { }

	// RVA: 0x31BF8D4 Offset: 0x31BF8D4 VA: 0x31BF8D4
	private bool ShowRewardFeatureWithInterval(int i, Action afterFeatureClose) { }

	// RVA: 0x31BFDF4 Offset: 0x31BFDF4 VA: 0x31BFDF4
	public void PlayEasyListIntervalDone() { }

	// RVA: 0x31BD7C4 Offset: 0x31BD7C4 VA: 0x31BD7C4
	private void ShowRewardsAtFirst(bool needProcessExtraAward = false) { }

	// RVA: 0x31C00B0 Offset: 0x31C00B0 VA: 0x31C00B0
	private void ShowRewardsViewAtFirst(bool needProcessExtraAward = false) { }

	[IteratorStateMachine]
	// RVA: 0x31C209C Offset: 0x31C209C VA: 0x31C209C
	private IEnumerator DelayShowRewardFeatureViewNew() { }

	// RVA: 0x31B8488 Offset: 0x31B8488 VA: 0x31B8488
	private void SetRewardItemView() { }

	[IDTag(1)]
	// RVA: 0x31C246C Offset: 0x31C246C VA: 0x31C246C
	private void SetRewardView(GameObject rewardContainer, List<Transform> transList, List<Transform> bgTransList) { }

	[IDTag(0)]
	// RVA: 0x31C2148 Offset: 0x31C2148 VA: 0x31C2148
	private void SetRewardView(GameObject rewardContainer, CommonRewardItemInfo rewardInfo, Transform trans, Transform bgTrans) { }

	// RVA: 0x31C2858 Offset: 0x31C2858 VA: 0x31C2858
	private bool IsBigReward(CommonRewardItemInfo info) { }

	// RVA: 0x31C1B34 Offset: 0x31C1B34 VA: 0x31C1B34
	private void ShowTitleView() { }

	// RVA: 0x31C017C Offset: 0x31C017C VA: 0x31C017C
	private void ShowGuaranteedDrop() { }

	// RVA: 0x31C0670 Offset: 0x31C0670 VA: 0x31C0670
	private void ShowGachaTipsView() { }

	// RVA: 0x31C0D78 Offset: 0x31C0D78 VA: 0x31C0D78
	private void ShowIPCollabTipsView() { }

	// RVA: 0x31C12B4 Offset: 0x31C12B4 VA: 0x31C12B4
	private void ShowBtnsView() { }

	// RVA: 0x31C2A9C Offset: 0x31C2A9C VA: 0x31C2A9C
	private bool ShowGachaTokenGroupView() { }

	// RVA: 0x31C3720 Offset: 0x31C3720 VA: 0x31C3720
	private bool ShowExchangeTokenGroupView() { }

	// RVA: 0x31C3E40 Offset: 0x31C3E40 VA: 0x31C3E40
	private void ConfigExchangeBtn() { }

	// RVA: 0x31C3CA4 Offset: 0x31C3CA4 VA: 0x31C3CA4
	private void SortVoucherList() { }

	// RVA: 0x31C3160 Offset: 0x31C3160 VA: 0x31C3160
	private void InitVoucherView() { }

	// RVA: 0x31C3624 Offset: 0x31C3624 VA: 0x31C3624
	private void StartVoucherCarousel() { }

	// RVA: 0x31C4090 Offset: 0x31C4090 VA: 0x31C4090 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x31C40F0 Offset: 0x31C40F0 VA: 0x31C40F0
	private void ShowTokenGuide() { }

	// RVA: 0x31C4464 Offset: 0x31C4464 VA: 0x31C4464
	private void OnTokenGuideFinish() { }

	// RVA: 0x31C46A0 Offset: 0x31C46A0 VA: 0x31C46A0
	private void VoucherCarousel(string data) { }

	// RVA: 0x31BF1F4 Offset: 0x31BF1F4 VA: 0x31BF1F4
	private void ShowRightBottomView() { }

	// RVA: 0x31BFE50 Offset: 0x31BFE50 VA: 0x31BFE50
	private bool ShowAutoOpenBoxBundleVFX() { }

	// RVA: 0x31C1EA0 Offset: 0x31C1EA0 VA: 0x31C1EA0
	private void ShowOptionalBundleView() { }

	// RVA: 0x31B6EF8 Offset: 0x31B6EF8 VA: 0x31B6EF8
	private void ShowShareButtonView() { }

	// RVA: 0x31BF100 Offset: 0x31BF100 VA: 0x31BF100
	private void SetCommonWndVisble(bool flag) { }

	// RVA: 0x31C5280 Offset: 0x31C5280 VA: 0x31C5280
	private void SetHideRefreshEasylistFlag(bool isPlayInterval = false) { }

	// RVA: 0x31B90F4 Offset: 0x31B90F4 VA: 0x31B90F4
	private void CheckAndShowPermanentAnim() { }

	// RVA: 0x31C5410 Offset: 0x31C5410 VA: 0x31C5410
	private void ShowPermanentMerge() { }

	// RVA: 0x31C56B0 Offset: 0x31C56B0 VA: 0x31C56B0
	private void AfterPermanentMerged() { }

	// RVA: 0x31C5578 Offset: 0x31C5578 VA: 0x31C5578
	private void ShowPermanentGrow() { }

	// RVA: 0x31C597C Offset: 0x31C597C VA: 0x31C597C
	private void StartPermanentStep2() { }

	// RVA: 0x31C5B08 Offset: 0x31C5B08 VA: 0x31C5B08
	private void StartPermanentStep3() { }

	// RVA: 0x31C5C18 Offset: 0x31C5C18 VA: 0x31C5C18
	private void StartPermanentStep4() { }

	// RVA: 0x31C6208 Offset: 0x31C6208 VA: 0x31C6208
	private void StartPermanentStep5(List<CommonRewardItemInfo> showCongratulationsList, bool skipAnim = true) { }

	// RVA: 0x31B918C Offset: 0x31B918C VA: 0x31B918C
	private void CheckPermanentFull() { }

	// RVA: 0x31C66F0 Offset: 0x31C66F0 VA: 0x31C66F0
	public void RefreshCurrencyCountDown(DateTime time) { }

	// RVA: 0x31B9884 Offset: 0x31B9884 VA: 0x31B9884
	private void RefreshBuyAgainBtnView(ResourceID couponResId) { }

	// RVA: 0x31C68A4 Offset: 0x31C68A4 VA: 0x31C68A4
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x31C6934 Offset: 0x31C6934 VA: 0x31C6934
	private void BannerEquipWithNoLimit(uint itemID, bool data0, bool data2) { }

	// RVA: 0x31C6F20 Offset: 0x31C6F20 VA: 0x31C6F20
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x31C6FFC Offset: 0x31C6FFC VA: 0x31C6FFC
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x31C7128 Offset: 0x31C7128 VA: 0x31C7128
	private void CommonEquipWithNoLimit(List<uint> idList, bool data0, bool data2) { }

	// RVA: 0x31C7698 Offset: 0x31C7698 VA: 0x31C7698
	public void RemoveWeaponSkinsInNewItemCache(IEnumerable<uint> Ids) { }

	// RVA: 0x31C7A90 Offset: 0x31C7A90 VA: 0x31C7A90
	private void OnEmoteEquipResult(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x31C7B20 Offset: 0x31C7B20 VA: 0x31C7B20
	private void EmoteEquipWithNoLimit(uint emoteId, bool data0, bool data2) { }

	// RVA: 0x31C7EB0 Offset: 0x31C7EB0 VA: 0x31C7EB0
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x31C8014 Offset: 0x31C8014 VA: 0x31C8014
	private void OnAvatarEquipResult(UiAvatarUpdateContext ctx) { }

	// RVA: 0x31C6D70 Offset: 0x31C6D70 VA: 0x31C6D70
	public void OnEquipSuccess(bool isTipShow = true, int selectCount = 0) { }

	// RVA: 0x31C6E1C Offset: 0x31C6E1C VA: 0x31C6E1C
	public void OnEquipFail() { }

	// RVA: 0x31C84F4 Offset: 0x31C84F4 VA: 0x31C84F4
	private void ShowResult(bool isTipShow = true) { }

	// RVA: 0x31B7CA0 Offset: 0x31B7CA0 VA: 0x31B7CA0
	private void AutoClose() { }

	// RVA: 0x31C86F4 Offset: 0x31C86F4 VA: 0x31C86F4
	private void OnClose() { }

	// RVA: 0x31C459C Offset: 0x31C459C VA: 0x31C459C
	private void OnOKBtnClick() { }

	// RVA: 0x31C886C Offset: 0x31C886C VA: 0x31C886C
	private void OnOKBtnFastEquipChanged() { }

	// RVA: 0x31C8758 Offset: 0x31C8758 VA: 0x31C8758
	private void OnOpenBtnClick() { }

	// RVA: 0x31C9078 Offset: 0x31C9078 VA: 0x31C9078
	private void OnChooseBtnClick() { }

	// RVA: 0x31C9108 Offset: 0x31C9108 VA: 0x31C9108 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x31C81DC Offset: 0x31C81DC VA: 0x31C81DC
	private void UpdateAvatarClothData(uint itemID) { }

	// RVA: 0x31C91D4 Offset: 0x31C91D4 VA: 0x31C91D4
	public void OnToggleSelected() { }

	// RVA: 0x31C8C04 Offset: 0x31C8C04 VA: 0x31C8C04
	public void RefreshCurrentItemToggleState() { }

	// RVA: 0x31C880C Offset: 0x31C880C VA: 0x31C880C
	private void OnFastEquipClick() { }

	// RVA: 0x31C9494 Offset: 0x31C9494 VA: 0x31C9494
	private void FastEquipWithNoLimit() { }

	// RVA: 0x31CC824 Offset: 0x31CC824 VA: 0x31CC824
	private bool CheckItemABReady(CSSharedItemData itemData) { }

	// RVA: 0x31CC8FC Offset: 0x31CC8FC VA: 0x31CC8FC
	private void OnRepurchaseBtnClick() { }

	// RVA: 0x31CC97C Offset: 0x31CC97C VA: 0x31CC97C
	private void OnSkipPermanentMergeMaskClick() { }

	// RVA: 0x31CCA64 Offset: 0x31CCA64 VA: 0x31CCA64
	public void OnShareBtnClick() { }

	// RVA: 0x31CCCCC Offset: 0x31CCCCC VA: 0x31CCCCC
	private void OnGoToExchangeClick() { }

	// RVA: 0x31C8DE8 Offset: 0x31C8DE8 VA: 0x31C8DE8
	private void DefOpenAction() { }

	// RVA: 0x31CCE30 Offset: 0x31CCE30 VA: 0x31CCE30
	public void SetBundleOpenedAwardList(List<ExchangedAward> bundleOpenedAwardList) { }

	// RVA: 0x31CCE98 Offset: 0x31CCE98 VA: 0x31CCE98
	public void AutoOpenOptionalBundle() { }

	// RVA: 0x31CD0C0 Offset: 0x31CD0C0 VA: 0x31CD0C0
	public void SetUseNewItem() { }

	// RVA: 0x31B82E4 Offset: 0x31B82E4 VA: 0x31B82E4
	private void CreateWndStyle(object userData) { }

	// RVA: 0x31CD11C Offset: 0x31CD11C VA: 0x31CD11C
	public void OnLastWndOpen() { }

	// RVA: 0x31CD198 Offset: 0x31CD198 VA: 0x31CD198
	public bool HideToggle() { }

	// RVA: 0x31CD1F8 Offset: 0x31CD1F8 VA: 0x31CD1F8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31CD2EC Offset: 0x31CD2EC VA: 0x31CD2EC
	private void CheckItemExceedMaxNum() { }

	// RVA: 0x31CD780 Offset: 0x31CD780 VA: 0x31CD780 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31CDD4C Offset: 0x31CDD4C VA: 0x31CDD4C
	public bool HasAvatar() { }

	// RVA: 0x31BA2B0 Offset: 0x31BA2B0 VA: 0x31BA2B0
	private void SetFeatureData(CommonRewardItemInfo info, int index) { }

	// RVA: 0x31BA4CC Offset: 0x31BA4CC VA: 0x31BA4CC
	private void SetBundleData(CommonRewardItemInfo info) { }

	// RVA: 0x31CDE04 Offset: 0x31CDE04 VA: 0x31CDE04
	private void SetBoxData() { }

	// RVA: 0x31BA7E4 Offset: 0x31BA7E4 VA: 0x31BA7E4
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, bool mustGrandPrize = false) { }

	// RVA: 0x31BA14C Offset: 0x31BA14C VA: 0x31BA14C
	private void SetIsReward(CommonRewardItemInfo info) { }

	// RVA: 0x31BA1CC Offset: 0x31BA1CC VA: 0x31BA1CC
	private void SetBooyahPassExp(CommonRewardItemInfo info, ref uint bpExpIncre) { }

	// RVA: 0x31BB0E4 Offset: 0x31BB0E4 VA: 0x31BB0E4
	private void SetClothToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	// RVA: 0x31BB35C Offset: 0x31BB35C VA: 0x31BB35C
	private void SetPetSkinToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	// RVA: 0x31CDEDC Offset: 0x31CDEDC VA: 0x31CDEDC
	private bool IsItemCanEquip(CommonRewardItemInfo info) { }

	// RVA: 0x31C6CC4 Offset: 0x31C6CC4 VA: 0x31C6CC4
	private List<uint> GetSelectedItemIDList() { }

	// RVA: 0x31CE010 Offset: 0x31CE010 VA: 0x31CE010
	public bool ShowTween() { }

	// RVA: 0x31CE068 Offset: 0x31CE068 VA: 0x31CE068
	public UICommonRewardWndController.WndStyleEnum GetWndStyle() { }

	// RVA: 0x31CE0C0 Offset: 0x31CE0C0 VA: 0x31CE0C0
	public bool UseNewItem() { }

	// RVA: 0x31CE118 Offset: 0x31CE118 VA: 0x31CE118
	public bool IsOptionalTaskReward() { }

	// RVA: 0x31CDDA4 Offset: 0x31CDDA4 VA: 0x31CDDA4
	public bool PlayInterval() { }

	// RVA: 0x31CE178 Offset: 0x31CE178 VA: 0x31CE178
	public bool IsCurIndexInNoLimitDataDict(int index, out CommonRewardNoLimitData noLimitData) { }

	// RVA: 0x31CE244 Offset: 0x31CE244 VA: 0x31CE244
	private void SetCityHeroIntervalExtraInfo() { }

	// RVA: 0x31CE2A0 Offset: 0x31CE2A0 VA: 0x31CE2A0
	private void SetIntervalExtraInfo() { }

	// RVA: 0x31BBFC0 Offset: 0x31BBFC0 VA: 0x31BBFC0
	public bool IsSelectAllOptionalBundleItem() { }

	// RVA: 0x31BD3D4 Offset: 0x31BD3D4 VA: 0x31BD3D4
	private bool CanOnlyObtainOnce(OptionalBundleShowData data) { }

	// RVA: 0x31CE2FC Offset: 0x31CE2FC VA: 0x31CE2FC
	public EOptionalBundleViewsType GetOptionalBundleViewsType() { }

	// RVA: 0x31C50EC Offset: 0x31C50EC VA: 0x31C50EC
	public void SetOpenOptionalBundleRequestList(ICollection<uint> filterList) { }

	// RVA: 0x31CE35C Offset: 0x31CE35C VA: 0x31CE35C
	private bool CheckRewardListIsAllQuickMessage() { }

	// RVA: 0x31C28E4 Offset: 0x31C28E4 VA: 0x31C28E4
	private bool CheckRewardListContainQuickMessage() { }

	// RVA: 0x31C4BDC Offset: 0x31C4BDC VA: 0x31C4BDC
	private bool ShowTokenTowerProgress() { }

	// RVA: 0x31CE544 Offset: 0x31CE544 VA: 0x31CE544
	public List<CommonRewardItemInfo> GetRewardList() { }

	// RVA: 0x31C4CF4 Offset: 0x31C4CF4 VA: 0x31C4CF4
	private bool ShowVirtualBrandCollectionValue() { }

	// RVA: 0x31CE5A4 Offset: 0x31CE5A4 VA: 0x31CE5A4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x31CE614 Offset: 0x31CE614 VA: 0x31CE614 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x31CE744 Offset: 0x31CE744 VA: 0x31CE744 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x31CE898 Offset: 0x31CE898 VA: 0x31CE898
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31CEE3C Offset: 0x31CEE3C VA: 0x31CEE3C
	private void <ShowViewNoLimit>b__171_0() { }

	// RVA: 0x31CEE40 Offset: 0x31CEE40 VA: 0x31CEE40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31CEE48 Offset: 0x31CEE48 VA: 0x31CEE48
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x31CEE50 Offset: 0x31CEE50 VA: 0x31CEE50
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x31CEE58 Offset: 0x31CEE58 VA: 0x31CEE58
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x31CEE60 Offset: 0x31CEE60 VA: 0x31CEE60
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x31CEE68 Offset: 0x31CEE68 VA: 0x31CEE68
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x31CEE70 Offset: 0x31CEE70 VA: 0x31CEE70
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x31CEE78 Offset: 0x31CEE78 VA: 0x31CEE78
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x31CEE80 Offset: 0x31CEE80 VA: 0x31CEE80
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x31CEE88 Offset: 0x31CEE88 VA: 0x31CEE88
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x31CEE90 Offset: 0x31CEE90 VA: 0x31CEE90
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20673
{

	// Fields
	public static readonly UIGachaIIVTWRewardWndController.<>c <>9; // 0x0
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_0; // 0x8
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_1; // 0x10
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_2; // 0x18
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_3; // 0x20
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_4; // 0x28
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_5; // 0x30
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_6; // 0x38
	public static Converter<UIGachaIIVTWRewardItemHelper, Transform> <>9__217_7; // 0x40
	public static Converter<ExchangedAward, CommonRewardItemInfo> <>9__284_0; // 0x48

	// Methods

	// RVA: 0x31D00E4 Offset: 0x31D00E4 VA: 0x31D00E4
	private static void .cctor() { }

	// RVA: 0x31D0148 Offset: 0x31D0148 VA: 0x31D0148
	public void .ctor() { }

	// RVA: 0x31D0150 Offset: 0x31D0150 VA: 0x31D0150
	internal Transform <SetRewardItemView>b__217_0(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D0168 Offset: 0x31D0168 VA: 0x31D0168
	internal Transform <SetRewardItemView>b__217_1(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D0180 Offset: 0x31D0180 VA: 0x31D0180
	internal Transform <SetRewardItemView>b__217_2(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D0198 Offset: 0x31D0198 VA: 0x31D0198
	internal Transform <SetRewardItemView>b__217_3(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D01B0 Offset: 0x31D01B0 VA: 0x31D01B0
	internal Transform <SetRewardItemView>b__217_4(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D01C8 Offset: 0x31D01C8 VA: 0x31D01C8
	internal Transform <SetRewardItemView>b__217_5(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D01E0 Offset: 0x31D01E0 VA: 0x31D01E0
	internal Transform <SetRewardItemView>b__217_6(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D01F8 Offset: 0x31D01F8 VA: 0x31D01F8
	internal Transform <SetRewardItemView>b__217_7(UIGachaIIVTWRewardItemHelper helper) { }

	// RVA: 0x31D0210 Offset: 0x31D0210 VA: 0x31D0210
	internal CommonRewardItemInfo <DefOpenAction>b__284_0(ExchangedAward item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass195_0 // TypeDefIndex: 20674
{

	// Fields
	public UILabel label; // 0x10
	public int symbolIdx; // 0x18
	public StringBuilder sb; // 0x20
	public UIGachaIIVTWRewardWndController <>4__this; // 0x28
	public int totalNeedChangeNum; // 0x30
	public uint returnItemNum; // 0x34

	// Methods

	// RVA: 0x31D021C Offset: 0x31D021C VA: 0x31D021C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass195_1 // TypeDefIndex: 20675
{

	// Fields
	public KeyValuePair<uint, uint> kv; // 0x10
	public UIGachaIIVTWRewardWndController.<>c__DisplayClass195_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x31D0224 Offset: 0x31D0224 VA: 0x31D0224
	public void .ctor() { }

	// RVA: 0x31D022C Offset: 0x31D022C VA: 0x31D022C
	internal void <GetReturnTokenAsStringAndPreSetLabelSymbol>b__0(bool downloadSuccess, string iconName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass211_0 // TypeDefIndex: 20676
{

	// Fields
	public UIGachaIIVTWRewardWndController <>4__this; // 0x10
	public CommonRewardItemInfo info; // 0x18

	// Methods

	// RVA: 0x31D0450 Offset: 0x31D0450 VA: 0x31D0450
	public void .ctor() { }

	// RVA: 0x31D0458 Offset: 0x31D0458 VA: 0x31D0458
	internal void <ShowRewardFeatureViewNew>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass212_0 // TypeDefIndex: 20677
{

	// Fields
	public Action afterFeatureClose; // 0x10
	public CommonRewardItemInfo info; // 0x18

	// Methods

	// RVA: 0x31D06CC Offset: 0x31D06CC VA: 0x31D06CC
	public void .ctor() { }

	// RVA: 0x31D06D4 Offset: 0x31D06D4 VA: 0x31D06D4
	internal void <ShowRewardFeatureWithInterval>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass214_0 // TypeDefIndex: 20678
{

	// Fields
	public UIGachaIIVTWRewardWndController <>4__this; // 0x10
	public bool needProcessExtraAward; // 0x18

	// Methods

	// RVA: 0x31D0858 Offset: 0x31D0858 VA: 0x31D0858
	public void .ctor() { }

	// RVA: 0x31D0860 Offset: 0x31D0860 VA: 0x31D0860
	internal void <ShowRewardsAtFirst>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass222_0 // TypeDefIndex: 20679
{

	// Fields
	public UIGachaIIVTWRewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x31D0884 Offset: 0x31D0884 VA: 0x31D0884
	public void .ctor() { }

	// RVA: 0x31D088C Offset: 0x31D088C VA: 0x31D088C
	internal void <ShowGuaranteedDrop>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass223_0 // TypeDefIndex: 20680
{

	// Fields
	public UIGachaIIVTWRewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x31D0B60 Offset: 0x31D0B60 VA: 0x31D0B60
	public void .ctor() { }

	// RVA: 0x31D0B68 Offset: 0x31D0B68 VA: 0x31D0B68
	internal void <ShowGachaTipsView>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass249_0 // TypeDefIndex: 20681
{

	// Fields
	public UIGachaIIVTWRewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x31D0E6C Offset: 0x31D0E6C VA: 0x31D0E6C
	public void .ctor() { }

	// RVA: 0x31D0E74 Offset: 0x31D0E74 VA: 0x31D0E74
	internal void <StartPermanentStep4>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 20682
{

	// Fields
	public UIGachaIIVTWRewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x31D0E9C Offset: 0x31D0E9C VA: 0x31D0E9C
	public void .ctor() { }

	// RVA: 0x31D0EA4 Offset: 0x31D0EA4 VA: 0x31D0EA4
	internal void <StartPermanentStep5>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass278_0 // TypeDefIndex: 20683
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x31D0ECC Offset: 0x31D0ECC VA: 0x31D0ECC
	public void .ctor() { }

	// RVA: 0x31D0ED4 Offset: 0x31D0ED4 VA: 0x31D0ED4
	internal bool <FastEquipWithNoLimit>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass278_1 // TypeDefIndex: 20684
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x31D0F04 Offset: 0x31D0F04 VA: 0x31D0F04
	public void .ctor() { }

	// RVA: 0x31D0F0C Offset: 0x31D0F0C VA: 0x31D0F0C
	internal bool <FastEquipWithNoLimit>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass302_0 // TypeDefIndex: 20685
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x31D0F3C Offset: 0x31D0F3C VA: 0x31D0F3C
	public void .ctor() { }

	// RVA: 0x31D0F44 Offset: 0x31D0F44 VA: 0x31D0F44
	internal bool <SetPetSkinToggleInfo>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoHideContent>d__162 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20686
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31D0F74 Offset: 0x31D0F74 VA: 0x31D0F74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31D0FA0 Offset: 0x31D0FA0 VA: 0x31D0FA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31D0FA4 Offset: 0x31D0FA4 VA: 0x31D0FA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31D10B8 Offset: 0x31D10B8 VA: 0x31D10B8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31D10C0 Offset: 0x31D10C0 VA: 0x31D10C0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31D1100 Offset: 0x31D1100 VA: 0x31D1100 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowRewardFeatureViewNew>d__216 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20687
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaIIVTWRewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31D1108 Offset: 0x31D1108 VA: 0x31D1108
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31D1134 Offset: 0x31D1134 VA: 0x31D1134 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31D1138 Offset: 0x31D1138 VA: 0x31D1138 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31D1210 Offset: 0x31D1210 VA: 0x31D1210 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31D1218 Offset: 0x31D1218 VA: 0x31D1218 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31D1258 Offset: 0x31D1258 VA: 0x31D1258 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
