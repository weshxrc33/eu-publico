// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53RewardWndController : UIPopupWindowController // TypeDefIndex: 20649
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
	public bool m_HasBundleOpened; // 0x122
	public int targetPlanIndex; // 0x124
	public uint targetSlot; // 0x128
	public uint m_CurrencyRefund; // 0x12C
	public uint m_DoubleWheelGrandPrizeSequence; // 0x130
	public int m_GachaBundleOpenedNum; // 0x134
	public int m_GachaBoxOpenedNum; // 0x138
	public bool m_HasGachaTips; // 0x13C
	private bool m_BundleOpenFinished; // 0x13D
	private UIGachaELS_TT53RewardBundleNotificationController m_BundleNotiCtrl; // 0x140
	public bool m_InvokeCloseActionAfterAllWndClose; // 0x148
	public Dictionary<ulong, uint> itemActivityIds; // 0x150
	public uint row_id; // 0x158
	private uint m_OptionalTaskRewardID; // 0x15C
	private uint m_OptionalBundleItemRepeatChooseOrder; // 0x160
	private EOptionalBundleViewsType m_OptionalBundleViewsType; // 0x164
	private const string OptionalBundleSelectKey1 = "T_41_X_REWARDWIN_SELECT_1";
	private const string OptionalBundleSelectKey2 = "T_41_X_REWARDWIN_SELECT_2";
	private const string OptionalBundleSelectKey3 = "T_41_X_REWARDWIN_SELECT_3";
	private const string OptionalBundleSelectKey4 = "T_41_X_REWARDWIN_SELECT_4";
	private const string OptionalBundleSelectKey5 = "T_41_X_REWARDWIN_SELECT_5";
	private UIGachaELS_TT53RewardWndView m_View; // 0x168
	private UIGachaELS_TT53RewardWnd_BGStyleController m_StyleBaseController; // 0x170
	private UIGachaELS_TT53RewardWnd_BGStyleView m_StyleView; // 0x178
	private UIGachaELS_TT53RewardItemController m_ExtraReward; // 0x180
	private UIGachaELS_TT53TenRewardContainerController m_OriginTenRewardCtrl; // 0x188
	private UIGachaELS_TT53TenRewardContainerController m_TenRewardCtrl; // 0x190
	private CommonRewardItemInfo m_FreeRewardInfo; // 0x198
	private CommonRewardItemInfo m_ExtraRewardInfo; // 0x1A0
	private List<CommonRewardItemInfo> m_RewardInfoList; // 0x1A8
	private List<CommonRewardItemInfo> m_BeforeOpenBundleRewardInfoList; // 0x1B0
	private HashSet<ulong> m_WeaponSkinNeedToMergeSet; // 0x1B8
	private readonly List<CommonRewardItemInfo> m_RewardFeatureInfoList; // 0x1C0
	private readonly Dictionary<uint, OptionalBundleShowData> m_DicOrderToOptionalBundleShowData; // 0x1C8
	private UIVirtualBrandCollectionValueIncreaseWndController m_VirtualBrandCtrl; // 0x1D0
	private UIEmoteGoVault m_EmoteGoVaultCtrl; // 0x1D8
	private UICommonRewardGoPosController m_GoVaultCtrl; // 0x1E0
	private UIGachaELS_TT53RewardWndController.GoVaultType m_CurrentGoVaultType; // 0x1E8
	private UIModelLoadout m_ModelLoadout; // 0x1F0
	private UIModelRandomCollection m_ModelRandomColletion; // 0x1F8
	private UIModelInventory m_ModelInventory; // 0x200
	private UIModelIPCollab m_ModelIPCollab; // 0x208
	private uint m_AllRewardScrollviewDelay; // 0x210
	private int m_CurRewardIdx; // 0x214
	private int m_FeatureIndex; // 0x218
	private uint m_TokenID; // 0x21C
	private uint m_ShowRewardDC; // 0x220
	private uint m_ScrollviewDC; // 0x224
	private bool m_IsLastWnd; // 0x228
	public uint m_SelectAvatarID; // 0x22C
	public uint m_SelectPetId; // 0x230
	private bool m_HasBundle; // 0x234
	public AutoOpenBoxBundleData m_AutoOpenBoxBundleData; // 0x238
	private UIFrontEndPreviewQuickMessageLinkController m_QuickMessageLinkCtrl; // 0x240
	private UIQuickMessagePreviewController m_QuickMessagePreviewCtrl; // 0x248
	private bool m_HasTreesureBoxOnlyOne; // 0x250
	private bool m_ForceShowRewardFeaure; // 0x251
	public uint m_GachaId; // 0x254
	public GachaLuckyData m_GachaLuckyData; // 0x258
	public Dictionary<uint, uint> m_SelectPetSkinDict; // 0x260
	private const int m_TenRewardMaxCnt = 11;
	private const uint m_FFTokenID = 271387055;
	private float m_ShowRewardSecondInterval; // 0x268
	private bool m_Instant; // 0x26C
	private bool m_First; // 0x26D
	private bool m_IsShowAll; // 0x26E
	private bool m_IsDestory; // 0x26F
	private UIBooyahPassUnlockedSharePopupWndController m_BPUnlockShareCtrl; // 0x270
	private UIBooyahPassPrivilegeWndController m_BPPrivilegeCtrl; // 0x278
	private bool m_IsCrate; // 0x280
	private bool m_HasShownFinished; // 0x281
	private bool m_UseNewItem; // 0x282
	private bool m_OnlyHasOneRandomCollectionItem; // 0x283
	private uint m_GoVaultItemID; // 0x284
	private bool m_ShowTween; // 0x288
	private GameObject m_FastEquipNormalBg; // 0x290
	private GameObject m_FastEquipDisableBg; // 0x298
	private UILabel m_FastEquipLabel; // 0x2A0
	private Color m_FastEquipNormalColor; // 0x2A8
	private Color m_FastEquipDisableColor; // 0x2B8
	private bool m_HasAvatar; // 0x2C8
	private bool m_IsOptionalTaskReward; // 0x2C9
	private bool m_NeedPlayPermanentMergeAnim; // 0x2CA
	public bool m_CanPlayWeaponSkinPermanentMergeAnim; // 0x2CB
	public bool m_CanPlayWeaponSkinPermanentGrowAnim; // 0x2CC
	private bool m_RefreshEasyListInHide; // 0x2CD
	private bool m_IgnoreEsc; // 0x2CE
	private bool m_HasOpenBtnClicked; // 0x2CF
	private bool m_HasChooseBtnClicked; // 0x2D0
	private bool m_EnableShowFeature; // 0x2D1
	private bool m_SkipBundleOpenAnim; // 0x2D2
	private bool m_EnableShowBooyahPassExp; // 0x2D3
	private UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType m_RepurchaseCurrencyType; // 0x2D4
	private UIGachaELS_TT53RewardWndController.PurchaseDelegate m_PurchaseDelegate; // 0x2D8
	private int m_EquippedSuccessNum; // 0x2E0
	private bool m_HaveShowFailTip; // 0x2E4
	private uint m_AutoCloseDC; // 0x2E8
	private bool m_EnableOKBtnClick; // 0x2EC
	private bool m_HasABNotReadyItem; // 0x2ED
	private uint m_EquipAvatar; // 0x2F0
	private bool m_EquipCloth; // 0x2F4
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
	private const int SIX_COLUMN = 6;
	private const int SIX_COLUMN_EXTRA_POS_X = 502;
	private const float SIX_COLUMN_SCROLLVIEW_HEIGHT = 430;
	private const float SKIP_ANIM_TIME = 2.3;
	private bool m_EquipFromFastBuild; // 0x3A0
	private int m_DrawSoundEffectTicket; // 0x3A4
	private const float TOKEN_SHOW_SOUND_PLAY_DELAY_TIME = 0.2;
	private const float NEXT_TOKEN_SHOW_DELAY_TIME = 0.25;
	private const float HIDE_TOKEN_MASK_AFTER_LAST_TOKEN_SHOW_DELAY_TIME = 1;
	private int m_TokenCountInReward; // 0x3A8
	private bool m_IsPlayingTokenAnim; // 0x3AC
	private List<GameObject> m_TokenVFXExceptFirstList; // 0x3B0
	private Coroutine m_TokenVFXCoroutine; // 0x3B8
	private bool m_EnterCarousel; // 0x3C0
	private uint m_QuickMessageMsgId; // 0x3C4

	// Properties
	public uint OptionalBundleItemRepeatChooseOrder { get; set; }
	public uint OptionalTaskRewardID { get; }
	public bool NeedPlayPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentGrowAnim { get; }
	public bool HasRepurchaseBtnClick { get; }

	// Methods

	// RVA: 0x316DB5C Offset: 0x316DB5C VA: 0x316DB5C
	public uint get_OptionalBundleItemRepeatChooseOrder() { }

	// RVA: 0x316DBBC Offset: 0x316DBBC VA: 0x316DBBC
	public void set_OptionalBundleItemRepeatChooseOrder(uint value) { }

	// RVA: 0x316DC24 Offset: 0x316DC24 VA: 0x316DC24
	public uint get_OptionalTaskRewardID() { }

	// RVA: 0x316DC84 Offset: 0x316DC84 VA: 0x316DC84
	public bool get_NeedPlayPermanentMergeAnim() { }

	// RVA: 0x316DCDC Offset: 0x316DCDC VA: 0x316DCDC
	public bool get_CanPlayWeaponSkinPermanentMergeAnim() { }

	// RVA: 0x316DD34 Offset: 0x316DD34 VA: 0x316DD34
	public bool get_CanPlayWeaponSkinPermanentGrowAnim() { }

	// RVA: 0x316DD8C Offset: 0x316DD8C VA: 0x316DD8C
	public bool get_HasRepurchaseBtnClick() { }

	// RVA: 0x316DDE4 Offset: 0x316DDE4 VA: 0x316DDE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x316DE98 Offset: 0x316DE98 VA: 0x316DE98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x316EA90 Offset: 0x316EA90 VA: 0x316EA90 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x316EAF4 Offset: 0x316EAF4 VA: 0x316EAF4
	private void OnEnable() { }

	// RVA: 0x316EC3C Offset: 0x316EC3C VA: 0x316EC3C Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x316ED28 Offset: 0x316ED28 VA: 0x316ED28 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x316EE14 Offset: 0x316EE14 VA: 0x316EE14 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x316EEA0 Offset: 0x316EEA0 VA: 0x316EEA0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x316F104 Offset: 0x316F104 VA: 0x316F104
	public void SetRewardsData(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, bool isLastWnd = true, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x316FAC8 Offset: 0x316FAC8 VA: 0x316FAC8
	public void SetOptionalRewardData(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x316FF90 Offset: 0x316FF90 VA: 0x316FF90
	public void ShowView() { }

	// RVA: 0x316FFE8 Offset: 0x316FFE8 VA: 0x316FFE8
	public void ShowViewNoLimit() { }

	// RVA: 0x3170870 Offset: 0x3170870 VA: 0x3170870
	private void PlayAnim() { }

	// RVA: 0x3170D58 Offset: 0x3170D58 VA: 0x3170D58
	public void SetRewardContainerPosAndActive(Nullable<float> x, Nullable<float> y, bool active) { }

	// RVA: 0x3170FBC Offset: 0x3170FBC VA: 0x3170FBC
	public void SetRewardContainerActive(bool active) { }

	// RVA: 0x317107C Offset: 0x317107C VA: 0x317107C
	public void SetWndTitle(string key) { }

	// RVA: 0x3171158 Offset: 0x3171158 VA: 0x3171158
	public void SetTransferHint(string content) { }

	// RVA: 0x3171260 Offset: 0x3171260 VA: 0x3171260
	public void SelectWndStyle(object userData) { }

	// RVA: 0x31718FC Offset: 0x31718FC VA: 0x31718FC
	public void SetRewardFeatureCfgParamByERewardFeatureType(RewardWndCfg cfg) { }

	// RVA: 0x3171A24 Offset: 0x3171A24 VA: 0x3171A24
	public void EnableShowFeature(bool enableShowFeature) { }

	// RVA: 0x3171A84 Offset: 0x3171A84 VA: 0x3171A84
	public void EnableShowIntervalAnim(bool enableShowOneByOneAnim = false) { }

	[IDTag(1)]
	// RVA: 0x3171AE8 Offset: 0x3171AE8 VA: 0x3171AE8
	public void SetFeatureRewardsParams(RewardWndCfg cfg) { }

	[IDTag(0)]
	// RVA: 0x3171E00 Offset: 0x3171E00 VA: 0x3171E00
	public void SetFeatureRewardsParams(bool enableShowFeature, bool forceShowRewardFeaure = false, bool isShowAll = false, bool enableShowAnim = false, bool isBigPrice = false, bool skipBundleOpenAnim = false) { }

	[IDTag(1)]
	// RVA: 0x3171FF0 Offset: 0x3171FF0 VA: 0x3171FF0
	public void EnableBuyAgain(UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, uint price, string strBtnName, UIGachaELS_TT53RewardWndController.PurchaseDelegate purchase) { }

	[IDTag(0)]
	// RVA: 0x3172480 Offset: 0x3172480 VA: 0x3172480
	public void EnableBuyAgain(UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, string currencyIcon, uint couponCnt, uint price, string strBtnName, UIGachaELS_TT53RewardWndController.PurchaseDelegate purchase) { }

	// RVA: 0x3172630 Offset: 0x3172630 VA: 0x3172630
	public bool IsThisWeaponSkinCanbeMerged(uint itemId, int souceType) { }

	// RVA: 0x316F20C Offset: 0x316F20C VA: 0x316F20C
	private void InitRewardsNoLimit(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x316F8F0 Offset: 0x316F8F0 VA: 0x316F8F0
	private void RefreshTokenCountInReward() { }

	// RVA: 0x31726F0 Offset: 0x31726F0 VA: 0x31726F0
	private bool CheckNeedToPlayMergeAnim() { }

	// RVA: 0x3174260 Offset: 0x3174260 VA: 0x3174260
	public void InitOptionalTaskRewards(List<CommonRewardItemInfo> infoList) { }

	// RVA: 0x316FB8C Offset: 0x316FB8C VA: 0x316FB8C
	private void InitOptionalRewards(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x3174470 Offset: 0x3174470 VA: 0x3174470
	public OptionalBundleShowData GetOptionalShowData(uint order) { }

	// RVA: 0x317452C Offset: 0x317452C VA: 0x317452C
	public bool HasOptionalTaskActivityReward(uint itemID, out uint activityId) { }

	// RVA: 0x31745F4 Offset: 0x31745F4 VA: 0x31745F4
	public void OnOptionalTaskRewardSelected(uint itemID, uint activityId) { }

	// RVA: 0x317476C Offset: 0x317476C VA: 0x317476C
	public ICollection<uint> RefreshOptionalViewsNew() { }

	// RVA: 0x3175C50 Offset: 0x3175C50 VA: 0x3175C50
	private void SetExchangeTokenReturnLabel(int totalNeedOpenBundleItemNum, uint returnItemNum, string result) { }

	// RVA: 0x3174F80 Offset: 0x3174F80 VA: 0x3174F80
	private void SetOptionalBundleOwnedItemReturnData(OptionalBundleShowData data, ref uint ownedItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic) { }

	// RVA: 0x3175158 Offset: 0x3175158 VA: 0x3175158
	private void SetOptionalBundleUniqueItemReturnData(OptionalBundleShowData data, ref uint noReturnDataItemNum, ref uint uniqueItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x3175F58 Offset: 0x3175F58 VA: 0x3175F58
	private void CalOneItemReturnToken(OptionalBundleShowData data, out uint coin, out uint diamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x3175354 Offset: 0x3175354 VA: 0x3175354
	private void GetReturnTokenAsStringAndPreSetLabelSymbol(UILabel label, uint coin, uint diamond, Dictionary<uint, uint> tokenDic, uint multiple, int totalNeedChangeNum, uint returnItemNum) { }

	// RVA: 0x31704D4 Offset: 0x31704D4 VA: 0x31704D4
	private void AdjustWindowVFX() { }

	// RVA: 0x317021C Offset: 0x317021C VA: 0x317021C
	private void AdjustBGViewWithNoLimit() { }

	// RVA: 0x3170448 Offset: 0x3170448 VA: 0x3170448
	private void AdjustBeforeOpenBundleBGViewWithNoLimit() { }

	// RVA: 0x3171CE0 Offset: 0x3171CE0 VA: 0x3171CE0
	public void SetForceShowRewardFeaure(bool flag) { }

	// RVA: 0x3171D40 Offset: 0x3171D40 VA: 0x3171D40
	public void SetShowAll(bool flag) { }

	// RVA: 0x3171DA0 Offset: 0x3171DA0 VA: 0x3171DA0
	public void SetBigPrice(bool flag) { }

	// RVA: 0x3173830 Offset: 0x3173830 VA: 0x3173830
	private void CheckOnlyHasOneRandomCollectionItemAndCantEquip() { }

	// RVA: 0x3176380 Offset: 0x3176380 VA: 0x3176380
	private void ProcessGachaItemsForGoVault() { }

	// RVA: 0x3176584 Offset: 0x3176584 VA: 0x3176584
	private void CheckForUniqueGoVaultCandidate() { }

	// RVA: 0x31767B0 Offset: 0x31767B0 VA: 0x31767B0
	private bool CanEquipMoreItemsOfType(CommonRewardItemInfo itemInfo) { }

	// RVA: 0x3176B8C Offset: 0x3176B8C VA: 0x3176B8C
	private bool IsEmote(CommonRewardItemInfo info) { }

	// RVA: 0x31769C4 Offset: 0x31769C4 VA: 0x31769C4
	private bool IsWeapon(CommonRewardItemInfo info) { }

	// RVA: 0x3176A50 Offset: 0x3176A50 VA: 0x3176A50
	private UIGachaELS_TT53RewardWndController.GoVaultType GetGoVaultType(CommonRewardItemInfo info) { }

	// RVA: 0x3176C18 Offset: 0x3176C18 VA: 0x3176C18
	private UICommonRewardGoPosController CreateGoVaultController(UIGachaELS_TT53RewardWndController.GoVaultType goVaultType) { }

	// RVA: 0x3176DA8 Offset: 0x3176DA8 VA: 0x3176DA8
	private bool IsPhotoGroupTemplate(CommonRewardItemInfo info) { }

	// RVA: 0x31738BC Offset: 0x31738BC VA: 0x31738BC
	private void CheckPhotoGroupTemplateShowGoTakePhoto() { }

	// RVA: 0x3176E44 Offset: 0x3176E44 VA: 0x3176E44
	private void ShowRewardsViewNoLimit() { }

	// RVA: 0x3170580 Offset: 0x3170580 VA: 0x3170580
	private void RefreshOriginRewardView(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x3177980 Offset: 0x3177980 VA: 0x3177980
	private void RefreshFinalRewardView(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x3178124 Offset: 0x3178124 VA: 0x3178124
	private void RefreshOKBtnFastEquip() { }

	// RVA: 0x3177758 Offset: 0x3177758 VA: 0x3177758
	private void ShowGachaLucky() { }

	// RVA: 0x3178494 Offset: 0x3178494 VA: 0x3178494
	private void ShowGachaLuckyEnterVFX() { }

	// RVA: 0x317299C Offset: 0x317299C VA: 0x317299C
	public void MergeWeaponSkinItemInfo() { }

	// RVA: 0x3178718 Offset: 0x3178718 VA: 0x3178718
	public void OnPetToggle(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x31787A8 Offset: 0x31787A8 VA: 0x31787A8
	private void OnPetToggleWithNoLimit(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x3178C14 Offset: 0x3178C14 VA: 0x3178C14
	public void OnCollectionTypeToggle(uint selectItemId) { }

	// RVA: 0x3179274 Offset: 0x3179274 VA: 0x3179274
	public void OnClothTypeToggle(uint selectItemId) { }

	// RVA: 0x31796EC Offset: 0x31796EC VA: 0x31796EC
	public void OnAvatarToggle(uint selectid = 0) { }

	// RVA: 0x3179758 Offset: 0x3179758 VA: 0x3179758
	public void OnAvatarToggleWithNoLimit(uint selectid = 0) { }

	// RVA: 0x3179AB8 Offset: 0x3179AB8 VA: 0x3179AB8
	private bool CheckFeatureCanShowNoLimit(CommonRewardItemInfo info) { }

	// RVA: 0x3177050 Offset: 0x3177050 VA: 0x3177050
	private void ShowRewardFeatureViewNew() { }

	// RVA: 0x317A0E8 Offset: 0x317A0E8 VA: 0x317A0E8
	private void ShowRewardsAtLast(bool needProcessExtraAward = false) { }

	// RVA: 0x317A54C Offset: 0x317A54C VA: 0x317A54C
	private void ShowRewardsViewAtLast(bool needProcessExtraAward = false) { }

	// RVA: 0x317CC3C Offset: 0x317CC3C VA: 0x317CC3C
	private void TryShowOpenBundleView() { }

	[IteratorStateMachine]
	// RVA: 0x317CEF4 Offset: 0x317CEF4 VA: 0x317CEF4
	private IEnumerator CoShowOpenBundle() { }

	[IteratorStateMachine]
	// RVA: 0x317CE40 Offset: 0x317CE40 VA: 0x317CE40
	private IEnumerator CoShowRewardUITable2() { }

	// RVA: 0x317C3FC Offset: 0x317C3FC VA: 0x317C3FC
	private void ShowTitleView() { }

	// RVA: 0x317A974 Offset: 0x317A974 VA: 0x317A974
	private void ShowGuaranteedDrop() { }

	// RVA: 0x317AE70 Offset: 0x317AE70 VA: 0x317AE70
	private void ShowGachaTipsView() { }

	// RVA: 0x317B598 Offset: 0x317B598 VA: 0x317B598
	private void ShowIPCollabTipsView() { }

	// RVA: 0x317BA64 Offset: 0x317BA64 VA: 0x317BA64
	private void ShowBtnsView() { }

	// RVA: 0x317D168 Offset: 0x317D168 VA: 0x317D168
	private bool ShowGachaTokenGroupView() { }

	// RVA: 0x317DE04 Offset: 0x317DE04 VA: 0x317DE04
	private bool ShowExchangeTokenGroupView() { }

	// RVA: 0x317E71C Offset: 0x317E71C VA: 0x317E71C
	private void ConfigExchangeBtn() { }

	// RVA: 0x317E578 Offset: 0x317E578 VA: 0x317E578
	private void SortVoucherList() { }

	// RVA: 0x317D834 Offset: 0x317D834 VA: 0x317D834
	private void InitVoucherView() { }

	// RVA: 0x317DD00 Offset: 0x317DD00 VA: 0x317DD00
	private void StartVoucherCarousel() { }

	// RVA: 0x317E9D0 Offset: 0x317E9D0 VA: 0x317E9D0 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x317EA30 Offset: 0x317EA30 VA: 0x317EA30
	private void ShowTokenGuide() { }

	// RVA: 0x317EDAC Offset: 0x317EDAC VA: 0x317EDAC
	private void OnTokenGuideFinish() { }

	// RVA: 0x317F2D0 Offset: 0x317F2D0 VA: 0x317F2D0
	private void OnAnimEvt(string data) { }

	// RVA: 0x3179CC8 Offset: 0x3179CC8 VA: 0x3179CC8
	private void ShowRightBottomView() { }

	// RVA: 0x317F978 Offset: 0x317F978 VA: 0x317F978
	private void PlayGotTokenVFX() { }

	[IteratorStateMachine]
	// RVA: 0x3180094 Offset: 0x3180094 VA: 0x3180094
	private IEnumerator PlayGotTokenVFXCoroutine() { }

	// RVA: 0x317A170 Offset: 0x317A170 VA: 0x317A170
	private bool ShowAutoOpenBoxBundleVFX() { }

	// RVA: 0x3180148 Offset: 0x3180148 VA: 0x3180148
	private void TryResumeGachaTips() { }

	// RVA: 0x316EF0C Offset: 0x316EF0C VA: 0x316EF0C
	private void ShowShareButtonView() { }

	// RVA: 0x3179B48 Offset: 0x3179B48 VA: 0x3179B48
	private void SetCommonWndVisble(bool flag) { }

	// RVA: 0x317CAAC Offset: 0x317CAAC VA: 0x317CAAC
	private void SetHideRefreshEasylistFlag(bool isPlayInterval = false) { }

	// RVA: 0x317C770 Offset: 0x317C770 VA: 0x317C770
	private void CheckAndShowPermanentAnim() { }

	// RVA: 0x31801E0 Offset: 0x31801E0 VA: 0x31801E0
	private void ShowPermanentMerge() { }

	// RVA: 0x3180490 Offset: 0x3180490 VA: 0x3180490
	private void AfterPermanentMerged() { }

	// RVA: 0x3180350 Offset: 0x3180350 VA: 0x3180350
	private void ShowPermanentGrow() { }

	// RVA: 0x3180608 Offset: 0x3180608 VA: 0x3180608
	private void StartPermanentStep2() { }

	// RVA: 0x318079C Offset: 0x318079C VA: 0x318079C
	private void StartPermanentStep3() { }

	// RVA: 0x31808B4 Offset: 0x31808B4 VA: 0x31808B4
	private void StartPermanentStep4() { }

	// RVA: 0x3180EAC Offset: 0x3180EAC VA: 0x3180EAC
	private void StartPermanentStep5(List<CommonRewardItemInfo> showCongratulationsList, bool skipAnim = true) { }

	// RVA: 0x317C810 Offset: 0x317C810 VA: 0x317C810
	private void CheckPermanentFull() { }

	// RVA: 0x31813F4 Offset: 0x31813F4 VA: 0x31813F4
	public void RefreshCurrencyCountDown(DateTime time) { }

	// RVA: 0x3172144 Offset: 0x3172144 VA: 0x3172144
	private void RefreshBuyAgainBtnView(ResourceID couponResId) { }

	// RVA: 0x31815A8 Offset: 0x31815A8 VA: 0x31815A8
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x3181638 Offset: 0x3181638 VA: 0x3181638
	private void BannerEquipWithNoLimit(uint itemID, bool data0, bool data2) { }

	// RVA: 0x31819AC Offset: 0x31819AC VA: 0x31819AC
	private void RefreshItemSelectStateAfterEquip(int index, bool isSuccess) { }

	// RVA: 0x318207C Offset: 0x318207C VA: 0x318207C
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x3182158 Offset: 0x3182158 VA: 0x3182158
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x3182284 Offset: 0x3182284 VA: 0x3182284
	private void CommonEquipWithNoLimit(List<uint> idList, bool data0, bool data2) { }

	// RVA: 0x3182700 Offset: 0x3182700 VA: 0x3182700
	public void RemoveWeaponSkinsInNewItemCache(IEnumerable<uint> Ids) { }

	// RVA: 0x3182AF8 Offset: 0x3182AF8 VA: 0x3182AF8
	private void OnEmoteEquipResult(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x3182B88 Offset: 0x3182B88 VA: 0x3182B88
	private void EmoteEquipWithNoLimit(uint emoteId, bool data0, bool data2) { }

	// RVA: 0x3182E50 Offset: 0x3182E50 VA: 0x3182E50
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x3182FB4 Offset: 0x3182FB4 VA: 0x3182FB4
	private void OnAvatarEquipResult(UiAvatarUpdateContext ctx) { }

	// RVA: 0x3181DB8 Offset: 0x3181DB8 VA: 0x3181DB8
	public void OnEquipSuccess(bool isTipShow = true, int selectCount = 0) { }

	// RVA: 0x3181F78 Offset: 0x3181F78 VA: 0x3181F78
	public void OnEquipFail() { }

	// RVA: 0x3183494 Offset: 0x3183494 VA: 0x3183494
	private void ShowResult(bool isTipShow = true) { }

	// RVA: 0x3181E64 Offset: 0x3181E64 VA: 0x3181E64
	private void AutoClose() { }

	// RVA: 0x3183694 Offset: 0x3183694 VA: 0x3183694
	private void OnClose() { }

	// RVA: 0x317EEEC Offset: 0x317EEEC VA: 0x317EEEC
	private void OnOKBtnClick() { }

	// RVA: 0x3183A00 Offset: 0x3183A00 VA: 0x3183A00
	private void OnOKBtnFastEquipChanged() { }

	// RVA: 0x3184384 Offset: 0x3184384 VA: 0x3184384
	private void OnOpenBtnClick() { }

	// RVA: 0x3184740 Offset: 0x3184740 VA: 0x3184740
	private void OnChooseBtnClick() { }

	// RVA: 0x31847D8 Offset: 0x31847D8 VA: 0x31847D8 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x318317C Offset: 0x318317C VA: 0x318317C
	private void UpdateAvatarClothData(uint itemID) { }

	// RVA: 0x31848A4 Offset: 0x31848A4 VA: 0x31848A4
	public void OnToggleSelected() { }

	// RVA: 0x3183E0C Offset: 0x3183E0C VA: 0x3183E0C
	public void RefreshCurrentItemToggleState() { }

	// RVA: 0x3184BA4 Offset: 0x3184BA4 VA: 0x3184BA4
	private void OnFastEquipClick() { }

	// RVA: 0x3184C04 Offset: 0x3184C04 VA: 0x3184C04
	private void FastEquipWithNoLimit() { }

	// RVA: 0x31881F8 Offset: 0x31881F8 VA: 0x31881F8
	private List<CommonRewardItemInfo> SortClothesInfoByLinkSetID(ICollection<CommonRewardItemInfo> infoList) { }

	// RVA: 0x3188C14 Offset: 0x3188C14 VA: 0x3188C14
	private bool CheckItemABReady(CSSharedItemData itemData) { }

	// RVA: 0x3188CEC Offset: 0x3188CEC VA: 0x3188CEC
	private void OnRepurchaseBtnClick() { }

	// RVA: 0x3188DD4 Offset: 0x3188DD4 VA: 0x3188DD4
	private void OnSkipMaskClick() { }

	// RVA: 0x318920C Offset: 0x318920C VA: 0x318920C
	private void OnSkipPermanentMergeMaskClick() { }

	// RVA: 0x31892F4 Offset: 0x31892F4 VA: 0x31892F4
	public void OnShareBtnClick() { }

	// RVA: 0x318955C Offset: 0x318955C VA: 0x318955C
	private void OnGemRefundTipsBtnClick() { }

	// RVA: 0x3189850 Offset: 0x3189850 VA: 0x3189850
	private void OnGoToExchangeClick() { }

	// RVA: 0x3184440 Offset: 0x3184440 VA: 0x3184440
	private void DefOpenAction() { }

	// RVA: 0x31899B4 Offset: 0x31899B4 VA: 0x31899B4
	public void AutoOpenOptionalBundle() { }

	// RVA: 0x3189BDC Offset: 0x3189BDC VA: 0x3189BDC
	public void SetUseNewItem() { }

	// RVA: 0x31716F0 Offset: 0x31716F0 VA: 0x31716F0
	private void CreateWndStyle(object userData) { }

	// RVA: 0x3189C38 Offset: 0x3189C38 VA: 0x3189C38
	public void OnLastWndOpen() { }

	// RVA: 0x3178408 Offset: 0x3178408 VA: 0x3178408
	public bool HideToggle() { }

	// RVA: 0x3189CB4 Offset: 0x3189CB4 VA: 0x3189CB4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3189DCC Offset: 0x3189DCC VA: 0x3189DCC
	private void CheckItemExceedMaxNum() { }

	// RVA: 0x318A260 Offset: 0x318A260 VA: 0x318A260 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x318A7F8 Offset: 0x318A7F8 VA: 0x318A7F8
	public bool HasAvatar() { }

	// RVA: 0x31735A0 Offset: 0x31735A0 VA: 0x31735A0
	private void SetFeatureData(CommonRewardItemInfo info, int index) { }

	// RVA: 0x3172B70 Offset: 0x3172B70 VA: 0x3172B70
	private void SetBundleData(CommonRewardItemInfo info) { }

	// RVA: 0x3173744 Offset: 0x3173744 VA: 0x3173744
	private void SetBoxData() { }

	[IDTag(1)]
	// RVA: 0x318A850 Offset: 0x318A850 VA: 0x318A850
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, bool mustGrandPrize = false) { }

	[IDTag(2)]
	// RVA: 0x318A900 Offset: 0x318A900 VA: 0x318A900
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x3172E90 Offset: 0x3172E90 VA: 0x3172E90
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x3172A0C Offset: 0x3172A0C VA: 0x3172A0C
	private void SetIsReward(CommonRewardItemInfo info) { }

	// RVA: 0x3172A8C Offset: 0x3172A8C VA: 0x3172A8C
	private void SetBooyahPassExp(CommonRewardItemInfo info, ref uint bpExpIncre) { }

	[IDTag(1)]
	// RVA: 0x318ABA0 Offset: 0x318ABA0 VA: 0x318ABA0
	private void SetClothToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x3173AE0 Offset: 0x3173AE0 VA: 0x3173AE0
	private void SetClothToggleInfo(CommonRewardItemInfo info, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x3173ED0 Offset: 0x3173ED0 VA: 0x3173ED0
	private void SetPetSkinToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	// RVA: 0x318A9B8 Offset: 0x318A9B8 VA: 0x318A9B8
	private bool IsItemCanEquip(CommonRewardItemInfo info) { }

	// RVA: 0x3181900 Offset: 0x3181900 VA: 0x3181900
	private List<uint> GetSelectedItemIDList() { }

	// RVA: 0x318AC28 Offset: 0x318AC28 VA: 0x318AC28
	public bool ShowTween() { }

	// RVA: 0x318AC80 Offset: 0x318AC80 VA: 0x318AC80
	public bool UseNewItem() { }

	// RVA: 0x318ACD8 Offset: 0x318ACD8 VA: 0x318ACD8
	public bool IsOptionalTaskReward() { }

	// RVA: 0x318AD38 Offset: 0x318AD38 VA: 0x318AD38
	public bool PlayInterval() { }

	// RVA: 0x318AD8C Offset: 0x318AD8C VA: 0x318AD8C
	public bool IsCurIndexInNoLimitDataDict(int index, out CommonRewardNoLimitData noLimitData) { }

	// RVA: 0x3174EC4 Offset: 0x3174EC4 VA: 0x3174EC4
	public bool IsSelectAllOptionalBundleItem() { }

	// RVA: 0x3174384 Offset: 0x3174384 VA: 0x3174384
	private bool CanOnlyObtainOnce(OptionalBundleShowData data) { }

	// RVA: 0x318AE58 Offset: 0x318AE58 VA: 0x318AE58
	public EOptionalBundleViewsType GetOptionalBundleViewsType() { }

	// RVA: 0x317C8C4 Offset: 0x317C8C4 VA: 0x317C8C4
	private bool CheckRewardListIsAllQuickMessage() { }

	// RVA: 0x317CFA8 Offset: 0x317CFA8 VA: 0x317CFA8
	private bool CheckRewardListContainQuickMessage() { }

	// RVA: 0x317F858 Offset: 0x317F858 VA: 0x317F858
	private bool ShowTokenTowerProgress() { }

	// RVA: 0x318AEB8 Offset: 0x318AEB8 VA: 0x318AEB8
	public List<CommonRewardItemInfo> GetRewardList() { }

	// RVA: 0x317FC94 Offset: 0x317FC94 VA: 0x317FC94
	private bool ShowVirtualBrandCollectionValue() { }

	// RVA: 0x3183908 Offset: 0x3183908 VA: 0x3183908
	private void ExecuteOriginalOKBtnClickActions() { }

	[IteratorStateMachine]
	// RVA: 0x318AF18 Offset: 0x318AF18 VA: 0x318AF18
	private IEnumerator BPCardUnlockWithControllerContextCoroutine(bool isPremiumPlus) { }

	[IteratorStateMachine]
	// RVA: 0x318AFDC Offset: 0x318AFDC VA: 0x318AFDC
	private IEnumerator DelayShowEvoAccessWndCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x3183838 Offset: 0x3183838 VA: 0x3183838
	private IEnumerator BeforeOnOKBtnClickActionExecuteCoroutine(List<Func<IEnumerator>> actionList) { }

	// RVA: 0x31836F8 Offset: 0x31836F8 VA: 0x31836F8
	private bool CheckRewardContainsBPCard() { }

	// RVA: 0x318B074 Offset: 0x318B074 VA: 0x318B074 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x316E95C Offset: 0x316E95C VA: 0x316E95C
	private void InitRewardItemTemplate() { }

	// RVA: 0x318B478 Offset: 0x318B478 VA: 0x318B478
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x318B8E4 Offset: 0x318B8E4 VA: 0x318B8E4
	private IEnumerator <OnOKBtnClick>b__308_0() { }

	[CompilerGenerated]
	// RVA: 0x318B8E8 Offset: 0x318B8E8 VA: 0x318B8E8
	private UITable2.IUITable2Item <InitRewardItemTemplate>b__369_0() { }

	[CompilerGenerated]
	// RVA: 0x318BA20 Offset: 0x318BA20 VA: 0x318BA20
	private UITable2.IUITable2Item <InitRewardItemTemplate>b__369_1() { }

	// RVA: 0x318BAD4 Offset: 0x318BAD4 VA: 0x318BAD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x318BADC Offset: 0x318BADC VA: 0x318BADC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x318BAE4 Offset: 0x318BAE4 VA: 0x318BAE4
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x318BAEC Offset: 0x318BAEC VA: 0x318BAEC
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x318BAF4 Offset: 0x318BAF4 VA: 0x318BAF4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x318BAFC Offset: 0x318BAFC VA: 0x318BAFC
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x318BB04 Offset: 0x318BB04 VA: 0x318BB04
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x318BB0C Offset: 0x318BB0C VA: 0x318BB0C
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x318BB14 Offset: 0x318BB14 VA: 0x318BB14
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x318BB1C Offset: 0x318BB1C VA: 0x318BB1C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x318BB24 Offset: 0x318BB24 VA: 0x318BB24
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RewardItemTemplateType // TypeDefIndex: 20627
{

	// Fields
	public int value__; // 0x0
	public const UIGachaELS_TT53RewardWndController.RewardItemTemplateType Normal = 0;
	public const UIGachaELS_TT53RewardWndController.RewardItemTemplateType TenReward = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GoVaultType // TypeDefIndex: 20628
{

	// Fields
	public int value__; // 0x0
	public const UIGachaELS_TT53RewardWndController.GoVaultType None = 0;
	public const UIGachaELS_TT53RewardWndController.GoVaultType Emote = 1;
	public const UIGachaELS_TT53RewardWndController.GoVaultType Collection = 2;
	public const UIGachaELS_TT53RewardWndController.GoVaultType Weapon = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RepurchaseCurrencyType // TypeDefIndex: 20629
{

	// Fields
	public int value__; // 0x0
	public const UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType NONE = 0;
	public const UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType FREE = 1;
	public const UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType COUPON = 2;
	public const UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType GOLD = 3;
	public const UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType DIAMOND = 4;
	public const UIGachaELS_TT53RewardWndController.RepurchaseCurrencyType MIXED = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PurchaseDelegate : MulticastDelegate // TypeDefIndex: 20630
{

	// Methods

	// RVA: 0x319A780 Offset: 0x319A780 VA: 0x319A780
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x319A824 Offset: 0x319A824 VA: 0x319A824 Slot: 13
	public virtual void Invoke(bool isRepurchase);

	// RVA: 0x319A838 Offset: 0x319A838 VA: 0x319A838 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool isRepurchase, AsyncCallback callback, object object);

	// RVA: 0x319A8F4 Offset: 0x319A8F4 VA: 0x319A8F4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20631
{

	// Fields
	public static readonly UIGachaELS_TT53RewardWndController.<>c <>9; // 0x0
	public static Predicate<CommonRewardItemInfo> <>9__193_0; // 0x8
	public static Converter<CommonRewardItemInfo, uint> <>9__253_0; // 0x10

	// Methods

	// RVA: 0x319A900 Offset: 0x319A900 VA: 0x319A900
	private static void .cctor() { }

	// RVA: 0x319A964 Offset: 0x319A964 VA: 0x319A964
	public void .ctor() { }

	// RVA: 0x319A96C Offset: 0x319A96C VA: 0x319A96C
	internal bool <PlayAnim>b__193_0(CommonRewardItemInfo x) { }

	// RVA: 0x319A9A0 Offset: 0x319A9A0 VA: 0x319A9A0
	internal uint <ShowRewardsViewAtLast>b__253_0(CommonRewardItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_0 // TypeDefIndex: 20632
{

	// Fields
	public UILabel label; // 0x10
	public int symbolIdx; // 0x18
	public StringBuilder sb; // 0x20
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x28
	public int totalNeedChangeNum; // 0x30
	public uint returnItemNum; // 0x34

	// Methods

	// RVA: 0x319A9C4 Offset: 0x319A9C4 VA: 0x319A9C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass220_1 // TypeDefIndex: 20633
{

	// Fields
	public KeyValuePair<uint, uint> kv; // 0x10
	public UIGachaELS_TT53RewardWndController.<>c__DisplayClass220_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x319A9CC Offset: 0x319A9CC VA: 0x319A9CC
	public void .ctor() { }

	// RVA: 0x319A9D4 Offset: 0x319A9D4 VA: 0x319A9D4
	internal void <GetReturnTokenAsStringAndPreSetLabelSymbol>b__0(bool downloadSuccess, string iconName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass251_0 // TypeDefIndex: 20634
{

	// Fields
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x10
	public CommonRewardItemInfo info; // 0x18

	// Methods

	// RVA: 0x319ABF8 Offset: 0x319ABF8 VA: 0x319ABF8
	public void .ctor() { }

	// RVA: 0x319AC00 Offset: 0x319AC00 VA: 0x319AC00
	internal void <ShowRewardFeatureViewNew>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass258_0 // TypeDefIndex: 20635
{

	// Fields
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x319AEAC Offset: 0x319AEAC VA: 0x319AEAC
	public void .ctor() { }

	// RVA: 0x319AEB4 Offset: 0x319AEB4 VA: 0x319AEB4
	internal void <ShowGuaranteedDrop>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass259_0 // TypeDefIndex: 20636
{

	// Fields
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x319B188 Offset: 0x319B188 VA: 0x319B188
	public void .ctor() { }

	// RVA: 0x319B190 Offset: 0x319B190 VA: 0x319B190
	internal void <ShowGachaTipsView>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass287_0 // TypeDefIndex: 20637
{

	// Fields
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x319B494 Offset: 0x319B494 VA: 0x319B494
	public void .ctor() { }

	// RVA: 0x319B49C Offset: 0x319B49C VA: 0x319B49C
	internal void <StartPermanentStep4>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass288_0 // TypeDefIndex: 20638
{

	// Fields
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x319B4C4 Offset: 0x319B4C4 VA: 0x319B4C4
	public void .ctor() { }

	// RVA: 0x319B4CC Offset: 0x319B4CC VA: 0x319B4CC
	internal void <StartPermanentStep5>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass308_0 // TypeDefIndex: 20639
{

	// Fields
	public bool isPremiumPlus; // 0x10
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x319B4F4 Offset: 0x319B4F4 VA: 0x319B4F4
	public void .ctor() { }

	// RVA: 0x319B4FC Offset: 0x319B4FC VA: 0x319B4FC
	internal IEnumerator <OnOKBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass317_0 // TypeDefIndex: 20640
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x319B520 Offset: 0x319B520 VA: 0x319B520
	public void .ctor() { }

	// RVA: 0x319B528 Offset: 0x319B528 VA: 0x319B528
	internal bool <FastEquipWithNoLimit>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass317_1 // TypeDefIndex: 20641
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x319B558 Offset: 0x319B558 VA: 0x319B558
	public void .ctor() { }

	// RVA: 0x319B560 Offset: 0x319B560 VA: 0x319B560
	internal bool <FastEquipWithNoLimit>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass346_0 // TypeDefIndex: 20642
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x319B590 Offset: 0x319B590 VA: 0x319B590
	public void .ctor() { }

	// RVA: 0x319B598 Offset: 0x319B598 VA: 0x319B598
	internal bool <SetPetSkinToggleInfo>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BPCardUnlockWithControllerContextCoroutine>d__364 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20643
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x20
	public bool isPremiumPlus; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x319B5C8 Offset: 0x319B5C8 VA: 0x319B5C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319B5F4 Offset: 0x319B5F4 VA: 0x319B5F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319B5F8 Offset: 0x319B5F8 VA: 0x319B5F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319BBDC Offset: 0x319BBDC VA: 0x319BBDC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319BBE4 Offset: 0x319BBE4 VA: 0x319BBE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319BC24 Offset: 0x319BC24 VA: 0x319BC24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BeforeOnOKBtnClickActionExecuteCoroutine>d__366 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20644
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<Func<IEnumerator>> actionList; // 0x20
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x28
	private List.Enumerator<Func<IEnumerator>> <>7__wrap1; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x319BC2C Offset: 0x319BC2C VA: 0x319BC2C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319BC58 Offset: 0x319BC58 VA: 0x319BC58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319BCD0 Offset: 0x319BCD0 VA: 0x319BCD0 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x319BEE8 Offset: 0x319BEE8 VA: 0x319BEE8
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x319BF78 Offset: 0x319BF78 VA: 0x319BF78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319BF80 Offset: 0x319BF80 VA: 0x319BF80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319BFC0 Offset: 0x319BFC0 VA: 0x319BFC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowOpenBundle>d__255 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20645
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x319BFC8 Offset: 0x319BFC8 VA: 0x319BFC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319BFF4 Offset: 0x319BFF4 VA: 0x319BFF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319BFF8 Offset: 0x319BFF8 VA: 0x319BFF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319C3B4 Offset: 0x319C3B4 VA: 0x319C3B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319C3BC Offset: 0x319C3BC VA: 0x319C3BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319C3FC Offset: 0x319C3FC VA: 0x319C3FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowRewardUITable2>d__256 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20646
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x319C404 Offset: 0x319C404 VA: 0x319C404
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319C430 Offset: 0x319C430 VA: 0x319C430 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319C434 Offset: 0x319C434 VA: 0x319C434 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319C4F8 Offset: 0x319C4F8 VA: 0x319C4F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319C500 Offset: 0x319C500 VA: 0x319C500 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319C540 Offset: 0x319C540 VA: 0x319C540 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowEvoAccessWndCoroutine>d__365 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20647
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
	// RVA: 0x319C548 Offset: 0x319C548 VA: 0x319C548
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319C574 Offset: 0x319C574 VA: 0x319C574 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319C578 Offset: 0x319C578 VA: 0x319C578 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319C830 Offset: 0x319C830 VA: 0x319C830 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319C838 Offset: 0x319C838 VA: 0x319C838 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319C878 Offset: 0x319C878 VA: 0x319C878 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayGotTokenVFXCoroutine>d__275 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20648
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53RewardWndController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x319C880 Offset: 0x319C880 VA: 0x319C880
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x319C8AC Offset: 0x319C8AC VA: 0x319C8AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x319C8B0 Offset: 0x319C8B0 VA: 0x319C8B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x319CE74 Offset: 0x319CE74 VA: 0x319CE74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x319CE7C Offset: 0x319CE7C VA: 0x319CE7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x319CEBC Offset: 0x319CEBC VA: 0x319CEBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
