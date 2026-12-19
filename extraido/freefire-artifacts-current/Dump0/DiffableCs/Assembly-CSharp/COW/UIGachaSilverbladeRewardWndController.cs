// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladeRewardWndController : UIPopupWindowController // TypeDefIndex: 20787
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
	private UIGachaSilverbladeRewardBundleNotificationController m_BundleNotiCtrl; // 0x140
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
	private UIGachaSilverbladeRewardWndView m_View; // 0x168
	private UIGachaSilverbladeRewardWnd_BGStyleController m_StyleBaseController; // 0x170
	private UIGachaSilverbladeRewardWnd_BGStyleView m_StyleView; // 0x178
	private UIGachaSilverbladeRewardItemController m_ExtraReward; // 0x180
	private UIGachaSilverbladeTenRewardContainerController m_OriginTenRewardCtrl; // 0x188
	private UIGachaSilverbladeTenRewardContainerController m_TenRewardCtrl; // 0x190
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
	private UIGachaSilverbladeRewardWndController.GoVaultType m_CurrentGoVaultType; // 0x1E8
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
	public bool m_IsCompletionExtraRewardGifted; // 0x260
	private UIGachaTokenTowerCompletionTipController m_CompletionTipCtrl; // 0x268
	public Dictionary<uint, uint> m_SelectPetSkinDict; // 0x270
	private const int m_TenRewardMaxCnt = 11;
	private const uint m_FFTokenID = 271387055;
	private float m_ShowRewardSecondInterval; // 0x278
	private bool m_Instant; // 0x27C
	private bool m_First; // 0x27D
	private bool m_IsShowAll; // 0x27E
	private bool m_IsDestory; // 0x27F
	private UIBooyahPassUnlockedSharePopupWndController m_BPUnlockShareCtrl; // 0x280
	private UIBooyahPassPrivilegeWndController m_BPPrivilegeCtrl; // 0x288
	private bool m_IsCrate; // 0x290
	private bool m_HasShownFinished; // 0x291
	private bool m_UseNewItem; // 0x292
	private bool m_OnlyHasOneRandomCollectionItem; // 0x293
	private uint m_GoVaultItemID; // 0x294
	private bool m_ShowTween; // 0x298
	private GameObject m_FastEquipNormalBg; // 0x2A0
	private GameObject m_FastEquipDisableBg; // 0x2A8
	private UILabel m_FastEquipLabel; // 0x2B0
	private Color m_FastEquipNormalColor; // 0x2B8
	private Color m_FastEquipDisableColor; // 0x2C8
	private bool m_HasAvatar; // 0x2D8
	private bool m_IsOptionalTaskReward; // 0x2D9
	private bool m_NeedPlayPermanentMergeAnim; // 0x2DA
	public bool m_CanPlayWeaponSkinPermanentMergeAnim; // 0x2DB
	public bool m_CanPlayWeaponSkinPermanentGrowAnim; // 0x2DC
	private bool m_RefreshEasyListInHide; // 0x2DD
	private bool m_IgnoreEsc; // 0x2DE
	private bool m_HasOpenBtnClicked; // 0x2DF
	private bool m_HasChooseBtnClicked; // 0x2E0
	private bool m_EnableShowFeature; // 0x2E1
	private bool m_SkipBundleOpenAnim; // 0x2E2
	private bool m_EnableShowBooyahPassExp; // 0x2E3
	private UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType m_RepurchaseCurrencyType; // 0x2E4
	private const string REPURCHASE_DIAMOND_ICON = "UI_Icon_bigdiamond";
	private uint m_RepurchasePrice; // 0x2E8
	private uint m_RepurchaseCouponCnt; // 0x2EC
	private string m_RepurchaseCurrencyIcon; // 0x2F0
	private bool m_RepurchasePrimeGemsAware; // 0x2F8
	private UIGachaSilverbladeRewardWndController.PurchaseDelegate m_PurchaseDelegate; // 0x300
	private int m_EquippedSuccessNum; // 0x308
	private bool m_HaveShowFailTip; // 0x30C
	private uint m_AutoCloseDC; // 0x310
	private bool m_EnableOKBtnClick; // 0x314
	private bool m_HasABNotReadyItem; // 0x315
	private uint m_EquipAvatar; // 0x318
	private bool m_EquipCloth; // 0x31C
	private List<uint> m_EquipClothList; // 0x320
	private uint m_PermanentAnimDC; // 0x328
	private uint m_PermanentMergeDc; // 0x32C
	private bool m_RepurchaseBtnClick; // 0x330
	public Dictionary<int, CommonRewardNoLimitData> m_NoLimitDataDict; // 0x338
	public Dictionary<uint, CommonRewardItemInfo> m_SelectedItemIDToInfoDict; // 0x340
	public Dictionary<int, uint> m_EquipedIndexIDToItemIDDict; // 0x348
	private Dictionary<uint, uint> m_TokenNums; // 0x350
	private List<uint> m_VoucherList; // 0x358
	private int m_VoucherIndex; // 0x360
	private bool m_VoucherInitFlag; // 0x364
	private int OPTIONAL_REWARD_ITEM_MAX_NUM; // 0x368
	private HashSet<int> m_DeltaOwnedPetIDSet; // 0x370
	private int ForceCancelCount; // 0x378
	private bool m_HasNoForcedOpenBundle; // 0x37C
	private List<uint> m_BundleIDList; // 0x380
	private List<CommonRewardItemInfo> m_OptionalBundleInfoList; // 0x388
	public Queue<uint> OpenOptionalBundleSelectedOrder; // 0x390
	public List<uint> OpenOptionalBundleRequestList; // 0x398
	public uint OpenOptionalBundleCount; // 0x3A0
	private UIModelCollection m_ModelCollection; // 0x3A8
	private UIModelGacha m_ModelGacha; // 0x3B0
	public bool HippoCrisisForceFastEquip; // 0x3B8
	private bool m_HasSendLuckyLog; // 0x3B9
	private GameObject m_LuckyVFX; // 0x3C0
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
	private bool m_EquipFromFastBuild; // 0x3C8
	private int m_DrawSoundEffectTicket; // 0x3CC
	private const float TOKEN_SHOW_SOUND_PLAY_DELAY_TIME = 0.2;
	private const float NEXT_TOKEN_SHOW_DELAY_TIME = 0.25;
	private const float HIDE_TOKEN_MASK_AFTER_LAST_TOKEN_SHOW_DELAY_TIME = 1;
	private const string TOKEN_MASK_IN_ANIM_NAME = "UIFX_Silverblade_Gacha_Sys_UIGachaSilverbladeRewardWnd_TokenTowerProgress_Mask_In";
	private const string TOKEN_MASK_OUT_ANIM_NAME = "UIFX_Silverblade_Gacha_Sys_UIGachaSilverbladeRewardWnd_TokenTowerProgress_Mask_Out";
	private const string TOKEN_FLY_NODE_PATH = "Token";
	private const float TOKEN_FLY_DELAY_TIME = 0.8;
	private const float TOKEN_FLY_DURATION = 0.6666667;
	private static readonly AnimationCurve TOKEN_FLY_CURVE; // 0x0
	private Vector3 m_TokenFlyEndLocalPos; // 0x3D0
	private bool m_HasCachedTokenFlyEndPos; // 0x3DC
	private int m_TokenCountInReward; // 0x3E0
	private bool m_IsPlayingTokenAnim; // 0x3E4
	private List<GameObject> m_TokenVFXExceptFirstList; // 0x3E8
	private Coroutine m_TokenVFXCoroutine; // 0x3F0
	private bool m_EnterCarousel; // 0x3F8
	private uint m_QuickMessageMsgId; // 0x3FC

	// Properties
	public uint OptionalBundleItemRepeatChooseOrder { get; set; }
	public uint OptionalTaskRewardID { get; }
	public bool NeedPlayPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentGrowAnim { get; }
	public bool HasRepurchaseBtnClick { get; }

	// Methods

	// RVA: 0x3245CC8 Offset: 0x3245CC8 VA: 0x3245CC8
	public uint get_OptionalBundleItemRepeatChooseOrder() { }

	// RVA: 0x3245D28 Offset: 0x3245D28 VA: 0x3245D28
	public void set_OptionalBundleItemRepeatChooseOrder(uint value) { }

	// RVA: 0x3245D90 Offset: 0x3245D90 VA: 0x3245D90
	public uint get_OptionalTaskRewardID() { }

	// RVA: 0x3245DF0 Offset: 0x3245DF0 VA: 0x3245DF0
	public bool get_NeedPlayPermanentMergeAnim() { }

	// RVA: 0x3245E48 Offset: 0x3245E48 VA: 0x3245E48
	public bool get_CanPlayWeaponSkinPermanentMergeAnim() { }

	// RVA: 0x3245EA0 Offset: 0x3245EA0 VA: 0x3245EA0
	public bool get_CanPlayWeaponSkinPermanentGrowAnim() { }

	// RVA: 0x3245EF8 Offset: 0x3245EF8 VA: 0x3245EF8
	public bool get_HasRepurchaseBtnClick() { }

	// RVA: 0x3245F50 Offset: 0x3245F50 VA: 0x3245F50
	public static ResourceID GetResourceID() { }

	// RVA: 0x3246004 Offset: 0x3246004 VA: 0x3246004 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3246BFC Offset: 0x3246BFC VA: 0x3246BFC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3246C60 Offset: 0x3246C60 VA: 0x3246C60
	private void OnEnable() { }

	// RVA: 0x3246DA8 Offset: 0x3246DA8 VA: 0x3246DA8 Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x3246E94 Offset: 0x3246E94 VA: 0x3246E94 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x3246F80 Offset: 0x3246F80 VA: 0x3246F80 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x324700C Offset: 0x324700C VA: 0x324700C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3247268 Offset: 0x3247268 VA: 0x3247268
	public void SetRewardsData(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, bool isLastWnd = true, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x3247C2C Offset: 0x3247C2C VA: 0x3247C2C
	public void SetOptionalRewardData(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x32480F4 Offset: 0x32480F4 VA: 0x32480F4
	public void ShowView() { }

	// RVA: 0x324814C Offset: 0x324814C VA: 0x324814C
	public void ShowViewNoLimit() { }

	// RVA: 0x32489D4 Offset: 0x32489D4 VA: 0x32489D4
	private void PlayAnim() { }

	// RVA: 0x3248F40 Offset: 0x3248F40 VA: 0x3248F40
	public void SetRewardContainerPosAndActive(Nullable<float> x, Nullable<float> y, bool active) { }

	// RVA: 0x32491A4 Offset: 0x32491A4 VA: 0x32491A4
	public void SetRewardContainerActive(bool active) { }

	// RVA: 0x3249264 Offset: 0x3249264 VA: 0x3249264
	public void SetWndTitle(string key) { }

	// RVA: 0x3249340 Offset: 0x3249340 VA: 0x3249340
	public void SetTransferHint(string content) { }

	// RVA: 0x3249448 Offset: 0x3249448 VA: 0x3249448
	public void SelectWndStyle(object userData) { }

	// RVA: 0x3249AE4 Offset: 0x3249AE4 VA: 0x3249AE4
	public void SetRewardFeatureCfgParamByERewardFeatureType(RewardWndCfg cfg) { }

	// RVA: 0x3249C0C Offset: 0x3249C0C VA: 0x3249C0C
	public void EnableShowFeature(bool enableShowFeature) { }

	// RVA: 0x3249C6C Offset: 0x3249C6C VA: 0x3249C6C
	public void EnableShowIntervalAnim(bool enableShowOneByOneAnim = false) { }

	[IDTag(1)]
	// RVA: 0x3249CD0 Offset: 0x3249CD0 VA: 0x3249CD0
	public void SetFeatureRewardsParams(RewardWndCfg cfg) { }

	[IDTag(0)]
	// RVA: 0x3249FE8 Offset: 0x3249FE8 VA: 0x3249FE8
	public void SetFeatureRewardsParams(bool enableShowFeature, bool forceShowRewardFeaure = false, bool isShowAll = false, bool enableShowAnim = false, bool isBigPrice = false, bool skipBundleOpenAnim = false) { }

	[IDTag(1)]
	// RVA: 0x324A1D8 Offset: 0x324A1D8 VA: 0x324A1D8
	public void EnableBuyAgain(UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, uint price, string strBtnName, UIGachaSilverbladeRewardWndController.PurchaseDelegate purchase, bool primeGemsAware = false) { }

	[IDTag(0)]
	// RVA: 0x324A80C Offset: 0x324A80C VA: 0x324A80C
	public void EnableBuyAgain(UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, string currencyIcon, uint couponCnt, uint price, string strBtnName, UIGachaSilverbladeRewardWndController.PurchaseDelegate purchase, bool primeGemsAware = false) { }

	// RVA: 0x324A940 Offset: 0x324A940 VA: 0x324A940
	public bool IsThisWeaponSkinCanbeMerged(uint itemId, int souceType) { }

	// RVA: 0x3247370 Offset: 0x3247370 VA: 0x3247370
	private void InitRewardsNoLimit(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, List<CommonRewardItemInfo> beforeOpenBundleList) { }

	// RVA: 0x3247A54 Offset: 0x3247A54 VA: 0x3247A54
	private void RefreshTokenCountInReward() { }

	// RVA: 0x324AA00 Offset: 0x324AA00 VA: 0x324AA00
	private bool CheckNeedToPlayMergeAnim() { }

	// RVA: 0x324C564 Offset: 0x324C564 VA: 0x324C564
	public void InitOptionalTaskRewards(List<CommonRewardItemInfo> infoList) { }

	// RVA: 0x3247CF0 Offset: 0x3247CF0 VA: 0x3247CF0
	private void InitOptionalRewards(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x324C774 Offset: 0x324C774 VA: 0x324C774
	public OptionalBundleShowData GetOptionalShowData(uint order) { }

	// RVA: 0x324C830 Offset: 0x324C830 VA: 0x324C830
	public bool HasOptionalTaskActivityReward(uint itemID, out uint activityId) { }

	// RVA: 0x324C8F8 Offset: 0x324C8F8 VA: 0x324C8F8
	public void OnOptionalTaskRewardSelected(uint itemID, uint activityId) { }

	// RVA: 0x324CA70 Offset: 0x324CA70 VA: 0x324CA70
	public ICollection<uint> RefreshOptionalViewsNew() { }

	// RVA: 0x324DF54 Offset: 0x324DF54 VA: 0x324DF54
	private void SetExchangeTokenReturnLabel(int totalNeedOpenBundleItemNum, uint returnItemNum, string result) { }

	// RVA: 0x324D284 Offset: 0x324D284 VA: 0x324D284
	private void SetOptionalBundleOwnedItemReturnData(OptionalBundleShowData data, ref uint ownedItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic) { }

	// RVA: 0x324D45C Offset: 0x324D45C VA: 0x324D45C
	private void SetOptionalBundleUniqueItemReturnData(OptionalBundleShowData data, ref uint noReturnDataItemNum, ref uint uniqueItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x324E25C Offset: 0x324E25C VA: 0x324E25C
	private void CalOneItemReturnToken(OptionalBundleShowData data, out uint coin, out uint diamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x324D658 Offset: 0x324D658 VA: 0x324D658
	private void GetReturnTokenAsStringAndPreSetLabelSymbol(UILabel label, uint coin, uint diamond, Dictionary<uint, uint> tokenDic, uint multiple, int totalNeedChangeNum, uint returnItemNum) { }

	// RVA: 0x3248638 Offset: 0x3248638 VA: 0x3248638
	private void AdjustWindowVFX() { }

	// RVA: 0x3248380 Offset: 0x3248380 VA: 0x3248380
	private void AdjustBGViewWithNoLimit() { }

	// RVA: 0x32485AC Offset: 0x32485AC VA: 0x32485AC
	private void AdjustBeforeOpenBundleBGViewWithNoLimit() { }

	// RVA: 0x3249EC8 Offset: 0x3249EC8 VA: 0x3249EC8
	public void SetForceShowRewardFeaure(bool flag) { }

	// RVA: 0x3249F28 Offset: 0x3249F28 VA: 0x3249F28
	public void SetShowAll(bool flag) { }

	// RVA: 0x3249F88 Offset: 0x3249F88 VA: 0x3249F88
	public void SetBigPrice(bool flag) { }

	// RVA: 0x324BB34 Offset: 0x324BB34 VA: 0x324BB34
	private void CheckOnlyHasOneRandomCollectionItemAndCantEquip() { }

	// RVA: 0x324E684 Offset: 0x324E684 VA: 0x324E684
	private void ProcessGachaItemsForGoVault() { }

	// RVA: 0x324E888 Offset: 0x324E888 VA: 0x324E888
	private void CheckForUniqueGoVaultCandidate() { }

	// RVA: 0x324EAB4 Offset: 0x324EAB4 VA: 0x324EAB4
	private bool CanEquipMoreItemsOfType(CommonRewardItemInfo itemInfo) { }

	// RVA: 0x324EE90 Offset: 0x324EE90 VA: 0x324EE90
	private bool IsEmote(CommonRewardItemInfo info) { }

	// RVA: 0x324ECC8 Offset: 0x324ECC8 VA: 0x324ECC8
	private bool IsWeapon(CommonRewardItemInfo info) { }

	// RVA: 0x324ED54 Offset: 0x324ED54 VA: 0x324ED54
	private UIGachaSilverbladeRewardWndController.GoVaultType GetGoVaultType(CommonRewardItemInfo info) { }

	// RVA: 0x324EF1C Offset: 0x324EF1C VA: 0x324EF1C
	private UICommonRewardGoPosController CreateGoVaultController(UIGachaSilverbladeRewardWndController.GoVaultType goVaultType) { }

	// RVA: 0x324F0A4 Offset: 0x324F0A4 VA: 0x324F0A4
	private bool IsPhotoGroupTemplate(CommonRewardItemInfo info) { }

	// RVA: 0x324BBC0 Offset: 0x324BBC0 VA: 0x324BBC0
	private void CheckPhotoGroupTemplateShowGoTakePhoto() { }

	// RVA: 0x3248D3C Offset: 0x3248D3C VA: 0x3248D3C
	private void ShowRewardsViewNoLimit() { }

	// RVA: 0x32486E4 Offset: 0x32486E4 VA: 0x32486E4
	private void RefreshOriginRewardView(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x324F6A4 Offset: 0x324F6A4 VA: 0x324F6A4
	private void RefreshFinalRewardView(List<CommonRewardItemInfo> rewardInfoList) { }

	// RVA: 0x324FE40 Offset: 0x324FE40 VA: 0x324FE40
	private void RefreshOKBtnFastEquip() { }

	// RVA: 0x324F484 Offset: 0x324F484 VA: 0x324F484
	private void ShowGachaLucky() { }

	// RVA: 0x32501A8 Offset: 0x32501A8 VA: 0x32501A8
	private void ShowGachaLuckyEnterVFX() { }

	// RVA: 0x324ACAC Offset: 0x324ACAC VA: 0x324ACAC
	public void MergeWeaponSkinItemInfo() { }

	// RVA: 0x3250424 Offset: 0x3250424 VA: 0x3250424
	public void OnPetToggle(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x32504B4 Offset: 0x32504B4 VA: 0x32504B4
	private void OnPetToggleWithNoLimit(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x3250920 Offset: 0x3250920 VA: 0x3250920
	public void OnCollectionTypeToggle(uint selectItemId) { }

	// RVA: 0x3250F80 Offset: 0x3250F80 VA: 0x3250F80
	public void OnClothTypeToggle(uint selectItemId) { }

	// RVA: 0x32513F8 Offset: 0x32513F8 VA: 0x32513F8
	public void OnAvatarToggle(uint selectid = 0) { }

	// RVA: 0x3251464 Offset: 0x3251464 VA: 0x3251464
	public void OnAvatarToggleWithNoLimit(uint selectid = 0) { }

	// RVA: 0x32517C4 Offset: 0x32517C4 VA: 0x32517C4
	private bool CheckFeatureCanShowNoLimit(CommonRewardItemInfo info) { }

	// RVA: 0x324F140 Offset: 0x324F140 VA: 0x324F140
	private void ShowRewardFeatureViewNew() { }

	// RVA: 0x32519C0 Offset: 0x32519C0 VA: 0x32519C0
	private void ShowRewardsAtLast(bool needProcessExtraAward = false) { }

	// RVA: 0x3251E14 Offset: 0x3251E14 VA: 0x3251E14
	private void ShowRewardsViewAtLast(bool needProcessExtraAward = false) { }

	// RVA: 0x3254A24 Offset: 0x3254A24 VA: 0x3254A24
	private void TryShowOpenBundleView() { }

	[IteratorStateMachine]
	// RVA: 0x3254CCC Offset: 0x3254CCC VA: 0x3254CCC
	private IEnumerator CoShowOpenBundle() { }

	[IteratorStateMachine]
	// RVA: 0x3254C20 Offset: 0x3254C20 VA: 0x3254C20
	private IEnumerator CoShowRewardUITable2() { }

	// RVA: 0x3253CA4 Offset: 0x3253CA4 VA: 0x3253CA4
	private void ShowTitleView() { }

	// RVA: 0x325222C Offset: 0x325222C VA: 0x325222C
	private void ShowGuaranteedDrop() { }

	// RVA: 0x3252730 Offset: 0x3252730 VA: 0x3252730
	private void ShowGachaTipsView() { }

	// RVA: 0x3252E50 Offset: 0x3252E50 VA: 0x3252E50
	private void ShowIPCollabTipsView() { }

	// RVA: 0x3253314 Offset: 0x3253314 VA: 0x3253314
	private void ShowBtnsView() { }

	// RVA: 0x3254F30 Offset: 0x3254F30 VA: 0x3254F30
	private bool ShowGachaTokenGroupView() { }

	// RVA: 0x3255BB4 Offset: 0x3255BB4 VA: 0x3255BB4
	private bool ShowExchangeTokenGroupView() { }

	// RVA: 0x32564BC Offset: 0x32564BC VA: 0x32564BC
	private void ConfigExchangeBtn() { }

	// RVA: 0x3256320 Offset: 0x3256320 VA: 0x3256320
	private void SortVoucherList() { }

	// RVA: 0x32555F4 Offset: 0x32555F4 VA: 0x32555F4
	private void InitVoucherView() { }

	// RVA: 0x3255AB8 Offset: 0x3255AB8 VA: 0x3255AB8
	private void StartVoucherCarousel() { }

	// RVA: 0x3256768 Offset: 0x3256768 VA: 0x3256768 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x32567C8 Offset: 0x32567C8 VA: 0x32567C8
	private void ShowTokenGuide() { }

	// RVA: 0x3256B3C Offset: 0x3256B3C VA: 0x3256B3C
	private void OnTokenGuideFinish() { }

	// RVA: 0x3257058 Offset: 0x3257058 VA: 0x3257058
	private void OnAnimEvt(string data) { }

	// RVA: 0x3254010 Offset: 0x3254010 VA: 0x3254010
	private void ShowRightBottomView() { }

	// RVA: 0x32576F8 Offset: 0x32576F8 VA: 0x32576F8
	private void PlayGotTokenVFX() { }

	[IteratorStateMachine]
	// RVA: 0x3257F40 Offset: 0x3257F40 VA: 0x3257F40
	private IEnumerator PlayGotTokenVFXCoroutine() { }

	// RVA: 0x3257FEC Offset: 0x3257FEC VA: 0x3257FEC
	private void StartTokenFly(GameObject vfx) { }

	// RVA: 0x3251A40 Offset: 0x3251A40 VA: 0x3251A40
	private bool ShowAutoOpenBoxBundleVFX() { }

	// RVA: 0x32582A4 Offset: 0x32582A4 VA: 0x32582A4
	private void TryResumeGachaTips() { }

	// RVA: 0x3247078 Offset: 0x3247078 VA: 0x3247078
	private void ShowShareButtonView() { }

	// RVA: 0x3251848 Offset: 0x3251848 VA: 0x3251848
	private void SetCommonWndVisble(bool flag) { }

	// RVA: 0x325489C Offset: 0x325489C VA: 0x325489C
	private void SetHideRefreshEasylistFlag(bool isPlayInterval = false) { }

	// RVA: 0x3254578 Offset: 0x3254578 VA: 0x3254578
	private void CheckAndShowPermanentAnim() { }

	// RVA: 0x3258334 Offset: 0x3258334 VA: 0x3258334
	private void ShowPermanentMerge() { }

	// RVA: 0x32585D4 Offset: 0x32585D4 VA: 0x32585D4
	private void AfterPermanentMerged() { }

	// RVA: 0x325849C Offset: 0x325849C VA: 0x325849C
	private void ShowPermanentGrow() { }

	// RVA: 0x325873C Offset: 0x325873C VA: 0x325873C
	private void StartPermanentStep2() { }

	// RVA: 0x32588C8 Offset: 0x32588C8 VA: 0x32588C8
	private void StartPermanentStep3() { }

	// RVA: 0x32589D8 Offset: 0x32589D8 VA: 0x32589D8
	private void StartPermanentStep4() { }

	// RVA: 0x3258FC8 Offset: 0x3258FC8 VA: 0x3258FC8
	private void StartPermanentStep5(List<CommonRewardItemInfo> showCongratulationsList, bool skipAnim = true) { }

	// RVA: 0x3254610 Offset: 0x3254610 VA: 0x3254610
	private void CheckPermanentFull() { }

	// RVA: 0x32594B0 Offset: 0x32594B0 VA: 0x32594B0
	public void RefreshCurrencyCountDown(DateTime time) { }

	// RVA: 0x324A354 Offset: 0x324A354 VA: 0x324A354
	private void RefreshBuyAgainBtnView(ResourceID couponResId) { }

	// RVA: 0x3259664 Offset: 0x3259664 VA: 0x3259664
	private bool UsePrimeGemsRepurchase() { }

	// RVA: 0x3259784 Offset: 0x3259784 VA: 0x3259784
	private void RefreshPrimeGemsDiamondRepurchase() { }

	// RVA: 0x32598C0 Offset: 0x32598C0 VA: 0x32598C0
	private void RefreshPrimeGemsMixedRepurchase(ResourceID couponResId) { }

	// RVA: 0x3259AF0 Offset: 0x3259AF0 VA: 0x3259AF0
	private void SplitGemCost(uint gemCost, out int primeGemsUsed, out int diamondUsed) { }

	// RVA: 0x3259A84 Offset: 0x3259A84 VA: 0x3259A84
	private int GetUsablePrimeGems() { }

	// RVA: 0x3259BCC Offset: 0x3259BCC VA: 0x3259BCC
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x3259C5C Offset: 0x3259C5C VA: 0x3259C5C
	private void BannerEquipWithNoLimit(uint itemID, bool data0, bool data2) { }

	// RVA: 0x3259FD0 Offset: 0x3259FD0 VA: 0x3259FD0
	private void RefreshItemSelectStateAfterEquip(int index, bool isSuccess) { }

	// RVA: 0x325A6A0 Offset: 0x325A6A0 VA: 0x325A6A0
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x325A77C Offset: 0x325A77C VA: 0x325A77C
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x325A8A8 Offset: 0x325A8A8 VA: 0x325A8A8
	private void CommonEquipWithNoLimit(List<uint> idList, bool data0, bool data2) { }

	// RVA: 0x325AD24 Offset: 0x325AD24 VA: 0x325AD24
	public void RemoveWeaponSkinsInNewItemCache(IEnumerable<uint> Ids) { }

	// RVA: 0x325B11C Offset: 0x325B11C VA: 0x325B11C
	private void OnEmoteEquipResult(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x325B1AC Offset: 0x325B1AC VA: 0x325B1AC
	private void EmoteEquipWithNoLimit(uint emoteId, bool data0, bool data2) { }

	// RVA: 0x325B474 Offset: 0x325B474 VA: 0x325B474
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x325B5D8 Offset: 0x325B5D8 VA: 0x325B5D8
	private void OnAvatarEquipResult(UiAvatarUpdateContext ctx) { }

	// RVA: 0x325A3DC Offset: 0x325A3DC VA: 0x325A3DC
	public void OnEquipSuccess(bool isTipShow = true, int selectCount = 0) { }

	// RVA: 0x325A59C Offset: 0x325A59C VA: 0x325A59C
	public void OnEquipFail() { }

	// RVA: 0x325BAB8 Offset: 0x325BAB8 VA: 0x325BAB8
	private void ShowResult(bool isTipShow = true) { }

	// RVA: 0x325A488 Offset: 0x325A488 VA: 0x325A488
	private void AutoClose() { }

	// RVA: 0x325BCB8 Offset: 0x325BCB8 VA: 0x325BCB8
	private void OnClose() { }

	// RVA: 0x3256C74 Offset: 0x3256C74 VA: 0x3256C74
	private void OnOKBtnClick() { }

	// RVA: 0x325C024 Offset: 0x325C024 VA: 0x325C024
	private void OnOKBtnFastEquipChanged() { }

	// RVA: 0x325C9A8 Offset: 0x325C9A8 VA: 0x325C9A8
	private void OnOpenBtnClick() { }

	// RVA: 0x325CD64 Offset: 0x325CD64 VA: 0x325CD64
	private void OnChooseBtnClick() { }

	// RVA: 0x325CDFC Offset: 0x325CDFC VA: 0x325CDFC Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x325B7A0 Offset: 0x325B7A0 VA: 0x325B7A0
	private void UpdateAvatarClothData(uint itemID) { }

	// RVA: 0x325CEC8 Offset: 0x325CEC8 VA: 0x325CEC8
	public void OnToggleSelected() { }

	// RVA: 0x325C430 Offset: 0x325C430 VA: 0x325C430
	public void RefreshCurrentItemToggleState() { }

	// RVA: 0x325D1C8 Offset: 0x325D1C8 VA: 0x325D1C8
	private void OnFastEquipClick() { }

	// RVA: 0x325D228 Offset: 0x325D228 VA: 0x325D228
	private void FastEquipWithNoLimit() { }

	// RVA: 0x326081C Offset: 0x326081C VA: 0x326081C
	private List<CommonRewardItemInfo> SortClothesInfoByLinkSetID(ICollection<CommonRewardItemInfo> infoList) { }

	// RVA: 0x3261238 Offset: 0x3261238 VA: 0x3261238
	private bool CheckItemABReady(CSSharedItemData itemData) { }

	// RVA: 0x3261310 Offset: 0x3261310 VA: 0x3261310
	private void OnRepurchaseBtnClick() { }

	// RVA: 0x32613F8 Offset: 0x32613F8 VA: 0x32613F8
	private void OnSkipMaskClick() { }

	// RVA: 0x32617EC Offset: 0x32617EC VA: 0x32617EC
	private void OnSkipPermanentMergeMaskClick() { }

	// RVA: 0x32618D4 Offset: 0x32618D4 VA: 0x32618D4
	public void OnShareBtnClick() { }

	// RVA: 0x3261B3C Offset: 0x3261B3C VA: 0x3261B3C
	private void OnGemRefundTipsBtnClick() { }

	// RVA: 0x3261E30 Offset: 0x3261E30 VA: 0x3261E30
	private void OnGoToExchangeClick() { }

	// RVA: 0x325CA64 Offset: 0x325CA64 VA: 0x325CA64
	private void DefOpenAction() { }

	// RVA: 0x3261F94 Offset: 0x3261F94 VA: 0x3261F94
	public void AutoOpenOptionalBundle() { }

	// RVA: 0x32621BC Offset: 0x32621BC VA: 0x32621BC
	public void SetUseNewItem() { }

	// RVA: 0x32498D8 Offset: 0x32498D8 VA: 0x32498D8
	private void CreateWndStyle(object userData) { }

	// RVA: 0x3262218 Offset: 0x3262218 VA: 0x3262218
	public void OnLastWndOpen() { }

	// RVA: 0x325011C Offset: 0x325011C VA: 0x325011C
	public bool HideToggle() { }

	// RVA: 0x3262294 Offset: 0x3262294 VA: 0x3262294 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x32623AC Offset: 0x32623AC VA: 0x32623AC
	private void CheckItemExceedMaxNum() { }

	// RVA: 0x3262840 Offset: 0x3262840 VA: 0x3262840 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3262DD8 Offset: 0x3262DD8 VA: 0x3262DD8
	public bool HasAvatar() { }

	// RVA: 0x324B8B0 Offset: 0x324B8B0 VA: 0x324B8B0
	private void SetFeatureData(CommonRewardItemInfo info, int index) { }

	// RVA: 0x324AE80 Offset: 0x324AE80 VA: 0x324AE80
	private void SetBundleData(CommonRewardItemInfo info) { }

	// RVA: 0x324BA48 Offset: 0x324BA48 VA: 0x324BA48
	private void SetBoxData() { }

	[IDTag(1)]
	// RVA: 0x3262E30 Offset: 0x3262E30 VA: 0x3262E30
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, bool mustGrandPrize = false) { }

	[IDTag(2)]
	// RVA: 0x3262EE0 Offset: 0x3262EE0 VA: 0x3262EE0
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x324B1A0 Offset: 0x324B1A0 VA: 0x324B1A0
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, Dictionary<uint, uint> toggledWeaponIDs, Dictionary<uint, uint> toggledCollectionIDs, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x324AD1C Offset: 0x324AD1C VA: 0x324AD1C
	private void SetIsReward(CommonRewardItemInfo info) { }

	// RVA: 0x324AD9C Offset: 0x324AD9C VA: 0x324AD9C
	private void SetBooyahPassExp(CommonRewardItemInfo info, ref uint bpExpIncre) { }

	[IDTag(1)]
	// RVA: 0x3263180 Offset: 0x3263180 VA: 0x3263180
	private void SetClothToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	[IDTag(0)]
	// RVA: 0x324BDE4 Offset: 0x324BDE4 VA: 0x324BDE4
	private void SetClothToggleInfo(CommonRewardItemInfo info, Dictionary<byte, uint> toggledClothTypes, bool mustGrandPrize = false) { }

	// RVA: 0x324C1D4 Offset: 0x324C1D4 VA: 0x324C1D4
	private void SetPetSkinToggleInfo(CommonRewardItemInfo info, bool mustGrandPrize = false) { }

	// RVA: 0x3262F98 Offset: 0x3262F98 VA: 0x3262F98
	private bool IsItemCanEquip(CommonRewardItemInfo info) { }

	// RVA: 0x3259F24 Offset: 0x3259F24 VA: 0x3259F24
	private List<uint> GetSelectedItemIDList() { }

	// RVA: 0x3263208 Offset: 0x3263208 VA: 0x3263208
	public bool ShowTween() { }

	// RVA: 0x3263260 Offset: 0x3263260 VA: 0x3263260
	public bool UseNewItem() { }

	// RVA: 0x32632B8 Offset: 0x32632B8 VA: 0x32632B8
	public bool IsOptionalTaskReward() { }

	// RVA: 0x3263318 Offset: 0x3263318 VA: 0x3263318
	public bool PlayInterval() { }

	// RVA: 0x326336C Offset: 0x326336C VA: 0x326336C
	public bool IsCurIndexInNoLimitDataDict(int index, out CommonRewardNoLimitData noLimitData) { }

	// RVA: 0x324D1C8 Offset: 0x324D1C8 VA: 0x324D1C8
	public bool IsSelectAllOptionalBundleItem() { }

	// RVA: 0x324C688 Offset: 0x324C688 VA: 0x324C688
	private bool CanOnlyObtainOnce(OptionalBundleShowData data) { }

	// RVA: 0x3263438 Offset: 0x3263438 VA: 0x3263438
	public EOptionalBundleViewsType GetOptionalBundleViewsType() { }

	// RVA: 0x32546BC Offset: 0x32546BC VA: 0x32546BC
	private bool CheckRewardListIsAllQuickMessage() { }

	// RVA: 0x3254D78 Offset: 0x3254D78 VA: 0x3254D78
	private bool CheckRewardListContainQuickMessage() { }

	// RVA: 0x32575E0 Offset: 0x32575E0 VA: 0x32575E0
	private bool ShowTokenTowerProgress() { }

	// RVA: 0x3263498 Offset: 0x3263498 VA: 0x3263498
	public List<CommonRewardItemInfo> GetRewardList() { }

	// RVA: 0x3257B48 Offset: 0x3257B48 VA: 0x3257B48
	private bool ShowVirtualBrandCollectionValue() { }

	// RVA: 0x325BF2C Offset: 0x325BF2C VA: 0x325BF2C
	private void ExecuteOriginalOKBtnClickActions() { }

	[IteratorStateMachine]
	// RVA: 0x32634F8 Offset: 0x32634F8 VA: 0x32634F8
	private IEnumerator BPCardUnlockWithControllerContextCoroutine(bool isPremiumPlus) { }

	[IteratorStateMachine]
	// RVA: 0x32635BC Offset: 0x32635BC VA: 0x32635BC
	private IEnumerator DelayShowEvoAccessWndCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x325BE5C Offset: 0x325BE5C VA: 0x325BE5C
	private IEnumerator BeforeOnOKBtnClickActionExecuteCoroutine(List<Func<IEnumerator>> actionList) { }

	// RVA: 0x325BD1C Offset: 0x325BD1C VA: 0x325BD1C
	private bool CheckRewardContainsBPCard() { }

	// RVA: 0x3263654 Offset: 0x3263654 VA: 0x3263654 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3246AC8 Offset: 0x3246AC8 VA: 0x3246AC8
	private void InitRewardItemTemplate() { }

	// RVA: 0x3263A58 Offset: 0x3263A58 VA: 0x3263A58
	public void .ctor() { }

	// RVA: 0x3263F00 Offset: 0x3263F00 VA: 0x3263F00
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x32640A0 Offset: 0x32640A0 VA: 0x32640A0
	private IEnumerator <OnOKBtnClick>b__329_0() { }

	[CompilerGenerated]
	// RVA: 0x32640A4 Offset: 0x32640A4 VA: 0x32640A4
	private UITable2.IUITable2Item <InitRewardItemTemplate>b__390_0() { }

	[CompilerGenerated]
	// RVA: 0x32641DC Offset: 0x32641DC VA: 0x32641DC
	private UITable2.IUITable2Item <InitRewardItemTemplate>b__390_1() { }

	// RVA: 0x3264290 Offset: 0x3264290 VA: 0x3264290
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3264298 Offset: 0x3264298 VA: 0x3264298
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x32642A0 Offset: 0x32642A0 VA: 0x32642A0
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x32642A8 Offset: 0x32642A8 VA: 0x32642A8
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x32642B0 Offset: 0x32642B0 VA: 0x32642B0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x32642B8 Offset: 0x32642B8 VA: 0x32642B8
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x32642C0 Offset: 0x32642C0 VA: 0x32642C0
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x32642C8 Offset: 0x32642C8 VA: 0x32642C8
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x32642D0 Offset: 0x32642D0 VA: 0x32642D0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x32642D8 Offset: 0x32642D8 VA: 0x32642D8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x32642E0 Offset: 0x32642E0 VA: 0x32642E0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RewardItemTemplateType // TypeDefIndex: 20766
{

	// Fields
	public int value__; // 0x0
	public const UIGachaSilverbladeRewardWndController.RewardItemTemplateType Normal = 0;
	public const UIGachaSilverbladeRewardWndController.RewardItemTemplateType TenReward = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GoVaultType // TypeDefIndex: 20767
{

	// Fields
	public int value__; // 0x0
	public const UIGachaSilverbladeRewardWndController.GoVaultType None = 0;
	public const UIGachaSilverbladeRewardWndController.GoVaultType Emote = 1;
	public const UIGachaSilverbladeRewardWndController.GoVaultType Collection = 2;
	public const UIGachaSilverbladeRewardWndController.GoVaultType Weapon = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RepurchaseCurrencyType // TypeDefIndex: 20768
{

	// Fields
	public int value__; // 0x0
	public const UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType NONE = 0;
	public const UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType FREE = 1;
	public const UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType COUPON = 2;
	public const UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType GOLD = 3;
	public const UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType DIAMOND = 4;
	public const UIGachaSilverbladeRewardWndController.RepurchaseCurrencyType MIXED = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PurchaseDelegate : MulticastDelegate // TypeDefIndex: 20769
{

	// Methods

	// RVA: 0x326F0A0 Offset: 0x326F0A0 VA: 0x326F0A0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x326F144 Offset: 0x326F144 VA: 0x326F144 Slot: 13
	public virtual void Invoke(bool isRepurchase);

	// RVA: 0x326F158 Offset: 0x326F158 VA: 0x326F158 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool isRepurchase, AsyncCallback callback, object object);

	// RVA: 0x326F214 Offset: 0x326F214 VA: 0x326F214 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20770
{

	// Fields
	public static readonly UIGachaSilverbladeRewardWndController.<>c <>9; // 0x0
	public static Converter<CommonRewardItemInfo, uint> <>9__268_0; // 0x8

	// Methods

	// RVA: 0x326F220 Offset: 0x326F220 VA: 0x326F220
	private static void .cctor() { }

	// RVA: 0x326F284 Offset: 0x326F284 VA: 0x326F284
	public void .ctor() { }

	// RVA: 0x326F28C Offset: 0x326F28C VA: 0x326F28C
	internal uint <ShowRewardsViewAtLast>b__268_0(CommonRewardItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 20771
{

	// Fields
	public UILabel label; // 0x10
	public int symbolIdx; // 0x18
	public StringBuilder sb; // 0x20
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x28
	public int totalNeedChangeNum; // 0x30
	public uint returnItemNum; // 0x34

	// Methods

	// RVA: 0x326F2B0 Offset: 0x326F2B0 VA: 0x326F2B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_1 // TypeDefIndex: 20772
{

	// Fields
	public KeyValuePair<uint, uint> kv; // 0x10
	public UIGachaSilverbladeRewardWndController.<>c__DisplayClass235_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x326F2B8 Offset: 0x326F2B8 VA: 0x326F2B8
	public void .ctor() { }

	// RVA: 0x326F2C0 Offset: 0x326F2C0 VA: 0x326F2C0
	internal void <GetReturnTokenAsStringAndPreSetLabelSymbol>b__0(bool downloadSuccess, string iconName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass273_0 // TypeDefIndex: 20773
{

	// Fields
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x326F4E4 Offset: 0x326F4E4 VA: 0x326F4E4
	public void .ctor() { }

	// RVA: 0x326F4EC Offset: 0x326F4EC VA: 0x326F4EC
	internal void <ShowGuaranteedDrop>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass274_0 // TypeDefIndex: 20774
{

	// Fields
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x326F7C0 Offset: 0x326F7C0 VA: 0x326F7C0
	public void .ctor() { }

	// RVA: 0x326F7C8 Offset: 0x326F7C8 VA: 0x326F7C8
	internal void <ShowGachaTipsView>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass303_0 // TypeDefIndex: 20775
{

	// Fields
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x326FACC Offset: 0x326FACC VA: 0x326FACC
	public void .ctor() { }

	// RVA: 0x326FAD4 Offset: 0x326FAD4 VA: 0x326FAD4
	internal void <StartPermanentStep4>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass304_0 // TypeDefIndex: 20776
{

	// Fields
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x326FAFC Offset: 0x326FAFC VA: 0x326FAFC
	public void .ctor() { }

	// RVA: 0x326FB04 Offset: 0x326FB04 VA: 0x326FB04
	internal void <StartPermanentStep5>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass329_0 // TypeDefIndex: 20777
{

	// Fields
	public bool isPremiumPlus; // 0x10
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x18

	// Methods

	// RVA: 0x326FB2C Offset: 0x326FB2C VA: 0x326FB2C
	public void .ctor() { }

	// RVA: 0x326FB34 Offset: 0x326FB34 VA: 0x326FB34
	internal IEnumerator <OnOKBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass338_0 // TypeDefIndex: 20778
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x326FB58 Offset: 0x326FB58 VA: 0x326FB58
	public void .ctor() { }

	// RVA: 0x326FB60 Offset: 0x326FB60 VA: 0x326FB60
	internal bool <FastEquipWithNoLimit>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass338_1 // TypeDefIndex: 20779
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x326FB90 Offset: 0x326FB90 VA: 0x326FB90
	public void .ctor() { }

	// RVA: 0x326FB98 Offset: 0x326FB98 VA: 0x326FB98
	internal bool <FastEquipWithNoLimit>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass367_0 // TypeDefIndex: 20780
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x326FBC8 Offset: 0x326FBC8 VA: 0x326FBC8
	public void .ctor() { }

	// RVA: 0x326FBD0 Offset: 0x326FBD0 VA: 0x326FBD0
	internal bool <SetPetSkinToggleInfo>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BPCardUnlockWithControllerContextCoroutine>d__385 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20781
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x20
	public bool isPremiumPlus; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x326FC00 Offset: 0x326FC00 VA: 0x326FC00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x326FC2C Offset: 0x326FC2C VA: 0x326FC2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x326FC30 Offset: 0x326FC30 VA: 0x326FC30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3270214 Offset: 0x3270214 VA: 0x3270214 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x327021C Offset: 0x327021C VA: 0x327021C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x327025C Offset: 0x327025C VA: 0x327025C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <BeforeOnOKBtnClickActionExecuteCoroutine>d__387 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20782
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public List<Func<IEnumerator>> actionList; // 0x20
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x28
	private List.Enumerator<Func<IEnumerator>> <>7__wrap1; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3270264 Offset: 0x3270264 VA: 0x3270264
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3270290 Offset: 0x3270290 VA: 0x3270290 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3270308 Offset: 0x3270308 VA: 0x3270308 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x3270520 Offset: 0x3270520 VA: 0x3270520
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x32705B0 Offset: 0x32705B0 VA: 0x32705B0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32705B8 Offset: 0x32705B8 VA: 0x32705B8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32705F8 Offset: 0x32705F8 VA: 0x32705F8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowOpenBundle>d__270 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20783
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3270600 Offset: 0x3270600 VA: 0x3270600
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x327062C Offset: 0x327062C VA: 0x327062C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3270630 Offset: 0x3270630 VA: 0x3270630 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3270A74 Offset: 0x3270A74 VA: 0x3270A74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3270A7C Offset: 0x3270A7C VA: 0x3270A7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3270ABC Offset: 0x3270ABC VA: 0x3270ABC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoShowRewardUITable2>d__271 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20784
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3270AC4 Offset: 0x3270AC4 VA: 0x3270AC4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3270AF0 Offset: 0x3270AF0 VA: 0x3270AF0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3270AF4 Offset: 0x3270AF4 VA: 0x3270AF4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3270BB8 Offset: 0x3270BB8 VA: 0x3270BB8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3270BC0 Offset: 0x3270BC0 VA: 0x3270BC0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3270C00 Offset: 0x3270C00 VA: 0x3270C00 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowEvoAccessWndCoroutine>d__386 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20785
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
	// RVA: 0x3270C08 Offset: 0x3270C08 VA: 0x3270C08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3270C34 Offset: 0x3270C34 VA: 0x3270C34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3270C38 Offset: 0x3270C38 VA: 0x3270C38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3270EF0 Offset: 0x3270EF0 VA: 0x3270EF0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3270EF8 Offset: 0x3270EF8 VA: 0x3270EF8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3270F38 Offset: 0x3270F38 VA: 0x3270F38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayGotTokenVFXCoroutine>d__290 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20786
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeRewardWndController <>4__this; // 0x20
	private int <i>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3270F40 Offset: 0x3270F40 VA: 0x3270F40
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3270F6C Offset: 0x3270F6C VA: 0x3270F6C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3270F70 Offset: 0x3270F70 VA: 0x3270F70 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x327154C Offset: 0x327154C VA: 0x327154C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3271554 Offset: 0x3271554 VA: 0x3271554 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3271594 Offset: 0x3271594 VA: 0x3271594 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
