// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICommonRewardWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 20226
{

	// Fields
	public Action m_CloseAction; // 0xF0
	public Action m_OpenAction; // 0xF8
	public Action m_OKAction; // 0x100
	public bool m_BlockAllBtnExceptOKBtn; // 0x108
	public bool m_EnableFastEquip; // 0x109
	public bool m_EnableSparkPetRewardEquip; // 0x10A
	public bool m_UseOKBtnFastEquip; // 0x10B
	public bool m_IsBigPrice; // 0x10C
	public bool m_IsAvatarLink; // 0x10D
	public bool m_ShowPermanent; // 0x10E
	public bool m_CheckPermanentFull; // 0x10F
	public bool m_EnableOptionalSelect; // 0x110
	public bool m_IsHyperBookUnLockHiddenPageFail; // 0x111
	public bool m_EnableOptionalKeyShow; // 0x112
	public string m_OptionalTextKey; // 0x118
	public bool m_EnableOKBtn; // 0x120
	public bool m_HasVoucherGroup; // 0x121
	public bool m_HasBundleOpened; // 0x122
	public int targetPlanIndex; // 0x124
	public uint targetSlot; // 0x128
	public bool m_ReplaceEquippedActiveSkill; // 0x12C
	private bool m_HasRejectedQuickEquip; // 0x12D
	public uint m_CurrencyRefund; // 0x130
	public uint m_DoubleWheelGrandPrizeSequence; // 0x134
	public int m_GachaBundleOpenedNum; // 0x138
	public int m_GachaBoxOpenedNum; // 0x13C
	public bool m_HasGachaTips; // 0x140
	public List<string> m_CustomTipTexts; // 0x148
	private int m_CustomTipIndex; // 0x150
	private bool m_BundleOpenFinished; // 0x154
	private bool m_CanShowBtnGroup; // 0x155
	private UICommonRewardBundleNotificationController m_BundleNotiCtrl; // 0x158
	public bool m_InvokeCloseActionAfterAllWndClose; // 0x160
	public bool m_AutoOpenWhenReady; // 0x161
	public float m_AutoOpenDelay; // 0x164
	private bool m_UseGachaStyleAutoOpen; // 0x168
	public Dictionary<ulong, uint> itemActivityIds; // 0x170
	public uint row_id; // 0x178
	private uint m_OptionalTaskRewardID; // 0x17C
	private uint m_OptionalBundleItemRepeatChooseOrder; // 0x180
	private EOptionalBundleViewsType m_OptionalBundleViewsType; // 0x184
	private const string OptionalBundleSelectKey1 = "T_41_X_REWARDWIN_SELECT_1";
	private const string OptionalBundleSelectKey2 = "T_41_X_REWARDWIN_SELECT_2";
	private const string OptionalBundleSelectKey3 = "T_41_X_REWARDWIN_SELECT_3";
	private const string OptionalBundleSelectKey4 = "T_41_X_REWARDWIN_SELECT_4";
	private const string OptionalBundleSelectKey5 = "T_41_X_REWARDWIN_SELECT_5";
	private const float CUSTOM_TIP_FADE_DURATION = 0.3;
	private const float CUSTOM_TIP_HOLD_DURATION = 3;
	private UICommonRewardWndView m_View; // 0x188
	private CommonRewardWindowStyleBaseController m_StyleBaseController; // 0x190
	private CommonRewardWnd_BGStyle_CommonView m_StyleView; // 0x198
	private UICommonRewardItemController m_ExtraReward; // 0x1A0
	private CommonRewardItemInfo m_FreeRewardInfo; // 0x1A8
	private CommonRewardItemInfo m_ExtraRewardInfo; // 0x1B0
	private List<CommonRewardItemInfo> m_RewardInfoList; // 0x1B8
	private List<CommonRewardItemInfo> m_BeforeOpenBundleRewardInfoList; // 0x1C0
	private readonly List<CommonRewardItemInfo> m_AutoOpenBoxExpandedRewardInfoList; // 0x1C8
	private HashSet<ulong> m_WeaponSkinNeedToMergeSet; // 0x1D0
	private readonly List<CommonRewardItemInfo> m_RewardFeatureInfoList; // 0x1D8
	private readonly HashSet<uint> m_FeatureShownItemIDSet; // 0x1E0
	private readonly Dictionary<int, CommonRewardItemInfo> m_RewardFeatureIndexDic; // 0x1E8
	private readonly Dictionary<uint, OptionalBundleShowData> m_DicOrderToOptionalBundleShowData; // 0x1F0
	private UIVirtualBrandCollectionValueIncreaseWndController m_VirtualBrandCtrl; // 0x1F8
	private UIEmoteGoVault m_EmoteGoVaultCtrl; // 0x200
	private UICommonRewardGoPosController m_GoVaultCtrl; // 0x208
	private UICommonRewardWndController.GoVaultType m_CurrentGoVaultType; // 0x210
	private UIModelLoadout m_ModelLoadout; // 0x218
	private UIModelRandomCollection m_ModelRandomColletion; // 0x220
	private UIModelInventory m_ModelInventory; // 0x228
	private UIModelPrime m_ModelPrime; // 0x230
	private UIModelIPCollab m_ModelIPCollab; // 0x238
	private uint m_AllRewardScrollviewDelay; // 0x240
	private int m_CurRewardIdx; // 0x244
	private int m_FeatureIndex; // 0x248
	private uint m_TokenID; // 0x24C
	private uint m_ShowRewardDC; // 0x250
	private uint m_ScrollviewDC; // 0x254
	private bool m_IsLastWnd; // 0x258
	public uint m_SelectAvatarID; // 0x25C
	public uint m_SelectPetId; // 0x260
	public bool m_ChildWndKeepStyle; // 0x264
	private bool m_HasBundle; // 0x265
	public AutoOpenBoxBundleData m_AutoOpenBoxBundleData; // 0x268
	private UIFrontEndPreviewQuickMessageLinkController m_QuickMessageLinkCtrl; // 0x270
	private UIQuickMessagePreviewController m_QuickMessagePreviewCtrl; // 0x278
	private UIRewardUpgradableCallsignFloatWindowController m_UpgradableCallsignFloatCtrl; // 0x280
	private int m_RankCallsignDisplayRankCnt; // 0x288
	private readonly HashSet<UICommonRewardItemController> m_RankCallsignVfxPendingControllers; // 0x290
	private bool m_HasTreesureBoxOnlyOne; // 0x298
	private bool m_ForceShowRewardFeaure; // 0x299
	public uint m_GachaId; // 0x29C
	public uint m_DrawShopId; // 0x2A0
	public GachaLuckyData m_GachaLuckyData; // 0x2A8
	public bool m_IsCompletionExtraRewardGifted; // 0x2B0
	private UIGachaTokenTowerCompletionTipController m_CompletionTipCtrl; // 0x2B8
	public Dictionary<uint, uint> m_SelectPetSkinDict; // 0x2C0
	private const int m_MaxRewardCnt1Row = 5;
	private const int m_SixColomnTwoRow = 12;
	private const uint m_FFTokenID = 271387055;
	private float m_ShowRewardSecondInterval; // 0x2C8
	private bool m_Instant; // 0x2CC
	private bool m_First; // 0x2CD
	private bool m_IsShowAll; // 0x2CE
	private bool m_IsDestory; // 0x2CF
	private UIBooyahPassUnlockedSharePopupWndController m_BPUnlockShareCtrl; // 0x2D0
	private UIBooyahPassPrivilegeWndController m_BPPrivilegeCtrl; // 0x2D8
	private bool m_IsCrate; // 0x2E0
	private bool m_HasShownFinished; // 0x2E1
	private bool m_UseNewItem; // 0x2E2
	private bool m_OnlyHasOneRandomCollectionItem; // 0x2E3
	private uint m_GoVaultItemID; // 0x2E4
	private bool m_ShowTween; // 0x2E8
	private GameObject m_FastEquipNormalBg; // 0x2F0
	private GameObject m_FastEquipDisableBg; // 0x2F8
	private UILabel m_FastEquipLabel; // 0x300
	private Color m_FastEquipNormalColor; // 0x308
	private Color m_FastEquipDisableColor; // 0x318
	private bool m_HasAvatar; // 0x328
	private bool m_IsOptionalTaskReward; // 0x329
	private bool m_NeedPlayPermanentMergeAnim; // 0x32A
	public bool m_CanPlayWeaponSkinPermanentMergeAnim; // 0x32B
	public bool m_CanPlayWeaponSkinPermanentGrowAnim; // 0x32C
	private bool m_RefreshEasyListInHide; // 0x32D
	private bool m_IgnoreEsc; // 0x32E
	private bool m_HasOpenBtnClicked; // 0x32F
	private bool m_HasChooseBtnClicked; // 0x330
	private UICommonRewardWndController.WndStyleEnum m_wndStyle; // 0x334
	private bool m_EnableShowFeature; // 0x338
	private bool m_SkipBundleOpenAnim; // 0x339
	private bool m_EnableShowBooyahPassExp; // 0x33A
	private UICommonRewardWndController.RepurchaseCurrencyType m_RepurchaseCurrencyType; // 0x33C
	private const string REPURCHASE_DIAMOND_ICON = "UI_Icon_bigdiamond";
	private uint m_RepurchasePrice; // 0x340
	private uint m_RepurchaseCouponCnt; // 0x344
	private string m_RepurchaseCurrencyIcon; // 0x348
	private bool m_RepurchasePrimeGemsAware; // 0x350
	private UICommonRewardWndController.PurchaseDelegate m_PurchaseDelegate; // 0x358
	private int m_EquippedSuccessNum; // 0x360
	private bool m_HaveShowFailTip; // 0x364
	private uint m_AutoCloseDC; // 0x368
	private uint m_AutoOpenDC; // 0x36C
	private bool m_EnableOKBtnClick; // 0x370
	private bool m_HasABNotReadyItem; // 0x371
	private uint m_ShowViewDelayCall; // 0x374
	private uint m_EquipAvatar; // 0x378
	private bool m_EquipCloth; // 0x37C
	private List<uint> m_EquipClothList; // 0x380
	private uint m_PermanentAnimDC; // 0x388
	private uint m_PermanentMergeDc; // 0x38C
	private uint m_PermanentProgressAudioDC; // 0x390
	private bool m_HasPlayedPermanentProgressAudio; // 0x394
	private const float PERMANENT_PROGRESS_AUDIO_DELAY = 0.3;
	private const string DEFAULT_OPEN_SOUND = "SOUND_UI_POP_COMMON_REWARD";
	private bool m_SuppressDefaultOpenSound; // 0x395
	private bool m_HasPlayedDefaultOpenSound; // 0x396
	private bool m_PendingGachaFeatureReturnSound; // 0x397
	private bool m_RepurchaseBtnClick; // 0x398
	public Dictionary<int, CommonRewardNoLimitData> m_NoLimitDataDict; // 0x3A0
	public Dictionary<uint, CommonRewardItemInfo> m_SelectedItemIDToInfoDict; // 0x3A8
	public Dictionary<int, uint> m_EquipedIndexIDToItemIDDict; // 0x3B0
	private Dictionary<uint, uint> m_TokenNums; // 0x3B8
	private List<uint> m_VoucherList; // 0x3C0
	private int m_VoucherIndex; // 0x3C8
	private bool m_VoucherInitFlag; // 0x3CC
	private int OPTIONAL_REWARD_ITEM_MAX_NUM; // 0x3D0
	private HashSet<int> m_DeltaOwnedPetIDSet; // 0x3D8
	private int ForceCancelCount; // 0x3E0
	private bool m_HasNoForcedOpenBundle; // 0x3E4
	private List<uint> m_BundleIDList; // 0x3E8
	private List<CommonRewardItemInfo> m_OptionalBundleInfoList; // 0x3F0
	public Queue<uint> OpenOptionalBundleSelectedOrder; // 0x3F8
	public List<uint> OpenOptionalBundleRequestList; // 0x400
	public uint OpenOptionalBundleCount; // 0x408
	private UIModelCollection m_ModelCollection; // 0x410
	private UIModelGacha m_ModelGacha; // 0x418
	public bool HippoCrisisForceFastEquip; // 0x420
	private bool m_HasSendLuckyLog; // 0x421
	private GameObject m_LuckyVFX; // 0x428
	private const float NOLIMIT_EASYLIST_OFFSET_X = -63;
	private const float LEVELUP_NOLIMIT_EASYLIST_OFFSET_X = 245.2;
	private const float LEVELUP_NOLIMIT_EASYLIST_WIDTH = 500;
	private const float LEVELUP_NOLIMIT_EASYLIST_HEIGHT = 500;
	private const float SEASONLADDER_NOLIMIT_EASYLIST_WIDTH = 661;
	private const float SEASONLADDER_NOLIMIT_EASYLIST_HEIGHT = 500;
	private const float SEASONLADDER_NOLIMIT_EASYLIST_OFFEST_X = 96;
	private const float OPTIONALBUNDLE_NOLIMIT_EASYLIST_OFFEST_Y = 12;
	private const float AUTOOPEN_BUNDLEBOX_DELAYCALL_TIME = 1;
	private const float AUTO_OPEN_WHEN_READY_RETRY_DELAYCALL_TIME = 0.1;
	private const float SEASONLADDER_WITHFIRSTRANK_NOLIMIT_EASYLIST_WIDTH = 700;
	private const int SIX_COLUMN = 6;
	private const int SIX_COLUMN_EXTRA_POS_X = 502;
	private const float SIX_COLUMN_SCROLLVIEW_HEIGHT = 430;
	private bool m_EquipFromFastBuild; // 0x430
	private bool m_EnterCarousel; // 0x431
	private uint m_QuickMessageMsgId; // 0x434

	// Properties
	public uint OptionalBundleItemRepeatChooseOrder { get; set; }
	public uint OptionalTaskRewardID { get; }
	public bool NeedPlayPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentGrowAnim { get; }
	public bool HasRepurchaseBtnClick { get; }

	// Methods

	// RVA: 0x2F88E84 Offset: 0x2F88E84 VA: 0x2F88E84
	public uint get_OptionalBundleItemRepeatChooseOrder() { }

	// RVA: 0x2F88EE4 Offset: 0x2F88EE4 VA: 0x2F88EE4
	public void set_OptionalBundleItemRepeatChooseOrder(uint value) { }

	// RVA: 0x2F88F4C Offset: 0x2F88F4C VA: 0x2F88F4C
	public uint get_OptionalTaskRewardID() { }

	// RVA: 0x2F88FA4 Offset: 0x2F88FA4 VA: 0x2F88FA4
	public bool get_NeedPlayPermanentMergeAnim() { }

	// RVA: 0x2F89004 Offset: 0x2F89004 VA: 0x2F89004
	public bool get_CanPlayWeaponSkinPermanentMergeAnim() { }

	// RVA: 0x2F89064 Offset: 0x2F89064 VA: 0x2F89064
	public bool get_CanPlayWeaponSkinPermanentGrowAnim() { }

	// RVA: 0x2F890C4 Offset: 0x2F890C4 VA: 0x2F890C4
	public bool get_HasRepurchaseBtnClick() { }

	// RVA: 0x2F8911C Offset: 0x2F8911C VA: 0x2F8911C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F891C8 Offset: 0x2F891C8 VA: 0x2F891C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F89F00 Offset: 0x2F89F00 VA: 0x2F89F00 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F89FC0 Offset: 0x2F89FC0 VA: 0x2F89FC0
	private void OnEnable() { }

	// RVA: 0x2F8A2E4 Offset: 0x2F8A2E4 VA: 0x2F8A2E4 Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x2F8A3D0 Offset: 0x2F8A3D0 VA: 0x2F8A3D0 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x2F8A4BC Offset: 0x2F8A4BC VA: 0x2F8A4BC Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2F8A548 Offset: 0x2F8A548 VA: 0x2F8A548 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2F8A7A4 Offset: 0x2F8A7A4 VA: 0x2F8A7A4
	public void SetRewardsData(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, bool isLastWnd = true, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x2F8B068 Offset: 0x2F8B068 VA: 0x2F8B068
	public void SetOptionalRewardData(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x2F8B568 Offset: 0x2F8B568 VA: 0x2F8B568
	public void SetLadderRankData(ELadderRankUpMatchType rankType, string rankName, ResourceID iconRes, uint rank, bool hasFirstRankReward) { }

	// RVA: 0x2F8B7B0 Offset: 0x2F8B7B0 VA: 0x2F8B7B0
	public void SetUnlockMatchRewardData() { }

	// RVA: 0x2F8B990 Offset: 0x2F8B990 VA: 0x2F8B990
	public void ShowView() { }

	// RVA: 0x2F8BB30 Offset: 0x2F8BB30 VA: 0x2F8BB30
	public void SuppressDefaultOpenSound() { }

	// RVA: 0x2F8BB8C Offset: 0x2F8BB8C VA: 0x2F8BB8C
	private void TryPlayDefaultOpenSound() { }

	// RVA: 0x2F8B9E8 Offset: 0x2F8B9E8 VA: 0x2F8B9E8
	public void ShowViewNoLimit() { }

	// RVA: 0x2F8CCAC Offset: 0x2F8CCAC VA: 0x2F8CCAC
	public void ShowHippoCrisisPurchaseView(List<HippoCrisisStoreItemData> itemList) { }

	[IDTag(0)]
	// RVA: 0x2F8D8F4 Offset: 0x2F8D8F4 VA: 0x2F8D8F4
	private void OnHippoCrisisPreStartPurchaseFastEquipFinished(UiHippoCrisisInventoryDragToOtherareaSuccessContext ctx) { }

	[IDTag(1)]
	// RVA: 0x2F8DAC0 Offset: 0x2F8DAC0 VA: 0x2F8DAC0
	private void OnHippoCrisisPreStartPurchaseFastEquipFinished(UiHippoCrisisInventoryItemSplitContext ctx) { }

	// RVA: 0x2F8DB5C Offset: 0x2F8DB5C VA: 0x2F8DB5C
	public void SetRewardContainerPosAndActive(Nullable<float> x, Nullable<float> y, bool active) { }

	// RVA: 0x2F8DDC0 Offset: 0x2F8DDC0 VA: 0x2F8DDC0
	public void SetRewardContainerActive(bool active) { }

	// RVA: 0x2F8DE78 Offset: 0x2F8DE78 VA: 0x2F8DE78
	public void SetWndTitle(string key) { }

	// RVA: 0x2F8DF4C Offset: 0x2F8DF4C VA: 0x2F8DF4C
	public void SetTransferHint(string content) { }

	// RVA: 0x2F8E04C Offset: 0x2F8E04C VA: 0x2F8E04C
	public void SelectWndStyle(UICommonRewardWndController.WndStyleEnum style, object userData) { }

	// RVA: 0x2F8EF40 Offset: 0x2F8EF40 VA: 0x2F8EF40
	public void SetRewardFeatureCfgParamByERewardFeatureType(RewardWndCfg cfg) { }

	// RVA: 0x2F8F060 Offset: 0x2F8F060 VA: 0x2F8F060
	public void EnableShowFeature(bool enableShowFeature) { }

	// RVA: 0x2F8F0C0 Offset: 0x2F8F0C0 VA: 0x2F8F0C0
	public void EnableShowIntervalAnim(bool enableShowOneByOneAnim = false) { }

	[IDTag(0)]
	// RVA: 0x2F8F124 Offset: 0x2F8F124 VA: 0x2F8F124
	public void SetFeatureRewardsParams(RewardWndCfg cfg) { }

	[IDTag(1)]
	// RVA: 0x2F8F43C Offset: 0x2F8F43C VA: 0x2F8F43C
	public void SetFeatureRewardsParams(bool enableShowFeature, bool forceShowRewardFeaure = false, bool isShowAll = false, bool enableShowAnim = false, bool isBigPrice = false, bool skipBundleOpenAnim = false) { }

	[IDTag(1)]
	// RVA: 0x2F8F62C Offset: 0x2F8F62C VA: 0x2F8F62C
	public void EnableBuyAgain(UICommonRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, uint price, string strBtnName, UICommonRewardWndController.PurchaseDelegate purchase, bool primeGemsAware = false) { }

	[IDTag(0)]
	// RVA: 0x2F8FC60 Offset: 0x2F8FC60 VA: 0x2F8FC60
	public void EnableBuyAgain(UICommonRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, string currencyIcon, uint couponCnt, uint price, string strBtnName, UICommonRewardWndController.PurchaseDelegate purchase, bool primeGemsAware = false) { }

	// RVA: 0x2F8FD94 Offset: 0x2F8FD94 VA: 0x2F8FD94
	public bool IsThisWeaponSkinCanbeMerged(uint itemId, int souceType) { }

	// RVA: 0x2F8A8A4 Offset: 0x2F8A8A4 VA: 0x2F8A8A4
	private void InitRewardsNoLimit(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x2F90D90 Offset: 0x2F90D90 VA: 0x2F90D90
	private void BuildAutoOpenBoxExpandedRewardInfoList(List<CommonRewardItemInfo> rewardInfoList, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x2F91ED0 Offset: 0x2F91ED0 VA: 0x2F91ED0
	private static Dictionary<uint, Queue<List<CommonRewardItemInfo>>> BuildAutoOpenBoxActualRewardGroups(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x2F922A4 Offset: 0x2F922A4 VA: 0x2F922A4
	private static bool IsAutoOpenedTreasureBox(CommonRewardItemInfo rewardInfo) { }

	// RVA: 0x2F92380 Offset: 0x2F92380 VA: 0x2F92380
	private CommonRewardItemInfo CreateAutoOpenBoxExpandedRewardInfo(CommonRewardItemInfo actualRewardInfo, CommonRewardItemInfo beforeRewardInfo) { }

	// RVA: 0x2F8FE5C Offset: 0x2F8FE5C VA: 0x2F8FE5C
	private bool CheckNeedToPlayMergeAnim() { }

	// RVA: 0x2F9248C Offset: 0x2F9248C VA: 0x2F9248C
	private void ProcessExtraReward() { }

	// RVA: 0x2F92660 Offset: 0x2F92660 VA: 0x2F92660
	public void InitOptionalTaskRewards(List<CommonRewardItemInfo> infoList) { }

	// RVA: 0x2F8B124 Offset: 0x2F8B124 VA: 0x2F8B124
	private void InitOptionalRewards(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x2F928A8 Offset: 0x2F928A8 VA: 0x2F928A8
	public OptionalBundleShowData GetOptionalShowData(uint order) { }

	// RVA: 0x2F92964 Offset: 0x2F92964 VA: 0x2F92964
	public bool HasOptionalTaskActivityReward(uint itemID, out uint activityId) { }

	// RVA: 0x2F92A2C Offset: 0x2F92A2C VA: 0x2F92A2C
	public void OnOptionalTaskRewardSelected(uint itemID, uint activityId) { }

	// RVA: 0x2F92BA4 Offset: 0x2F92BA4 VA: 0x2F92BA4
	public ICollection<uint> RefreshOptionalViewsNew() { }

	// RVA: 0x2F94060 Offset: 0x2F94060 VA: 0x2F94060
	private void SetExchangeTokenReturnLabel(int totalNeedOpenBundleItemNum, uint returnItemNum, string result) { }

	// RVA: 0x2F933A8 Offset: 0x2F933A8 VA: 0x2F933A8
	private void SetOptionalBundleOwnedItemReturnData(OptionalBundleShowData data, ref uint ownedItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic) { }

	// RVA: 0x2F93578 Offset: 0x2F93578 VA: 0x2F93578
	private void SetOptionalBundleUniqueItemReturnData(OptionalBundleShowData data, ref uint noReturnDataItemNum, ref uint uniqueItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x2F94780 Offset: 0x2F94780 VA: 0x2F94780
	public void RefreshAllOptionalToggle() { }

	// RVA: 0x2F948EC Offset: 0x2F948EC VA: 0x2F948EC
	public void RefreshAllOptionalTaskToggle() { }

	// RVA: 0x2F94360 Offset: 0x2F94360 VA: 0x2F94360
	private void CalOneItemReturnToken(OptionalBundleShowData data, out uint coin, out uint diamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x2F9376C Offset: 0x2F9376C VA: 0x2F9376C
	private void GetReturnTokenAsStringAndPreSetLabelSymbol(UILabel label, uint coin, uint diamond, Dictionary<uint, uint> tokenDic, uint multiple, int totalNeedChangeNum, uint returnItemNum) { }

	// RVA: 0x2F8C8E8 Offset: 0x2F8C8E8 VA: 0x2F8C8E8
	private void AdjustWindowVFX() { }

	// RVA: 0x2F8BD90 Offset: 0x2F8BD90 VA: 0x2F8BD90
	private void AdjustBGViewWithNoLimit() { }

	// RVA: 0x2F8C76C Offset: 0x2F8C76C VA: 0x2F8C76C
	private void AdjustBeforeOpenBundleBGViewWithNoLimit() { }

	// RVA: 0x2F8F31C Offset: 0x2F8F31C VA: 0x2F8F31C
	public void SetForceShowRewardFeaure(bool flag) { }

	// RVA: 0x2F8F37C Offset: 0x2F8F37C VA: 0x2F8F37C
	public void SetShowAll(bool flag) { }

	// RVA: 0x2F8F3DC Offset: 0x2F8F3DC VA: 0x2F8F3DC
	public void SetBigPrice(bool flag) { }

	// RVA: 0x2F914A0 Offset: 0x2F914A0 VA: 0x2F914A0
	private void CheckOnlyHasOneRandomCollectionItemAndCantEquip() { }

	// RVA: 0x2F94A84 Offset: 0x2F94A84 VA: 0x2F94A84
	private void ProcessGachaItemsForGoVault() { }

	// RVA: 0x2F94C88 Offset: 0x2F94C88 VA: 0x2F94C88
	private void CheckForUniqueGoVaultCandidate() { }

	// RVA: 0x2F94EB4 Offset: 0x2F94EB4 VA: 0x2F94EB4
	private bool CanEquipMoreItemsOfType(CommonRewardItemInfo itemInfo) { }

	// RVA: 0x2F95168 Offset: 0x2F95168 VA: 0x2F95168
	private bool IsEmote(CommonRewardItemInfo info) { }

	// RVA: 0x2F94FA0 Offset: 0x2F94FA0 VA: 0x2F94FA0
	private bool IsWeapon(CommonRewardItemInfo info) { }

	// RVA: 0x2F9502C Offset: 0x2F9502C VA: 0x2F9502C
	private UICommonRewardWndController.GoVaultType GetGoVaultType(CommonRewardItemInfo info) { }

	// RVA: 0x2F951F4 Offset: 0x2F951F4 VA: 0x2F951F4
	private UICommonRewardGoPosController CreateGoVaultController(UICommonRewardWndController.GoVaultType goVaultType) { }

	// RVA: 0x2F9537C Offset: 0x2F9537C VA: 0x2F9537C
	private bool IsPhotoGroupTemplate(CommonRewardItemInfo info) { }

	// RVA: 0x2F9152C Offset: 0x2F9152C VA: 0x2F9152C
	private void CheckPhotoGroupTemplateShowGoTakePhoto() { }

	// RVA: 0x2F8C9B4 Offset: 0x2F8C9B4 VA: 0x2F8C9B4
	private void ShowRewardsViewNoLimit() { }

	// RVA: 0x2F95A10 Offset: 0x2F95A10 VA: 0x2F95A10
	private void RefreshOKBtnFastEquip() { }

	// RVA: 0x2F95E40 Offset: 0x2F95E40 VA: 0x2F95E40
	private void ShowGachaLucky() { }

	// RVA: 0x2F96270 Offset: 0x2F96270 VA: 0x2F96270
	private void ShowGachaLuckyEnterVFX() { }

	// RVA: 0x2F90108 Offset: 0x2F90108 VA: 0x2F90108
	public void MergeWeaponSkinItemInfo() { }

	// RVA: 0x2F964EC Offset: 0x2F964EC VA: 0x2F964EC
	public void OnPetToggle(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x2F9657C Offset: 0x2F9657C VA: 0x2F9657C
	private void OnPetToggleWithNoLimit(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x2F969E8 Offset: 0x2F969E8 VA: 0x2F969E8
	public void OnCollectionTypeToggle(uint selectItemId) { }

	// RVA: 0x2F97088 Offset: 0x2F97088 VA: 0x2F97088
	public void OnClothTypeToggle(uint selectItemId) { }

	// RVA: 0x2F97500 Offset: 0x2F97500 VA: 0x2F97500
	public void OnAvatarToggle(uint selectid = 0) { }

	// RVA: 0x2F9756C Offset: 0x2F9756C VA: 0x2F9756C
	public void OnAvatarToggleWithNoLimit(uint selectid = 0) { }

	// RVA: 0x2F978CC Offset: 0x2F978CC VA: 0x2F978CC
	private bool CheckFeatureCanShowNoLimit(CommonRewardItemInfo info) { }

	// RVA: 0x2F95490 Offset: 0x2F95490 VA: 0x2F95490
	private void ShowRewardFeatureViewNew() { }

	// RVA: 0x2F97E38 Offset: 0x2F97E38 VA: 0x2F97E38
	private bool ShowRewardFeatureWithInterval(int i, Action afterFeatureClose) { }

	// RVA: 0x2F98408 Offset: 0x2F98408 VA: 0x2F98408
	public void PlayEasyListIntervalDone() { }

	// RVA: 0x2F97C40 Offset: 0x2F97C40 VA: 0x2F97C40
	private void ShowRewardsAtLast(bool needProcessExtraAward = false) { }

	// RVA: 0x2F989F4 Offset: 0x2F989F4 VA: 0x2F989F4
	private void ShowRewardsViewAtLast(bool needProcessExtraAward = false) { }

	// RVA: 0x2F9B70C Offset: 0x2F9B70C VA: 0x2F9B70C
	private void TryShowOpenBundleView() { }

	[IteratorStateMachine]
	// RVA: 0x2F9BA48 Offset: 0x2F9BA48 VA: 0x2F9BA48
	private IEnumerator CoShowOpenBundle() { }

	// RVA: 0x2F8A130 Offset: 0x2F8A130 VA: 0x2F8A130
	private void ShowFinalBundleRewards() { }

	// RVA: 0x2F9A360 Offset: 0x2F9A360 VA: 0x2F9A360
	private void ShowFreeRewardView() { }

	// RVA: 0x2F99FF4 Offset: 0x2F99FF4 VA: 0x2F99FF4
	private void ShowTitleView() { }

	// RVA: 0x2F98F04 Offset: 0x2F98F04 VA: 0x2F98F04
	private void ShowGuaranteedDrop() { }

	// RVA: 0x2F99408 Offset: 0x2F99408 VA: 0x2F99408
	private void ShowGachaTipsView() { }

	// RVA: 0x2F99B28 Offset: 0x2F99B28 VA: 0x2F99B28
	private void ShowIPCollabTipsView() { }

	// RVA: 0x2F9BAF4 Offset: 0x2F9BAF4 VA: 0x2F9BAF4
	private void ShowCustomTipsView() { }

	// RVA: 0x2F9BDD4 Offset: 0x2F9BDD4 VA: 0x2F9BDD4
	private void PlayCustomTipFadeOut() { }

	// RVA: 0x2F9BFD8 Offset: 0x2F9BFD8 VA: 0x2F9BFD8
	private void OnCustomTipFadedOut() { }

	// RVA: 0x2F9BC18 Offset: 0x2F9BC18 VA: 0x2F9BC18
	private void StopCustomTipRotate() { }

	// RVA: 0x2F8CEBC Offset: 0x2F8CEBC VA: 0x2F8CEBC
	private void ShowBtnsView() { }

	// RVA: 0x2F9C424 Offset: 0x2F9C424 VA: 0x2F9C424
	private bool ShowGachaTokenGroupView() { }

	// RVA: 0x2F9D0A8 Offset: 0x2F9D0A8 VA: 0x2F9D0A8
	private bool ShowExchangeTokenGroupView() { }

	// RVA: 0x2F9DC5C Offset: 0x2F9DC5C VA: 0x2F9DC5C
	private bool ShowDrawShopTokenGroupView() { }

	// RVA: 0x2F9E158 Offset: 0x2F9E158 VA: 0x2F9E158
	private bool ShowNB2RESpecialTokenGroupView() { }

	// RVA: 0x2F9E77C Offset: 0x2F9E77C VA: 0x2F9E77C Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F9E8A0 Offset: 0x2F9E8A0 VA: 0x2F9E8A0 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F9D9B0 Offset: 0x2F9D9B0 VA: 0x2F9D9B0
	private void ConfigExchangeBtn() { }

	// RVA: 0x2F9D814 Offset: 0x2F9D814 VA: 0x2F9D814
	private void SortVoucherList() { }

	// RVA: 0x2F9CAE8 Offset: 0x2F9CAE8 VA: 0x2F9CAE8
	private void InitVoucherView() { }

	// RVA: 0x2F9CFAC Offset: 0x2F9CFAC VA: 0x2F9CFAC
	private void StartVoucherCarousel() { }

	// RVA: 0x2F9E984 Offset: 0x2F9E984 VA: 0x2F9E984 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x2F9E9E4 Offset: 0x2F9E9E4 VA: 0x2F9E9E4
	private void ShowTokenGuide() { }

	// RVA: 0x2F9ED58 Offset: 0x2F9ED58 VA: 0x2F9ED58
	private void OnTokenGuideFinish() { }

	// RVA: 0x2F9F274 Offset: 0x2F9F274 VA: 0x2F9F274
	private void VoucherCarousel(string data) { }

	// RVA: 0x2F9A59C Offset: 0x2F9A59C VA: 0x2F9A59C
	private void ShowRightBottomView() { }

	// RVA: 0x2F9FE8C Offset: 0x2F9FE8C VA: 0x2F9FE8C
	private void RefreshUpgradableCallsignFloatWindow() { }

	// RVA: 0x2FA0228 Offset: 0x2FA0228 VA: 0x2FA0228
	public Vector3 GetUpgradableCallsignFlyTargetWorldPos(Vector3 fallback) { }

	// RVA: 0x2FA0378 Offset: 0x2FA0378 VA: 0x2FA0378
	public void SetRankCallsignDisplayRankCnt(int rankCnt) { }

	// RVA: 0x2FA03D8 Offset: 0x2FA03D8 VA: 0x2FA03D8
	public int GetRankCallsignDisplayRankCnt() { }

	// RVA: 0x2FA0430 Offset: 0x2FA0430 VA: 0x2FA0430
	public void NotifyRankCallsignVfxStarted(UICommonRewardItemController itemController) { }

	// RVA: 0x2FA04F4 Offset: 0x2FA04F4 VA: 0x2FA04F4
	public void NotifyRankCallsignVfxFinished(UICommonRewardItemController itemController) { }

	// RVA: 0x2FA065C Offset: 0x2FA065C VA: 0x2FA065C
	public void SelectRankCallsignRewardItem(CommonRewardItemInfo info) { }

	// RVA: 0x2FA07A8 Offset: 0x2FA07A8 VA: 0x2FA07A8
	private bool TryCollectRankCallsignEquipIds(uint itemId, ref uint headPicId, ref uint bannerId) { }

	// RVA: 0x2F98524 Offset: 0x2F98524 VA: 0x2F98524
	private bool ShowAutoOpenBoxBundleVFX() { }

	// RVA: 0x2FA08B8 Offset: 0x2FA08B8 VA: 0x2FA08B8
	private void TryResumeGachaTips() { }

	// RVA: 0x2F9B178 Offset: 0x2F9B178 VA: 0x2F9B178
	private void ShowOptionalBundleView() { }

	// RVA: 0x2F8A5B4 Offset: 0x2F8A5B4 VA: 0x2F8A5B4
	private void ShowShareButtonView() { }

	// RVA: 0x2F9B374 Offset: 0x2F9B374 VA: 0x2F9B374
	private void ShowGemRefundView() { }

	// RVA: 0x2F8CDC8 Offset: 0x2F8CDC8 VA: 0x2F8CDC8
	private void SetCommonWndVisble(bool flag) { }

	// RVA: 0x2F95888 Offset: 0x2F95888 VA: 0x2F95888
	private void SetHideRefreshEasylistFlag(bool isPlayInterval = false) { }

	// RVA: 0x2F9B3E8 Offset: 0x2F9B3E8 VA: 0x2F9B3E8
	private void CheckAndShowPermanentAnim() { }

	// RVA: 0x2FA0B48 Offset: 0x2FA0B48 VA: 0x2FA0B48
	private void ShowPermanentMerge() { }

	// RVA: 0x2FA0DE8 Offset: 0x2FA0DE8 VA: 0x2FA0DE8
	private void AfterPermanentMerged() { }

	// RVA: 0x2FA0CB0 Offset: 0x2FA0CB0 VA: 0x2FA0CB0
	private void ShowPermanentGrow() { }

	// RVA: 0x2FA0FD0 Offset: 0x2FA0FD0 VA: 0x2FA0FD0
	public void TryPlayPermanentProgressAudio() { }

	// RVA: 0x2FA1110 Offset: 0x2FA1110 VA: 0x2FA1110
	private void PlayPermanentProgressAudio() { }

	// RVA: 0x2FA1210 Offset: 0x2FA1210 VA: 0x2FA1210
	private void StartPermanentStep2() { }

	// RVA: 0x2FA1934 Offset: 0x2FA1934 VA: 0x2FA1934
	private void StartPermanentStep3() { }

	// RVA: 0x2FA1A44 Offset: 0x2FA1A44 VA: 0x2FA1A44
	private void StartPermanentStep4() { }

	// RVA: 0x2FA1340 Offset: 0x2FA1340 VA: 0x2FA1340
	private void ShowBtnGroupForPermanent() { }

	// RVA: 0x2FA1AB4 Offset: 0x2FA1AB4 VA: 0x2FA1AB4
	private void StartPermanentStep5(List<CommonRewardItemInfo> showCongratulationsList, bool skipAnim = true) { }

	// RVA: 0x2FA2010 Offset: 0x2FA2010 VA: 0x2FA2010
	private void ShowEvoGunCustomizedRewardPopupAfterFeature(CommonRewardItemInfo rewardInfo, Action afterFeatureClose) { }

	// RVA: 0x2F96060 Offset: 0x2F96060 VA: 0x2F96060
	private void TryPlayGachaFeatureReturnSound() { }

	// RVA: 0x2FA2124 Offset: 0x2FA2124 VA: 0x2FA2124
	private bool TryShowEvoGunCustomizedRewardPopup(CommonRewardItemInfo rewardInfo) { }

	// RVA: 0x2F9B480 Offset: 0x2F9B480 VA: 0x2F9B480
	private void CheckPermanentFull() { }

	// RVA: 0x2FA23FC Offset: 0x2FA23FC VA: 0x2FA23FC
	public void RefreshCurrencyCountDown(DateTime time) { }

	// RVA: 0x2F8F7A8 Offset: 0x2F8F7A8 VA: 0x2F8F7A8
	private void RefreshBuyAgainBtnView(ResourceID couponResId) { }

	// RVA: 0x2FA25B0 Offset: 0x2FA25B0 VA: 0x2FA25B0
	private bool UsePrimeGemsRepurchase() { }

	// RVA: 0x2FA26D0 Offset: 0x2FA26D0 VA: 0x2FA26D0
	private void RefreshPrimeGemsDiamondRepurchase() { }

	// RVA: 0x2FA280C Offset: 0x2FA280C VA: 0x2FA280C
	private void RefreshPrimeGemsMixedRepurchase(ResourceID couponResId) { }

	// RVA: 0x2FA2A3C Offset: 0x2FA2A3C VA: 0x2FA2A3C
	private void SplitGemCost(uint gemCost, out int primeGemsUsed, out int diamondUsed) { }

	// RVA: 0x2FA29D0 Offset: 0x2FA29D0 VA: 0x2FA29D0
	private int GetUsablePrimeGems() { }

	// RVA: 0x2FA2B18 Offset: 0x2FA2B18 VA: 0x2FA2B18
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x2FA2BA8 Offset: 0x2FA2BA8 VA: 0x2FA2BA8
	private void BannerEquipWithNoLimit(uint itemID, bool data0, bool data2) { }

	// RVA: 0x2FA3184 Offset: 0x2FA3184 VA: 0x2FA3184
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x2FA3260 Offset: 0x2FA3260 VA: 0x2FA3260
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x2FA338C Offset: 0x2FA338C VA: 0x2FA338C
	private void CommonEquipWithNoLimit(List<uint> idList, bool data0, bool data2) { }

	// RVA: 0x2FA37F0 Offset: 0x2FA37F0 VA: 0x2FA37F0
	public void RemoveWeaponSkinsInNewItemCache(IEnumerable<uint> Ids) { }

	// RVA: 0x2FA3BE8 Offset: 0x2FA3BE8 VA: 0x2FA3BE8
	private void OnEmoteEquipResult(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x2FA3C78 Offset: 0x2FA3C78 VA: 0x2FA3C78
	private void EmoteEquipWithNoLimit(uint emoteId, bool data0, bool data2) { }

	// RVA: 0x2FA3FB0 Offset: 0x2FA3FB0 VA: 0x2FA3FB0
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x2FA4114 Offset: 0x2FA4114 VA: 0x2FA4114
	private void OnAvatarEquipResult(UiAvatarUpdateContext ctx) { }

	// RVA: 0x2FA2F8C Offset: 0x2FA2F8C VA: 0x2FA2F8C
	public void OnEquipSuccess(bool isTipShow = true, int selectCount = 0) { }

	// RVA: 0x2FA45F4 Offset: 0x2FA45F4 VA: 0x2FA45F4
	private void TryCompleteFastEquip(int selectCount, bool isTipShow = false) { }

	// RVA: 0x2FA3080 Offset: 0x2FA3080 VA: 0x2FA3080
	public void OnEquipFail() { }

	// RVA: 0x2FA4694 Offset: 0x2FA4694 VA: 0x2FA4694
	private void ShowResult(bool isTipShow = true) { }

	// RVA: 0x2F9B910 Offset: 0x2F9B910 VA: 0x2F9B910
	private void TryAutoOpenWhenReady() { }

	// RVA: 0x2FA4940 Offset: 0x2FA4940 VA: 0x2FA4940
	private void AutoOpenWhenReady() { }

	// RVA: 0x2FA488C Offset: 0x2FA488C VA: 0x2FA488C
	private void CancelAutoOpenDelayCall() { }

	// RVA: 0x2F8D990 Offset: 0x2F8D990 VA: 0x2F8D990
	private void AutoClose() { }

	// RVA: 0x2FA4C48 Offset: 0x2FA4C48 VA: 0x2FA4C48
	private void OnClose() { }

	// RVA: 0x2F9EE90 Offset: 0x2F9EE90 VA: 0x2F9EE90
	private void OnOKBtnClick() { }

	// RVA: 0x2FA5044 Offset: 0x2FA5044 VA: 0x2FA5044
	private void OnOKBtnFastEquipChanged() { }

	// RVA: 0x2FA4B8C Offset: 0x2FA4B8C VA: 0x2FA4B8C
	private void OnOpenBtnClick() { }

	// RVA: 0x2FA59A4 Offset: 0x2FA59A4 VA: 0x2FA59A4
	private void OnChooseBtnClick() { }

	// RVA: 0x2FA5A3C Offset: 0x2FA5A3C VA: 0x2FA5A3C Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x2FA42DC Offset: 0x2FA42DC VA: 0x2FA42DC
	private void UpdateAvatarClothData(uint itemID) { }

	// RVA: 0x2FA5B30 Offset: 0x2FA5B30 VA: 0x2FA5B30
	public void OnToggleSelected() { }

	// RVA: 0x2FA5450 Offset: 0x2FA5450 VA: 0x2FA5450
	public void RefreshCurrentItemToggleState() { }

	// RVA: 0x2FA5DF0 Offset: 0x2FA5DF0 VA: 0x2FA5DF0
	private void OnFastEquipClick() { }

	// RVA: 0x2FA5E68 Offset: 0x2FA5E68 VA: 0x2FA5E68
	private bool TryFastEquipSparkPetReward() { }

	// RVA: 0x2FA98F0 Offset: 0x2FA98F0 VA: 0x2FA98F0
	private void RefreshSparkPetAppearanceRewardPresentation(UIModelSparkPet modelSparkPet, uint itemID) { }

	// RVA: 0x2FA61D4 Offset: 0x2FA61D4 VA: 0x2FA61D4
	private void FastEquipWithNoLimit() { }

	// RVA: 0x2FA9A20 Offset: 0x2FA9A20 VA: 0x2FA9A20
	private List<CommonRewardItemInfo> SortClothesInfoByLinkSetID(ICollection<CommonRewardItemInfo> infoList) { }

	// RVA: 0x2FAA43C Offset: 0x2FAA43C VA: 0x2FAA43C
	private bool CheckItemABReady(CSSharedItemData itemData) { }

	// RVA: 0x2FAA514 Offset: 0x2FAA514 VA: 0x2FAA514
	private void OnRepurchaseBtnClick() { }

	// RVA: 0x2FAA5FC Offset: 0x2FAA5FC VA: 0x2FAA5FC
	private void OnSkipMaskClick() { }

	// RVA: 0x2FAA670 Offset: 0x2FAA670 VA: 0x2FAA670
	private void OnSkipPermanentMergeMaskClick() { }

	// RVA: 0x2FAA758 Offset: 0x2FAA758 VA: 0x2FAA758
	public void OnShareBtnClick() { }

	// RVA: 0x2FAA9B8 Offset: 0x2FAA9B8 VA: 0x2FAA9B8
	private void OnGemRefundTipsBtnClick() { }

	// RVA: 0x2FAACAC Offset: 0x2FAACAC VA: 0x2FAACAC
	private void OnGoToExchangeClick() { }

	// RVA: 0x2FA5654 Offset: 0x2FA5654 VA: 0x2FA5654
	private void DefOpenAction() { }

	// RVA: 0x2FAAE10 Offset: 0x2FAAE10 VA: 0x2FAAE10
	public void AutoOpenOptionalBundle() { }

	// RVA: 0x2FAB038 Offset: 0x2FAB038 VA: 0x2FAB038
	public void SetUseNewItem() { }

	// RVA: 0x2F8E594 Offset: 0x2F8E594 VA: 0x2F8E594
	private void CreateWndStyle(object userData) { }

	// RVA: 0x2F8ECF8 Offset: 0x2F8ECF8 VA: 0x2F8ECF8
	private void ApplyStyleGlassBG() { }

	// RVA: 0x2FAB094 Offset: 0x2FAB094 VA: 0x2FAB094
	public void OnLastWndOpen() { }

	// RVA: 0x2FAB108 Offset: 0x2FAB108 VA: 0x2FAB108
	private bool HasSingleRewardItem() { }

	// RVA: 0x2F961E4 Offset: 0x2F961E4 VA: 0x2F961E4
	private bool HideToggleByCommonRule() { }

	// RVA: 0x2FAB19C Offset: 0x2FAB19C VA: 0x2FAB19C
	public bool HideToggle() { }

	// RVA: 0x2FAB2B8 Offset: 0x2FAB2B8 VA: 0x2FAB2B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2FAB3D4 Offset: 0x2FAB3D4 VA: 0x2FAB3D4
	private void CheckItemExceedMaxNum() { }

	// RVA: 0x2FAB868 Offset: 0x2FAB868 VA: 0x2FAB868 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2FABE64 Offset: 0x2FABE64 VA: 0x2FABE64
	public bool HasAvatar() { }

	// RVA: 0x2F9124C Offset: 0x2F9124C VA: 0x2F9124C
	private void SetFeatureData(CommonRewardItemInfo info, int index) { }

	// RVA: 0x2F902DC Offset: 0x2F902DC VA: 0x2F902DC
	private void SetBundleData(CommonRewardItemInfo info) { }

	// RVA: 0x2F913B4 Offset: 0x2F913B4 VA: 0x2F913B4
	private void SetBoxData() { }

	[IDTag(1)]
	// RVA: 0x2FABEBC Offset: 0x2FABEBC VA: 0x2FABEBC
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, bool mustGrandPrize = false) { }

	[IDTag(2)]
	// RVA: 0x2FABF6C Offset: 0x2FABF6C VA: 0x2FABF6C
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x2F905FC Offset: 0x2F905FC VA: 0x2F905FC
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x2FAC024 Offset: 0x2FAC024 VA: 0x2FAC024
	private bool TrySetSparkPetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData) { }

	// RVA: 0x2FA9738 Offset: 0x2FA9738 VA: 0x2FA9738
	private bool TryGetSparkPetRewardEquipInfo(CommonRewardItemInfo info, out UICommonRewardWndController.SparkPetRewardEquipType equipType, out uint equipValue) { }

	// RVA: 0x2F90178 Offset: 0x2F90178 VA: 0x2F90178
	private void SetIsReward(CommonRewardItemInfo info) { }

	// RVA: 0x2F901F8 Offset: 0x2F901F8 VA: 0x2F901F8
	private void SetBooyahPassExp(CommonRewardItemInfo info, ref uint bpExpIncre) { }

	[IDTag(1)]
	// RVA: 0x2FAC330 Offset: 0x2FAC330 VA: 0x2FAC330
	private void SetClothToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x2F91750 Offset: 0x2F91750 VA: 0x2F91750
	private void SetClothToggleInfo(CommonRewardItemInfo info, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x2F91B40 Offset: 0x2F91B40 VA: 0x2F91B40
	private void SetPetSkinToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	// RVA: 0x2FAC148 Offset: 0x2FAC148 VA: 0x2FAC148
	private bool IsItemCanEquip(CommonRewardItemInfo info) { }

	// RVA: 0x2FA2EE0 Offset: 0x2FA2EE0 VA: 0x2FA2EE0
	private List<uint> GetSelectedItemIDList() { }

	// RVA: 0x2FAC3B8 Offset: 0x2FAC3B8 VA: 0x2FAC3B8
	public bool ShowTween() { }

	// RVA: 0x2FAC418 Offset: 0x2FAC418 VA: 0x2FAC418
	public UICommonRewardWndController.WndStyleEnum GetWndStyle() { }

	// RVA: 0x2FAC478 Offset: 0x2FAC478 VA: 0x2FAC478
	public bool UseNewItem() { }

	// RVA: 0x2FAC4D8 Offset: 0x2FAC4D8 VA: 0x2FAC4D8
	public bool IsOptionalTaskReward() { }

	// RVA: 0x2F95418 Offset: 0x2F95418 VA: 0x2F95418
	public bool PlayInterval() { }

	// RVA: 0x2FAC538 Offset: 0x2FAC538 VA: 0x2FAC538
	public bool IsCurIndexInNoLimitDataDict(int index, out CommonRewardNoLimitData noLimitData) { }

	// RVA: 0x2F95CF8 Offset: 0x2F95CF8 VA: 0x2F95CF8
	private void SetIntervalExtraInfo() { }

	// RVA: 0x2F932F4 Offset: 0x2F932F4 VA: 0x2F932F4
	public bool IsSelectAllOptionalBundleItem() { }

	// RVA: 0x2F927C4 Offset: 0x2F927C4 VA: 0x2F927C4
	private bool CanOnlyObtainOnce(OptionalBundleShowData data) { }

	// RVA: 0x2FAC60C Offset: 0x2FAC60C VA: 0x2FAC60C
	public EOptionalBundleViewsType GetOptionalBundleViewsType() { }

	// RVA: 0x2FA09B4 Offset: 0x2FA09B4 VA: 0x2FA09B4
	public void SetOpenOptionalBundleRequestList(ICollection<uint> filterList) { }

	// RVA: 0x2F9B52C Offset: 0x2F9B52C VA: 0x2F9B52C
	private bool CheckRewardListIsAllQuickMessage() { }

	// RVA: 0x2F9C26C Offset: 0x2F9C26C VA: 0x2F9C26C
	private bool CheckRewardListContainQuickMessage() { }

	// RVA: 0x2F9F75C Offset: 0x2F9F75C VA: 0x2F9F75C
	private bool ShowTokenTowerProgress() { }

	// RVA: 0x2F9FC6C Offset: 0x2F9FC6C VA: 0x2F9FC6C
	private bool ShowDrawShopTowerProgress() { }

	// RVA: 0x2FAC664 Offset: 0x2FAC664 VA: 0x2FAC664
	public List<CommonRewardItemInfo> GetRewardList() { }

	// RVA: 0x2F9F874 Offset: 0x2F9F874 VA: 0x2F9F874
	private bool ShowVirtualBrandCollectionValue() { }

	// RVA: 0x2FAC6BC Offset: 0x2FAC6BC VA: 0x2FAC6BC Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2FAC72C Offset: 0x2FAC72C VA: 0x2FAC72C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2FA4EBC Offset: 0x2FA4EBC VA: 0x2FA4EBC
	private void ExecuteOriginalOKBtnClickActions() { }

	[IteratorStateMachine]
	// RVA: 0x2FAC85C Offset: 0x2FAC85C VA: 0x2FAC85C
	private IEnumerator BPCardUnlockWithControllerContextCoroutine(bool isPremiumPlus) { }

	[IteratorStateMachine]
	// RVA: 0x2FAC920 Offset: 0x2FAC920 VA: 0x2FAC920
	private IEnumerator DelayShowEvoAccessWndCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x2FA4DEC Offset: 0x2FA4DEC VA: 0x2FA4DEC
	private IEnumerator BeforeOnOKBtnClickActionExecuteCoroutine(List<Func<IEnumerator>> actionList) { }

	// RVA: 0x2FA4CAC Offset: 0x2FA4CAC VA: 0x2FA4CAC
	private bool CheckRewardContainsBPCard() { }

	// RVA: 0x2FAC9B8 Offset: 0x2FAC9B8 VA: 0x2FAC9B8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2FACB44 Offset: 0x2FACB44 VA: 0x2FACB44 Slot: 60
	public override int MinGroupDepth() { }

	// RVA: 0x2FACBF4 Offset: 0x2FACBF4 VA: 0x2FACBF4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2FAD170 Offset: 0x2FAD170 VA: 0x2FAD170
	private void <ShowViewNoLimit>b__226_0() { }

	[CompilerGenerated]
	// RVA: 0x2FAD174 Offset: 0x2FAD174 VA: 0x2FAD174
	private void <PlayEasyListIntervalDone>b__293_0() { }

	[CompilerGenerated]
	// RVA: 0x2FAD17C Offset: 0x2FAD17C VA: 0x2FAD17C
	private void <NotifyRankCallsignVfxFinished>b__330_0() { }

	[CompilerGenerated]
	// RVA: 0x2FAD260 Offset: 0x2FAD260 VA: 0x2FAD260
	private void <TryShowEvoGunCustomizedRewardPopup>b__353_0() { }

	[CompilerGenerated]
	// RVA: 0x2FAD2AC Offset: 0x2FAD2AC VA: 0x2FAD2AC
	private IEnumerator <OnOKBtnClick>b__381_0() { }

	// RVA: 0x2FAD2B0 Offset: 0x2FAD2B0 VA: 0x2FAD2B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FAD2B8 Offset: 0x2FAD2B8 VA: 0x2FAD2B8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2FAD2C0 Offset: 0x2FAD2C0 VA: 0x2FAD2C0
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x2FAD2C8 Offset: 0x2FAD2C8 VA: 0x2FAD2C8
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2FAD2D0 Offset: 0x2FAD2D0 VA: 0x2FAD2D0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2FAD2D8 Offset: 0x2FAD2D8 VA: 0x2FAD2D8
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x2FAD2E0 Offset: 0x2FAD2E0 VA: 0x2FAD2E0
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x2FAD2E8 Offset: 0x2FAD2E8 VA: 0x2FAD2E8
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x2FAD2F0 Offset: 0x2FAD2F0 VA: 0x2FAD2F0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2FAD2F8 Offset: 0x2FAD2F8 VA: 0x2FAD2F8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2FAD300 Offset: 0x2FAD300 VA: 0x2FAD300
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2FAD308 Offset: 0x2FAD308 VA: 0x2FAD308
	public int <>iFixBaseProxy_MinGroupDepth() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GoVaultType // TypeDefIndex: 20203
{

	// Fields
	public int value__; // 0x0
	public const UICommonRewardWndController.GoVaultType None = 0;
	public const UICommonRewardWndController.GoVaultType Emote = 1;
	public const UICommonRewardWndController.GoVaultType Collection = 2;
	public const UICommonRewardWndController.GoVaultType Weapon = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum WndStyleEnum // TypeDefIndex: 20204
{

	// Fields
	public int value__; // 0x0
	public const UICommonRewardWndController.WndStyleEnum COMMON = 0;
	public const UICommonRewardWndController.WndStyleEnum BRIGHT1 = 1;
	public const UICommonRewardWndController.WndStyleEnum LEGENDDOWBLEROW = 2;
	public const UICommonRewardWndController.WndStyleEnum LEGENDONEROW = 3;
	public const UICommonRewardWndController.WndStyleEnum NEWONEROW = 4;
	public const UICommonRewardWndController.WndStyleEnum NEWDOUBLEROW = 5;
	public const UICommonRewardWndController.WndStyleEnum Hurricane = 6;
	public const UICommonRewardWndController.WndStyleEnum BOYBANDB = 7;
	public const UICommonRewardWndController.WndStyleEnum FFWS03 = 8;
	public const UICommonRewardWndController.WndStyleEnum SEASONLADDERRANKUP = 9;
	public const UICommonRewardWndController.WndStyleEnum DIGITALUNIVERSEB = 10;
	public const UICommonRewardWndController.WndStyleEnum LEVELUP = 11;
	public const UICommonRewardWndController.WndStyleEnum KITCHENB = 12;
	public const UICommonRewardWndController.WndStyleEnum VILLAINB = 13;
	public const UICommonRewardWndController.WndStyleEnum UNLOCKMATCHREWARD = 14;
	public const UICommonRewardWndController.WndStyleEnum POTENTIAB = 15;
	public const UICommonRewardWndController.WndStyleEnum BOXV2ONEROW = 16;
	public const UICommonRewardWndController.WndStyleEnum BOXV2DOUBLEROW = 17;
	public const UICommonRewardWndController.WndStyleEnum WINTERLAND23B = 18;
	public const UICommonRewardWndController.WndStyleEnum BIGEVENTCUSTOMTC = 19;
	public const UICommonRewardWndController.WndStyleEnum BIGEVENTTEMPLATE = 20;
	public const UICommonRewardWndController.WndStyleEnum RAMADAN25B = 21;
	public const UICommonRewardWndController.WndStyleEnum IIVSYS = 22;
	public const UICommonRewardWndController.WndStyleEnum NB2GACHA = 23;
	public const UICommonRewardWndController.WndStyleEnum CSPEAKTOURNAMENT = 24;
	public const UICommonRewardWndController.WndStyleEnum ECLIPSE = 25;
	public const UICommonRewardWndController.WndStyleEnum IIVGACHATW = 26;
	public const UICommonRewardWndController.WndStyleEnum CARNI25SYS = 27;
	public const UICommonRewardWndController.WndStyleEnum GBSYS = 28;
	public const UICommonRewardWndController.WndStyleEnum COMMONNOMERGE = 29;
	public const UICommonRewardWndController.WndStyleEnum DrawShop = 30;
	public const UICommonRewardWndController.WndStyleEnum NINTHSYS = 31;
	public const UICommonRewardWndController.WndStyleEnum BM26SYS = 32;
	public const UICommonRewardWndController.WndStyleEnum SEASONLADDERRANKUP2027 = 33;
	public const UICommonRewardWndController.WndStyleEnum SILVERBLADE = 34;
	public const UICommonRewardWndController.WndStyleEnum NIP26SYS = 35;
	public const UICommonRewardWndController.WndStyleEnum WL26SYS = 36;
	public const UICommonRewardWndController.WndStyleEnum NB2RESYS = 37;
	public const UICommonRewardWndController.WndStyleEnum RANKYEARCHEST2027 = 38;
	public const UICommonRewardWndController.WndStyleEnum Tenth_Special_Sys = 39;
	public const UICommonRewardWndController.WndStyleEnum UNLOCKMATCHREWARD2027 = 40;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RepurchaseCurrencyType // TypeDefIndex: 20205
{

	// Fields
	public int value__; // 0x0
	public const UICommonRewardWndController.RepurchaseCurrencyType NONE = 0;
	public const UICommonRewardWndController.RepurchaseCurrencyType FREE = 1;
	public const UICommonRewardWndController.RepurchaseCurrencyType COUPON = 2;
	public const UICommonRewardWndController.RepurchaseCurrencyType GOLD = 3;
	public const UICommonRewardWndController.RepurchaseCurrencyType DIAMOND = 4;
	public const UICommonRewardWndController.RepurchaseCurrencyType MIXED = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PurchaseDelegate : MulticastDelegate // TypeDefIndex: 20206
{

	// Methods

	// RVA: 0x2FBB19C Offset: 0x2FBB19C VA: 0x2FBB19C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2FBB240 Offset: 0x2FBB240 VA: 0x2FBB240 Slot: 13
	public virtual void Invoke(bool isRepurchase);

	// RVA: 0x2FBB254 Offset: 0x2FBB254 VA: 0x2FBB254 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool isRepurchase, AsyncCallback callback, object object);

	// RVA: 0x2FBB310 Offset: 0x2FBB310 VA: 0x2FBB310 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SparkPetRewardEquipType // TypeDefIndex: 20207
{

	// Fields
	public int value__; // 0x0
	public const UICommonRewardWndController.SparkPetRewardEquipType None = 0;
	public const UICommonRewardWndController.SparkPetRewardEquipType Color = 1;
	public const UICommonRewardWndController.SparkPetRewardEquipType Appearance = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20208
{

	// Fields
	public static readonly UICommonRewardWndController.<>c <>9; // 0x0
	public static Converter<CommonRewardItemInfo, uint> <>9__295_0; // 0x8

	// Methods

	// RVA: 0x2FBB31C Offset: 0x2FBB31C VA: 0x2FBB31C
	private static void .cctor() { }

	// RVA: 0x2FBB380 Offset: 0x2FBB380 VA: 0x2FBB380
	public void .ctor() { }

	// RVA: 0x2FBB388 Offset: 0x2FBB388 VA: 0x2FBB388
	internal uint <ShowRewardsViewAtLast>b__295_0(CommonRewardItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_0 // TypeDefIndex: 20209
{

	// Fields
	public UILabel label; // 0x10
	public int symbolIdx; // 0x18
	public StringBuilder sb; // 0x20
	public UICommonRewardWndController <>4__this; // 0x28
	public int totalNeedChangeNum; // 0x30
	public uint returnItemNum; // 0x34

	// Methods

	// RVA: 0x2FBB3AC Offset: 0x2FBB3AC VA: 0x2FBB3AC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_1 // TypeDefIndex: 20210
{

	// Fields
	public KeyValuePair<uint, uint> kv; // 0x10
	public UICommonRewardWndController.<>c__DisplayClass262_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x2FBB3B4 Offset: 0x2FBB3B4 VA: 0x2FBB3B4
	public void .ctor() { }

	// RVA: 0x2FBB3BC Offset: 0x2FBB3BC VA: 0x2FBB3BC
	internal void <GetReturnTokenAsStringAndPreSetLabelSymbol>b__0(bool downloadSuccess, string iconName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass291_0 // TypeDefIndex: 20211
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public CommonRewardItemInfo info; // 0x18

	// Methods

	// RVA: 0x2FBB5E0 Offset: 0x2FBB5E0 VA: 0x2FBB5E0
	public void .ctor() { }

	// RVA: 0x2FBB5E8 Offset: 0x2FBB5E8 VA: 0x2FBB5E8
	internal void <ShowRewardFeatureViewNew>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass292_0 // TypeDefIndex: 20212
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public CommonRewardItemInfo info; // 0x18
	public Action afterFeatureClose; // 0x20
	public Action <>9__2; // 0x28

	// Methods

	// RVA: 0x2FBB680 Offset: 0x2FBB680 VA: 0x2FBB680
	public void .ctor() { }

	// RVA: 0x2FBB688 Offset: 0x2FBB688 VA: 0x2FBB688
	internal void <ShowRewardFeatureWithInterval>b__1() { }

	// RVA: 0x2FBB8D0 Offset: 0x2FBB8D0 VA: 0x2FBB8D0
	internal void <ShowRewardFeatureWithInterval>b__2() { }

	// RVA: 0x2FBB8F4 Offset: 0x2FBB8F4 VA: 0x2FBB8F4
	internal void <ShowRewardFeatureWithInterval>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass294_0 // TypeDefIndex: 20213
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public bool needProcessExtraAward; // 0x18

	// Methods

	// RVA: 0x2FBB918 Offset: 0x2FBB918 VA: 0x2FBB918
	public void .ctor() { }

	// RVA: 0x2FBB920 Offset: 0x2FBB920 VA: 0x2FBB920
	internal void <ShowRewardsAtLast>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_0 // TypeDefIndex: 20214
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x2FBB944 Offset: 0x2FBB944 VA: 0x2FBB944
	public void .ctor() { }

	// RVA: 0x2FBB94C Offset: 0x2FBB94C VA: 0x2FBB94C
	internal void <ShowGuaranteedDrop>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass302_0 // TypeDefIndex: 20215
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x2FBBC20 Offset: 0x2FBBC20 VA: 0x2FBBC20
	public void .ctor() { }

	// RVA: 0x2FBBC28 Offset: 0x2FBBC28 VA: 0x2FBBC28
	internal void <ShowGachaTipsView>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass349_0 // TypeDefIndex: 20216
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x2FBBF2C Offset: 0x2FBBF2C VA: 0x2FBBF2C
	public void .ctor() { }

	// RVA: 0x2FBBF34 Offset: 0x2FBBF34 VA: 0x2FBBF34
	internal void <ShowBtnGroupForPermanent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass350_0 // TypeDefIndex: 20217
{

	// Fields
	public UICommonRewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x2FBBF5C Offset: 0x2FBBF5C VA: 0x2FBBF5C
	public void .ctor() { }

	// RVA: 0x2FBBF64 Offset: 0x2FBBF64 VA: 0x2FBBF64
	internal void <StartPermanentStep5>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass381_0 // TypeDefIndex: 20218
{

	// Fields
	public bool isPremiumPlus; // 0x10
	public UICommonRewardWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x2FBBF8C Offset: 0x2FBBF8C VA: 0x2FBBF8C
	public void .ctor() { }

	// RVA: 0x2FBBF94 Offset: 0x2FBBF94 VA: 0x2FBBF94
	internal IEnumerator <OnOKBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass392_0 // TypeDefIndex: 20219
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x2FBBFB8 Offset: 0x2FBBFB8 VA: 0x2FBBFB8
	public void .ctor() { }

	// RVA: 0x2FBBFC0 Offset: 0x2FBBFC0 VA: 0x2FBBFC0
	internal bool <FastEquipWithNoLimit>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass392_1 // TypeDefIndex: 20220
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x2FBBFF0 Offset: 0x2FBBFF0 VA: 0x2FBBFF0
	public void .ctor() { }

	// RVA: 0x2FBBFF8 Offset: 0x2FBBFF8 VA: 0x2FBBFF8
	internal bool <FastEquipWithNoLimit>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass426_0 // TypeDefIndex: 20221
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x2FBC028 Offset: 0x2FBC028 VA: 0x2FBC028
	public void .ctor() { }

	// RVA: 0x2FBC030 Offset: 0x2FBC030 VA: 0x2FBC030
	internal bool <SetPetSkinToggleInfo>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BPCardUnlockWithControllerContextCoroutine>d__450 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20222
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICommonRewardWndController <>4__this; // 0x20
	public bool isPremiumPlus; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FBC060 Offset: 0x2FBC060 VA: 0x2FBC060
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FBC08C Offset: 0x2FBC08C VA: 0x2FBC08C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FBC090 Offset: 0x2FBC090 VA: 0x2FBC090 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FBC674 Offset: 0x2FBC674 VA: 0x2FBC674 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FBC67C Offset: 0x2FBC67C VA: 0x2FBC67C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FBC6BC Offset: 0x2FBC6BC VA: 0x2FBC6BC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BeforeOnOKBtnClickActionExecuteCoroutine>d__452 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20223
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<Func<IEnumerator>> actionList; // 0x20
	public UICommonRewardWndController <>4__this; // 0x28
	private List.Enumerator<Func<IEnumerator>> <>7__wrap1; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FBC6C4 Offset: 0x2FBC6C4 VA: 0x2FBC6C4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FBC6F0 Offset: 0x2FBC6F0 VA: 0x2FBC6F0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FBC768 Offset: 0x2FBC768 VA: 0x2FBC768 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x2FBC980 Offset: 0x2FBC980 VA: 0x2FBC980
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x2FBCA10 Offset: 0x2FBCA10 VA: 0x2FBCA10 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FBCA18 Offset: 0x2FBCA18 VA: 0x2FBCA18 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FBCA58 Offset: 0x2FBCA58 VA: 0x2FBCA58 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowOpenBundle>d__297 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20224
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICommonRewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FBCA60 Offset: 0x2FBCA60 VA: 0x2FBCA60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FBCA8C Offset: 0x2FBCA8C VA: 0x2FBCA8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FBCA90 Offset: 0x2FBCA90 VA: 0x2FBCA90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FBCE44 Offset: 0x2FBCE44 VA: 0x2FBCE44 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FBCE4C Offset: 0x2FBCE4C VA: 0x2FBCE4C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FBCE8C Offset: 0x2FBCE8C VA: 0x2FBCE8C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowEvoAccessWndCoroutine>d__451 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20225
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private UIEvoGunMembershipRewardPopupWndController <controller>5__2; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2FBCE94 Offset: 0x2FBCE94 VA: 0x2FBCE94
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2FBCEC0 Offset: 0x2FBCEC0 VA: 0x2FBCEC0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2FBCEC4 Offset: 0x2FBCEC4 VA: 0x2FBCEC4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2FBD17C Offset: 0x2FBD17C VA: 0x2FBD17C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2FBD184 Offset: 0x2FBD184 VA: 0x2FBD184 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2FBD1C4 Offset: 0x2FBD1C4 VA: 0x2FBD1C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
