// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2RewardWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 14698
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
	private const float RewardItemWidth = 110;
	private const float RewardItemHeight = 470;
	private const float RewardSmallItemHeight = 348;
	private UIGachaNB2RewardWndView m_View; // 0x148
	private UIGachaNB2RewardWindowStyleController m_StyleBaseController; // 0x150
	private UIGachaNB2RewardWnd_BGStyleView m_StyleView; // 0x158
	private UIGachaNB2RewardWndItemController m_ExtraReward; // 0x160
	private CommonRewardItemInfo m_FreeRewardInfo; // 0x168
	private CommonRewardItemInfo m_ExtraRewardInfo; // 0x170
	private List<CommonRewardItemInfo> m_RewardInfoList; // 0x178
	private List<UIGachaNB2RewardWndItemController> m_RewardItemList; // 0x180
	private List<UIGachaNB2RewardWndSmallItemController> m_RewardSmallItemList; // 0x188
	private HashSet<ulong> m_WeaponSkinNeedToMergeSet; // 0x190
	private readonly List<CommonRewardItemInfo> m_RewardFeatureInfoList; // 0x198
	private readonly Dictionary<int, CommonRewardItemInfo> m_RewardFeatureIndexDic; // 0x1A0
	private readonly Dictionary<uint, OptionalBundleShowData> m_DicOrderToOptionalBundleShowData; // 0x1A8
	private UIVirtualBrandCollectionValueIncreaseWndController m_VirtualBrandCtrl; // 0x1B0
	private UIEmoteGoVault m_EmoteGoVaultCtrl; // 0x1B8
	private UIModelLoadout m_ModelLoadout; // 0x1C0
	private UIModelRandomCollection m_ModelRandomColletion; // 0x1C8
	private UIModelInventory m_ModelInventory; // 0x1D0
	private uint m_AllRewardScrollviewDelay; // 0x1D8
	private int m_CurRewardIdx; // 0x1DC
	private int m_FeatureIndex; // 0x1E0
	private uint m_TokenID; // 0x1E4
	private uint m_ShowRewardDC; // 0x1E8
	private uint m_ScrollviewDC; // 0x1EC
	private bool m_IsLastWnd; // 0x1F0
	public uint m_SelectAvatarID; // 0x1F4
	public uint m_SelectPetId; // 0x1F8
	public bool m_ChildWndKeepStyle; // 0x1FC
	private bool m_HasBundle; // 0x1FD
	public AutoOpenBoxBundleData m_AutoOpenBoxBundleData; // 0x200
	private UIFrontEndPreviewQuickMessageLinkController m_QuickMessageLinkCtrl; // 0x208
	private UIQuickMessagePreviewController m_QuickMessagePreviewCtrl; // 0x210
	private bool m_HasTreesureBoxOnlyOne; // 0x218
	private bool m_ForceShowRewardFeaure; // 0x219
	public uint m_GachaId; // 0x21C
	private UIModelGacha.GachaDrawType m_GachaDrawType; // 0x220
	public GachaLuckyData m_GachaLuckyData; // 0x228
	public bool m_IsCompletionExtraRewardGifted; // 0x230
	private UIGachaTokenTowerCompletionTipController m_CompletionTipCtrl; // 0x238
	public Dictionary<uint, uint> m_SelectPetSkinDict; // 0x240
	private const int m_MaxRewardCnt1Row = 5;
	private const uint m_FFTokenID = 271387055;
	private float m_ShowRewardSecondInterval; // 0x248
	private bool m_Instant; // 0x24C
	private bool m_First; // 0x24D
	private bool m_IsShowAll; // 0x24E
	private bool m_IsDestory; // 0x24F
	private bool m_IsCrate; // 0x250
	private bool m_HasShownFinished; // 0x251
	private bool m_UseNewItem; // 0x252
	private bool m_OnlyHasOneEmoteInSelectedItem; // 0x253
	private uint m_GoVaultEmoteItemID; // 0x254
	private bool m_ShowTween; // 0x258
	private GameObject m_FastEquipNormalBg; // 0x260
	private GameObject m_FastEquipDisableBg; // 0x268
	private UILabel m_FastEquipLabel; // 0x270
	private Color m_FastEquipNormalColor; // 0x278
	private Color m_FastEquipDisableColor; // 0x288
	private bool m_HasAvatar; // 0x298
	private bool m_IsOptionalTaskReward; // 0x299
	private bool m_NeedPlayPermanentMergeAnim; // 0x29A
	public bool m_CanPlayWeaponSkinPermanentMergeAnim; // 0x29B
	public bool m_CanPlayWeaponSkinPermanentGrowAnim; // 0x29C
	private bool m_RefreshEasyListInHide; // 0x29D
	private bool m_IgnoreEsc; // 0x29E
	private UICommonRewardWndController.WndStyleEnum m_wndStyle; // 0x2A0
	private bool m_EnableShowFeature; // 0x2A4
	private bool m_EnableShowBooyahPassExp; // 0x2A5
	private UICommonRewardWndController.RepurchaseCurrencyType m_RepurchaseCurrencyType; // 0x2A8
	private const string REPURCHASE_DIAMOND_ICON = "UI_Icon_bigdiamond";
	private uint m_RepurchasePrice; // 0x2AC
	private uint m_RepurchaseCouponCnt; // 0x2B0
	private string m_RepurchaseCurrencyIcon; // 0x2B8
	private bool m_RepurchasePrimeGemsAware; // 0x2C0
	private UICommonRewardWndController.PurchaseDelegate m_PurchaseDelegate; // 0x2C8
	private int m_EquippedSuccessNum; // 0x2D0
	private bool m_HaveShowFailTip; // 0x2D4
	private uint m_AutoCloseDC; // 0x2D8
	private bool m_EnableOKBtnClick; // 0x2DC
	private bool m_HasABNotReadyItem; // 0x2DD
	private uint m_ShowViewDelayCall; // 0x2E0
	private uint m_EquipAvatar; // 0x2E4
	private bool m_EquipCloth; // 0x2E8
	private List<uint> m_EquipClothList; // 0x2F0
	private uint m_PermanentAnimDC; // 0x2F8
	private uint m_PermanentMergeDc; // 0x2FC
	private bool m_RepurchaseBtnClick; // 0x300
	public Dictionary<int, CommonRewardNoLimitData> m_NoLimitDataDict; // 0x308
	public Dictionary<uint, CommonRewardItemInfo> m_SelectedItemIDToInfoDict; // 0x310
	public Dictionary<int, uint> m_EquipedIndexIDToItemIDDict; // 0x318
	private Dictionary<uint, uint> m_TokenNums; // 0x320
	private List<uint> m_VoucherList; // 0x328
	private int m_VoucherIndex; // 0x330
	private bool m_VoucherInitFlag; // 0x334
	private int OPTIONAL_REWARD_ITEM_MAX_NUM; // 0x338
	private HashSet<int> m_DeltaOwnedPetIDSet; // 0x340
	private int ForceCancelCount; // 0x348
	private bool m_HasNoForcedOpenBundle; // 0x34C
	private List<uint> m_BundleIDList; // 0x350
	private List<CommonRewardItemInfo> m_OptionalBundleInfoList; // 0x358
	public Queue<uint> OpenOptionalBundleSelectedOrder; // 0x360
	public List<uint> OpenOptionalBundleRequestList; // 0x368
	public uint OpenOptionalBundleCount; // 0x370
	private UIModelCollection m_ModelCollection; // 0x378
	private UIModelGacha m_ModelGacha; // 0x380
	public bool HippoCrisisForceFastEquip; // 0x388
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
	private const float DISTANCE_BETWEEN_EXTRA_REWARD_ITEM = 152;
	private bool m_EquipFromFastBuild; // 0x389
	private bool m_EnterCarousel; // 0x38A
	private uint m_QuickMessageMsgId; // 0x38C

	// Properties
	public uint OptionalBundleItemRepeatChooseOrder { get; set; }
	public uint OptionalTaskRewardID { get; }
	public bool NeedPlayPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentMergeAnim { get; }
	public bool CanPlayWeaponSkinPermanentGrowAnim { get; }
	public bool HasRepurchaseBtnClick { get; }

	// Methods

	// RVA: 0x168B2B0 Offset: 0x168B2B0 VA: 0x168B2B0
	public uint get_OptionalBundleItemRepeatChooseOrder() { }

	// RVA: 0x168B308 Offset: 0x168B308 VA: 0x168B308
	public void set_OptionalBundleItemRepeatChooseOrder(uint value) { }

	// RVA: 0x168B368 Offset: 0x168B368 VA: 0x168B368
	public uint get_OptionalTaskRewardID() { }

	// RVA: 0x168B3C0 Offset: 0x168B3C0 VA: 0x168B3C0
	public bool get_NeedPlayPermanentMergeAnim() { }

	// RVA: 0x168B418 Offset: 0x168B418 VA: 0x168B418
	public bool get_CanPlayWeaponSkinPermanentMergeAnim() { }

	// RVA: 0x168B470 Offset: 0x168B470 VA: 0x168B470
	public bool get_CanPlayWeaponSkinPermanentGrowAnim() { }

	// RVA: 0x168B4C8 Offset: 0x168B4C8 VA: 0x168B4C8
	public bool get_HasRepurchaseBtnClick() { }

	// RVA: 0x168B520 Offset: 0x168B520 VA: 0x168B520
	public void SetGachaDrawType(UIModelGacha.GachaDrawType drawType) { }

	// RVA: 0x168B580 Offset: 0x168B580 VA: 0x168B580
	public static ResourceID GetResourceID() { }

	// RVA: 0x168B62C Offset: 0x168B62C VA: 0x168B62C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x168C2B4 Offset: 0x168C2B4 VA: 0x168C2B4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x168C310 Offset: 0x168C310 VA: 0x168C310 Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x168C3F4 Offset: 0x168C3F4 VA: 0x168C3F4 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x168C4D8 Offset: 0x168C4D8 VA: 0x168C4D8 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x168C55C Offset: 0x168C55C VA: 0x168C55C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x168C718 Offset: 0x168C718 VA: 0x168C718
	public void SetRewardsData(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo, bool isLastWnd = true) { }

	// RVA: 0x168CD8C Offset: 0x168CD8C VA: 0x168CD8C
	public void SetOptionalRewardData(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x168D268 Offset: 0x168D268 VA: 0x168D268
	public void SetLadderRankData(ELadderRankUpMatchType rankType, string rankName, ResourceID iconRes, uint rank, bool hasFirstRankReward) { }

	// RVA: 0x168D2FC Offset: 0x168D2FC VA: 0x168D2FC
	public void SetUnlockMatchRewardData() { }

	// RVA: 0x168D350 Offset: 0x168D350 VA: 0x168D350
	public void ShowView() { }

	// RVA: 0x168D3A8 Offset: 0x168D3A8 VA: 0x168D3A8
	public void ShowViewNoLimit() { }

	// RVA: 0x168D7C0 Offset: 0x168D7C0 VA: 0x168D7C0
	public void ShowHippoCrisisPurchaseView(List<HippoCrisisStoreItemData> itemList) { }

	[IDTag(0)]
	// RVA: 0x168E328 Offset: 0x168E328 VA: 0x168E328
	private void OnHippoCrisisPreStartPurchaseFastEquipFinished(UiHippoCrisisInventoryDragToOtherareaSuccessContext ctx) { }

	[IDTag(1)]
	// RVA: 0x168E4D0 Offset: 0x168E4D0 VA: 0x168E4D0
	private void OnHippoCrisisPreStartPurchaseFastEquipFinished(UiHippoCrisisInventoryItemSplitContext ctx) { }

	// RVA: 0x168E564 Offset: 0x168E564 VA: 0x168E564
	public void SetRewardContainerPosAndActive(Nullable<float> x, Nullable<float> y, bool active) { }

	// RVA: 0x168E7C0 Offset: 0x168E7C0 VA: 0x168E7C0
	public void SetRewardContainerActive(bool active) { }

	// RVA: 0x168E878 Offset: 0x168E878 VA: 0x168E878
	public void SetWndTitle(string key) { }

	// RVA: 0x168E94C Offset: 0x168E94C VA: 0x168E94C
	public void SetTransferHint(string content) { }

	// RVA: 0x168EA4C Offset: 0x168EA4C VA: 0x168EA4C
	public void SelectWndStyle(UICommonRewardWndController.WndStyleEnum style, object userData) { }

	// RVA: 0x168F0CC Offset: 0x168F0CC VA: 0x168F0CC
	private void PlayRewardWndAnim() { }

	// RVA: 0x168F134 Offset: 0x168F134 VA: 0x168F134
	public void SetRewardFeatureCfgParamByERewardFeatureType(RewardWndCfg cfg) { }

	// RVA: 0x168F254 Offset: 0x168F254 VA: 0x168F254
	public void EnableShowFeature(bool enableShowFeature) { }

	// RVA: 0x168F2B4 Offset: 0x168F2B4 VA: 0x168F2B4
	public void EnableShowIntervalAnim(bool enableShowOneByOneAnim = false) { }

	[IDTag(1)]
	// RVA: 0x168F318 Offset: 0x168F318 VA: 0x168F318
	public void SetFeatureRewardsParams(RewardWndCfg cfg) { }

	[IDTag(0)]
	// RVA: 0x168F628 Offset: 0x168F628 VA: 0x168F628
	public void SetFeatureRewardsParams(bool enableShowFeature, bool forceShowRewardFeaure = false, bool isShowAll = false, bool enableShowAnim = false, bool isBigPrice = false) { }

	[IDTag(1)]
	// RVA: 0x168F814 Offset: 0x168F814 VA: 0x168F814
	public void EnableBuyAgain(UICommonRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, uint price, string strBtnName, UICommonRewardWndController.PurchaseDelegate purchase, bool primeGemsAware = false) { }

	[IDTag(0)]
	// RVA: 0x168FDAC Offset: 0x168FDAC VA: 0x168FDAC
	public void EnableBuyAgain(UICommonRewardWndController.RepurchaseCurrencyType type, ResourceID couponResId, string currencyIcon, uint couponCnt, uint price, string strBtnName, UICommonRewardWndController.PurchaseDelegate purchase, bool primeGemsAware = false) { }

	// RVA: 0x168FF8C Offset: 0x168FF8C VA: 0x168FF8C
	public bool IsThisWeaponSkinCanbeMerged(uint itemId, int souceType) { }

	// RVA: 0x168C7FC Offset: 0x168C7FC VA: 0x168C7FC
	private void InitRewardsNoLimit(List<CommonRewardItemInfo> infoList, CommonRewardItemInfo extraRewardInfo, CommonRewardItemInfo freeRewardInfo) { }

	// RVA: 0x169004C Offset: 0x169004C VA: 0x169004C
	private bool CheckNeedToPlayMergeAnim() { }

	// RVA: 0x16916A0 Offset: 0x16916A0 VA: 0x16916A0
	private bool ShouldMergeExtraIntoRewardGrid() { }

	// RVA: 0x1691740 Offset: 0x1691740 VA: 0x1691740
	private int GetRewardGridDisplayCount() { }

	// RVA: 0x169185C Offset: 0x169185C VA: 0x169185C
	private CommonRewardItemInfo GetRewardGridItem(int index) { }

	// RVA: 0x1691928 Offset: 0x1691928 VA: 0x1691928
	public void RegisterNormalRewardItem(int dataIndex, UIGachaNB2RewardWndItemController ctrl) { }

	// RVA: 0x1691BA0 Offset: 0x1691BA0 VA: 0x1691BA0
	public void RegisterSmallRewardItem(int dataIndex, UIGachaNB2RewardWndSmallItemController ctrl) { }

	// RVA: 0x1691E1C Offset: 0x1691E1C VA: 0x1691E1C
	private UIGachaNB2RewardWndItemController GetNormalRewardItem(int index) { }

	// RVA: 0x1691EEC Offset: 0x1691EEC VA: 0x1691EEC
	private UIGachaNB2RewardWndSmallItemController GetSmallRewardItem(int index) { }

	// RVA: 0x1691FBC Offset: 0x1691FBC VA: 0x1691FBC
	private void SetRewardItemEquipped(int index, bool equipped) { }

	// RVA: 0x1692160 Offset: 0x1692160 VA: 0x1692160
	private void FillRewardGrid() { }

	// RVA: 0x16925A0 Offset: 0x16925A0 VA: 0x16925A0
	private void ProcessExtraReward() { }

	// RVA: 0x1692DE0 Offset: 0x1692DE0 VA: 0x1692DE0
	public void InitOptionalTaskRewards(List<CommonRewardItemInfo> infoList) { }

	// RVA: 0x168CE48 Offset: 0x168CE48 VA: 0x168CE48
	private void InitOptionalRewards(List<CommonRewardItemInfo> infoList, List<OptionalBundleShowData> optionalBundleShowDataList) { }

	// RVA: 0x1693004 Offset: 0x1693004 VA: 0x1693004
	public OptionalBundleShowData GetOptionalShowData(uint order) { }

	// RVA: 0x16930C0 Offset: 0x16930C0 VA: 0x16930C0
	public bool HasOptionalTaskActivityReward(uint itemID, out uint activityId) { }

	// RVA: 0x1693180 Offset: 0x1693180 VA: 0x1693180
	public void OnOptionalTaskRewardSelected(uint itemID, uint activityId) { }

	// RVA: 0x16932F0 Offset: 0x16932F0 VA: 0x16932F0
	public ICollection<uint> RefreshOptionalViewsNew() { }

	// RVA: 0x16947EC Offset: 0x16947EC VA: 0x16947EC
	private void SetExchangeTokenReturnLabel(int totalNeedOpenBundleItemNum, uint returnItemNum, string result) { }

	// RVA: 0x1693AF4 Offset: 0x1693AF4 VA: 0x1693AF4
	private void SetOptionalBundleOwnedItemReturnData(OptionalBundleShowData data, ref uint ownedItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic) { }

	// RVA: 0x1693D04 Offset: 0x1693D04 VA: 0x1693D04
	private void SetOptionalBundleUniqueItemReturnData(OptionalBundleShowData data, ref uint noReturnDataItemNum, ref uint uniqueItemNum, ref uint returnCoin, ref uint returnDiamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x1694E94 Offset: 0x1694E94 VA: 0x1694E94
	public void RefreshAllOptionalToggle() { }

	// RVA: 0x1695198 Offset: 0x1695198 VA: 0x1695198
	public void RefreshAllOptionalTaskToggle() { }

	// RVA: 0x1694A74 Offset: 0x1694A74 VA: 0x1694A74
	private void CalOneItemReturnToken(OptionalBundleShowData data, out uint coin, out uint diamond, Dictionary<uint, uint> tokenDic, uint addCnt = 1) { }

	// RVA: 0x1693EF8 Offset: 0x1693EF8 VA: 0x1693EF8
	private void GetReturnTokenAsStringAndPreSetLabelSymbol(UILabel label, uint coin, uint diamond, Dictionary<uint, uint> tokenDic, uint multiple, int totalNeedChangeNum, uint returnItemNum) { }

	// RVA: 0x168D57C Offset: 0x168D57C VA: 0x168D57C
	private void AdjustWindowVFX() { }

	// RVA: 0x168D528 Offset: 0x168D528 VA: 0x168D528
	private void AdjustBGViewWithNoLimit() { }

	// RVA: 0x168F508 Offset: 0x168F508 VA: 0x168F508
	public void SetForceShowRewardFeaure(bool flag) { }

	// RVA: 0x168F568 Offset: 0x168F568 VA: 0x168F568
	public void SetShowAll(bool flag) { }

	// RVA: 0x168F5C8 Offset: 0x168F5C8 VA: 0x168F5C8
	public void SetBigPrice(bool flag) { }

	// RVA: 0x1690D5C Offset: 0x1690D5C VA: 0x1690D5C
	private void CheckOnlyHasOneEmoteAndCantEquipInSelectedItem() { }

	// RVA: 0x16951EC Offset: 0x16951EC VA: 0x16951EC
	private bool IsEmote(CommonRewardItemInfo info) { }

	// RVA: 0x168D5D0 Offset: 0x168D5D0 VA: 0x168D5D0
	private void ShowRewardsViewNoLimit() { }

	// RVA: 0x1695468 Offset: 0x1695468 VA: 0x1695468
	private void ShowGachaLucky() { }

	// RVA: 0x16902F8 Offset: 0x16902F8 VA: 0x16902F8
	public void MergeWeaponSkinItemInfo() { }

	// RVA: 0x1695660 Offset: 0x1695660 VA: 0x1695660
	public void OnPetToggle(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x16956E8 Offset: 0x16956E8 VA: 0x16956E8
	private void OnPetToggleWithNoLimit(uint petId = 0, bool isSkin = false, uint petSkinId = 0) { }

	// RVA: 0x1695B8C Offset: 0x1695B8C VA: 0x1695B8C
	public void OnAvatarToggle(uint selectid = 0) { }

	// RVA: 0x1695BF0 Offset: 0x1695BF0 VA: 0x1695BF0
	public void OnAvatarToggleWithNoLimit(uint selectid = 0) { }

	// RVA: 0x1695F04 Offset: 0x1695F04 VA: 0x1695F04
	private bool CheckFeatureCanShowNoLimit(CommonRewardItemInfo info) { }

	// RVA: 0x1695F94 Offset: 0x1695F94 VA: 0x1695F94
	private void ShowRewardFeatureViewNew() { }

	// RVA: 0x1696E78 Offset: 0x1696E78 VA: 0x1696E78
	private bool ShowRewardFeatureWithInterval(int i, Action afterFeatureClose) { }

	// RVA: 0x16973F4 Offset: 0x16973F4 VA: 0x16973F4
	public void PlayEasyListIntervalDone() { }

	// RVA: 0x1695278 Offset: 0x1695278 VA: 0x1695278
	private void ShowRewardsAtFirst(bool needProcessExtraAward = false) { }

	// RVA: 0x16976A8 Offset: 0x16976A8 VA: 0x16976A8
	private void ShowRewardsViewAtFirst(bool needProcessExtraAward = false) { }

	[IteratorStateMachine]
	// RVA: 0x1699088 Offset: 0x1699088 VA: 0x1699088
	private IEnumerator DelayShowRewardFeatureViewNew() { }

	// RVA: 0x16987B0 Offset: 0x16987B0 VA: 0x16987B0
	private void ShowFreeRewardView() { }

	// RVA: 0x1698444 Offset: 0x1698444 VA: 0x1698444
	private void ShowTitleView() { }

	// RVA: 0x16978E0 Offset: 0x16978E0 VA: 0x16978E0
	private void ShowGuaranteedDrop() { }

	// RVA: 0x1697DD4 Offset: 0x1697DD4 VA: 0x1697DD4
	private void ShowGachaTipsView() { }

	// RVA: 0x168D94C Offset: 0x168D94C VA: 0x168D94C
	private void ShowBtnsView() { }

	// RVA: 0x1699388 Offset: 0x1699388 VA: 0x1699388
	private bool ShowGachaTokenGroupView() { }

	// RVA: 0x169A098 Offset: 0x169A098 VA: 0x169A098
	private bool ShowExchangeTokenGroupView() { }

	// RVA: 0x169A7B8 Offset: 0x169A7B8 VA: 0x169A7B8
	private void ConfigExchangeBtn() { }

	// RVA: 0x169A61C Offset: 0x169A61C VA: 0x169A61C
	private void SortVoucherList() { }

	// RVA: 0x1699AD8 Offset: 0x1699AD8 VA: 0x1699AD8
	private void InitVoucherView() { }

	// RVA: 0x1699F9C Offset: 0x1699F9C VA: 0x1699F9C
	private void StartVoucherCarousel() { }

	// RVA: 0x169AA08 Offset: 0x169AA08 VA: 0x169AA08 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x169AA60 Offset: 0x169AA60 VA: 0x169AA60
	private void ShowTokenGuide() { }

	// RVA: 0x169ADD4 Offset: 0x169ADD4 VA: 0x169ADD4
	private void OnTokenGuideFinish() { }

	// RVA: 0x169B020 Offset: 0x169B020 VA: 0x169B020
	private void VoucherCarousel(string data) { }

	// RVA: 0x1696664 Offset: 0x1696664 VA: 0x1696664
	private void ShowRightBottomView() { }

	// RVA: 0x1697448 Offset: 0x1697448 VA: 0x1697448
	private bool ShowAutoOpenBoxBundleVFX() { }

	// RVA: 0x1698804 Offset: 0x1698804 VA: 0x1698804
	private void ShowOptionalBundleView() { }

	// RVA: 0x168C5C0 Offset: 0x168C5C0 VA: 0x168C5C0
	private void ShowShareButtonView() { }

	// RVA: 0x168D858 Offset: 0x168D858 VA: 0x168D858
	private void SetCommonWndVisble(bool flag) { }

	// RVA: 0x1698BA4 Offset: 0x1698BA4 VA: 0x1698BA4
	private void SetHideRefreshEasylistFlag(bool isPlayInterval = false) { }

	// RVA: 0x1698A00 Offset: 0x1698A00 VA: 0x1698A00
	private void CheckAndShowPermanentAnim() { }

	// RVA: 0x169BBA4 Offset: 0x169BBA4 VA: 0x169BBA4
	private void ShowPermanentMerge() { }

	// RVA: 0x169BE44 Offset: 0x169BE44 VA: 0x169BE44
	private void AfterPermanentMerged() { }

	// RVA: 0x169BD0C Offset: 0x169BD0C VA: 0x169BD0C
	private void ShowPermanentGrow() { }

	// RVA: 0x169BFB8 Offset: 0x169BFB8 VA: 0x169BFB8
	private void StartPermanentStep2() { }

	// RVA: 0x169C144 Offset: 0x169C144 VA: 0x169C144
	private void StartPermanentStep3() { }

	// RVA: 0x169C254 Offset: 0x169C254 VA: 0x169C254
	private void StartPermanentStep4() { }

	// RVA: 0x169C844 Offset: 0x169C844 VA: 0x169C844
	private void StartPermanentStep5(List<CommonRewardItemInfo> showCongratulationsList, bool skipAnim = true) { }

	// RVA: 0x1698A98 Offset: 0x1698A98 VA: 0x1698A98
	private void CheckPermanentFull() { }

	// RVA: 0x169CD84 Offset: 0x169CD84 VA: 0x169CD84
	public void RefreshCurrencyCountDown(DateTime time) { }

	// RVA: 0x168F990 Offset: 0x168F990 VA: 0x168F990
	private void RefreshBuyAgainBtnView(ResourceID couponResId) { }

	// RVA: 0x169CF38 Offset: 0x169CF38 VA: 0x169CF38
	private bool UsePrimeGemsRepurchase() { }

	// RVA: 0x169D058 Offset: 0x169D058 VA: 0x169D058
	private void RefreshPrimeGemsDiamondRepurchase() { }

	// RVA: 0x169D194 Offset: 0x169D194 VA: 0x169D194
	private void RefreshPrimeGemsMixedRepurchase(ResourceID couponResId) { }

	// RVA: 0x169D3C4 Offset: 0x169D3C4 VA: 0x169D3C4
	private void SplitGemCost(uint gemCost, out int primeGemsUsed, out int diamondUsed) { }

	// RVA: 0x169D358 Offset: 0x169D358 VA: 0x169D358
	private int GetUsablePrimeGems() { }

	// RVA: 0x169D4A0 Offset: 0x169D4A0 VA: 0x169D4A0
	private void OnBannerEquipResult(UiCollectionBannerUpdateContext ctx) { }

	// RVA: 0x169D528 Offset: 0x169D528 VA: 0x169D528
	private void BannerEquipWithNoLimit(uint itemID, bool data0, bool data2) { }

	// RVA: 0x169DA2C Offset: 0x169DA2C VA: 0x169DA2C
	private void OnHeadPicEquipResult(UiCollectionHeadpicUpdateContext ctx) { }

	// RVA: 0x169DB00 Offset: 0x169DB00 VA: 0x169DB00
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x169DC24 Offset: 0x169DC24 VA: 0x169DC24
	private void CommonEquipWithNoLimit(List<uint> idList, bool data0, bool data2) { }

	// RVA: 0x169E090 Offset: 0x169E090 VA: 0x169E090
	public void RemoveWeaponSkinsInNewItemCache(IEnumerable<uint> Ids) { }

	// RVA: 0x169E480 Offset: 0x169E480 VA: 0x169E480
	private void OnEmoteEquipResult(UiCollectionEmoteUpdateContext data) { }

	// RVA: 0x169E508 Offset: 0x169E508 VA: 0x169E508
	private void EmoteEquipWithNoLimit(uint emoteId, bool data0, bool data2) { }

	// RVA: 0x169E7C0 Offset: 0x169E7C0 VA: 0x169E7C0
	private void OnClothEquipResult(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x169E91C Offset: 0x169E91C VA: 0x169E91C
	private void OnAvatarEquipResult(UiAvatarUpdateContext ctx) { }

	// RVA: 0x169D884 Offset: 0x169D884 VA: 0x169D884
	public void OnEquipSuccess(bool isTipShow = true, int selectCount = 0) { }

	// RVA: 0x169D928 Offset: 0x169D928 VA: 0x169D928
	public void OnEquipFail() { }

	// RVA: 0x169EDF4 Offset: 0x169EDF4 VA: 0x169EDF4
	private void ShowResult(bool isTipShow = true) { }

	// RVA: 0x168E3BC Offset: 0x168E3BC VA: 0x168E3BC
	private void AutoClose() { }

	// RVA: 0x169EFEC Offset: 0x169EFEC VA: 0x169EFEC
	private void OnClose() { }

	// RVA: 0x169AF0C Offset: 0x169AF0C VA: 0x169AF0C
	private void OnOKBtnClick() { }

	// RVA: 0x169F048 Offset: 0x169F048 VA: 0x169F048
	private bool IsOKBtnFastEquipChecked() { }

	// RVA: 0x169F1F4 Offset: 0x169F1F4 VA: 0x169F1F4
	private void OnOKBtnFastEquipChanged() { }

	// RVA: 0x169F8C0 Offset: 0x169F8C0 VA: 0x169F8C0
	private void OnOpenBtnClick() { }

	// RVA: 0x169FC50 Offset: 0x169FC50 VA: 0x169FC50
	private void OnChooseBtnClick() { }

	// RVA: 0x169FCE0 Offset: 0x169FCE0 VA: 0x169FCE0 Slot: 72
	public override void EnterByReturn() { }

	// RVA: 0x169EADC Offset: 0x169EADC VA: 0x169EADC
	private void UpdateAvatarClothData(uint itemID) { }

	// RVA: 0x169FDA4 Offset: 0x169FDA4 VA: 0x169FDA4
	public void OnToggleSelected() { }

	// RVA: 0x169F5E0 Offset: 0x169F5E0 VA: 0x169F5E0
	public void RefreshCurrentItemToggleState() { }

	// RVA: 0x169F194 Offset: 0x169F194 VA: 0x169F194
	private void OnFastEquipClick() { }

	// RVA: 0x16A0134 Offset: 0x16A0134 VA: 0x16A0134
	private void FastEquipWithNoLimit() { }

	// RVA: 0x16A33C0 Offset: 0x16A33C0 VA: 0x16A33C0
	private bool CheckItemABReady(CSSharedItemData itemData) { }

	// RVA: 0x16A3498 Offset: 0x16A3498 VA: 0x16A3498
	private void OnRepurchaseBtnClick() { }

	// RVA: 0x16A3518 Offset: 0x16A3518 VA: 0x16A3518
	private void OnSkipMaskClick() { }

	// RVA: 0x16A356C Offset: 0x16A356C VA: 0x16A356C
	private void OnSkipPermanentMergeMaskClick() { }

	// RVA: 0x16A364C Offset: 0x16A364C VA: 0x16A364C
	public void OnShareBtnClick() { }

	// RVA: 0x16A38AC Offset: 0x16A38AC VA: 0x16A38AC
	private void OnGoToExchangeClick() { }

	// RVA: 0x169F950 Offset: 0x169F950 VA: 0x169F950
	private void DefOpenAction() { }

	// RVA: 0x16A3A10 Offset: 0x16A3A10 VA: 0x16A3A10
	public void AutoOpenOptionalBundle() { }

	// RVA: 0x16A3C30 Offset: 0x16A3C30 VA: 0x16A3C30
	public void SetUseNewItem() { }

	// RVA: 0x168EF28 Offset: 0x168EF28 VA: 0x168EF28
	private void CreateWndStyle(object userData) { }

	// RVA: 0x16A3C8C Offset: 0x16A3C8C VA: 0x16A3C8C
	public void OnLastWndOpen() { }

	// RVA: 0x16A3D00 Offset: 0x16A3D00 VA: 0x16A3D00
	public bool HideToggle() { }

	// RVA: 0x16A3D90 Offset: 0x16A3D90 VA: 0x16A3D90 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x16A3E84 Offset: 0x16A3E84 VA: 0x16A3E84
	private void CheckItemExceedMaxNum() { }

	// RVA: 0x16A4310 Offset: 0x16A4310 VA: 0x16A4310 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16A48D4 Offset: 0x16A48D4 VA: 0x16A48D4
	public bool HasAvatar() { }

	// RVA: 0x16904CC Offset: 0x16904CC VA: 0x16904CC
	private void SetFeatureData(CommonRewardItemInfo info, int index) { }

	// RVA: 0x16906E8 Offset: 0x16906E8 VA: 0x16906E8
	private void SetBundleData(CommonRewardItemInfo info) { }

	// RVA: 0x1690C70 Offset: 0x1690C70 VA: 0x1690C70
	private void SetBoxData() { }

	// RVA: 0x1690A08 Offset: 0x1690A08 VA: 0x1690A08
	private void SetRewardToggleInfo(CommonRewardItemInfo info, CommonRewardNoLimitData noLimitData, HashSet<uint> toggledWeaponIDs) { }

	// RVA: 0x1690368 Offset: 0x1690368 VA: 0x1690368
	private void SetIsReward(CommonRewardItemInfo info) { }

	// RVA: 0x16903E8 Offset: 0x16903E8 VA: 0x16903E8
	private void SetBooyahPassExp(CommonRewardItemInfo info, ref uint bpExpIncre) { }

	// RVA: 0x16910C8 Offset: 0x16910C8 VA: 0x16910C8
	private void SetClothToggleInfo(CommonRewardItemInfo info) { }

	// RVA: 0x1691328 Offset: 0x1691328 VA: 0x1691328
	private void SetPetSkinToggleInfo(CommonRewardItemInfo info) { }

	// RVA: 0x16A492C Offset: 0x16A492C VA: 0x16A492C
	private bool IsItemCanEquip(CommonRewardItemInfo info) { }

	// RVA: 0x169D7E0 Offset: 0x169D7E0 VA: 0x169D7E0
	private List<uint> GetSelectedItemIDList() { }

	// RVA: 0x16A4A60 Offset: 0x16A4A60 VA: 0x16A4A60
	public bool ShowTween() { }

	// RVA: 0x16A4AB8 Offset: 0x16A4AB8 VA: 0x16A4AB8
	public UICommonRewardWndController.WndStyleEnum GetWndStyle() { }

	// RVA: 0x16A4B10 Offset: 0x16A4B10 VA: 0x16A4B10
	public bool UseNewItem() { }

	// RVA: 0x16A4B68 Offset: 0x16A4B68 VA: 0x16A4B68
	public bool IsOptionalTaskReward() { }

	// RVA: 0x1698B44 Offset: 0x1698B44 VA: 0x1698B44
	public bool PlayInterval() { }

	// RVA: 0x16A4BC0 Offset: 0x16A4BC0 VA: 0x16A4BC0
	public bool IsCurIndexInNoLimitDataDict(int index, out CommonRewardNoLimitData noLimitData) { }

	// RVA: 0x16A4C8C Offset: 0x16A4C8C VA: 0x16A4C8C
	private void SetCityHeroIntervalExtraInfo() { }

	// RVA: 0x16A4CE0 Offset: 0x16A4CE0 VA: 0x16A4CE0
	private void SetIntervalExtraInfo() { }

	// RVA: 0x1693A40 Offset: 0x1693A40 VA: 0x1693A40
	public bool IsSelectAllOptionalBundleItem() { }

	// RVA: 0x1692F20 Offset: 0x1692F20 VA: 0x1692F20
	private bool CanOnlyObtainOnce(OptionalBundleShowData data) { }

	// RVA: 0x16A4D34 Offset: 0x16A4D34 VA: 0x16A4D34
	public EOptionalBundleViewsType GetOptionalBundleViewsType() { }

	// RVA: 0x169BA10 Offset: 0x169BA10 VA: 0x169BA10
	public void SetOpenOptionalBundleRequestList(ICollection<uint> filterList) { }

	// RVA: 0x16A4D8C Offset: 0x16A4D8C VA: 0x16A4D8C
	private bool CheckRewardListIsAllQuickMessage() { }

	// RVA: 0x16991D0 Offset: 0x16991D0 VA: 0x16991D0
	private bool CheckRewardListContainQuickMessage() { }

	// RVA: 0x169B500 Offset: 0x169B500 VA: 0x169B500
	private bool ShowTokenTowerProgress() { }

	// RVA: 0x16A4F6C Offset: 0x16A4F6C VA: 0x16A4F6C
	public List<CommonRewardItemInfo> GetRewardList() { }

	// RVA: 0x169B618 Offset: 0x169B618 VA: 0x169B618
	private bool ShowVirtualBrandCollectionValue() { }

	// RVA: 0x16A4FC4 Offset: 0x16A4FC4 VA: 0x16A4FC4 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x16A502C Offset: 0x16A502C VA: 0x16A502C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x16A5154 Offset: 0x16A5154 VA: 0x16A5154
	private UITable2.IUITable2Item CreateNB2TabelItem() { }

	// RVA: 0x16A52D8 Offset: 0x16A52D8 VA: 0x16A52D8
	private UITable2.IUITable2Item CreateNB2SmallTabelItem() { }

	// RVA: 0x168C178 Offset: 0x168C178 VA: 0x168C178
	private void InitTableScrollView() { }

	// RVA: 0x1698D2C Offset: 0x1698D2C VA: 0x1698D2C
	private void FillRewardTableScrollView() { }

	// RVA: 0x16A55FC Offset: 0x16A55FC VA: 0x16A55FC
	private void SetRewardTableScrollEnabled(bool enabled) { }

	// RVA: 0x1692AC4 Offset: 0x1692AC4 VA: 0x1692AC4
	private void AlignRewardTableWithExtraItem() { }

	// RVA: 0x16A545C Offset: 0x16A545C VA: 0x16A545C
	private void AlignSingleGachaRewardItemToCenter() { }

	// RVA: 0x16A57F4 Offset: 0x16A57F4 VA: 0x16A57F4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x16A5940 Offset: 0x16A5940 VA: 0x16A5940
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x16A5E2C Offset: 0x16A5E2C VA: 0x16A5E2C
	private void <ShowViewNoLimit>b__174_0() { }

	// RVA: 0x16A5E30 Offset: 0x16A5E30 VA: 0x16A5E30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16A5E38 Offset: 0x16A5E38 VA: 0x16A5E38
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x16A5E40 Offset: 0x16A5E40 VA: 0x16A5E40
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x16A5E48 Offset: 0x16A5E48 VA: 0x16A5E48
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x16A5E50 Offset: 0x16A5E50 VA: 0x16A5E50
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x16A5E58 Offset: 0x16A5E58 VA: 0x16A5E58
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x16A5E60 Offset: 0x16A5E60 VA: 0x16A5E60
	public bool <>iFixBaseProxy_IgnoreEsc() { }

	// RVA: 0x16A5E68 Offset: 0x16A5E68 VA: 0x16A5E68
	public void <>iFixBaseProxy_EnterByReturn() { }

	// RVA: 0x16A5E70 Offset: 0x16A5E70 VA: 0x16A5E70
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x16A5E78 Offset: 0x16A5E78 VA: 0x16A5E78
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x16A5E80 Offset: 0x16A5E80 VA: 0x16A5E80
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass216_0 // TypeDefIndex: 14685
{

	// Fields
	public UILabel label; // 0x10
	public int symbolIdx; // 0x18
	public StringBuilder sb; // 0x20
	public UIGachaNB2RewardWndController <>4__this; // 0x28
	public int totalNeedChangeNum; // 0x30
	public uint returnItemNum; // 0x34

	// Methods

	// RVA: 0x16AD95C Offset: 0x16AD95C VA: 0x16AD95C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass216_1 // TypeDefIndex: 14686
{

	// Fields
	public KeyValuePair<uint, uint> kv; // 0x10
	public UIGachaNB2RewardWndController.<>c__DisplayClass216_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x16AD964 Offset: 0x16AD964 VA: 0x16AD964
	public void .ctor() { }

	// RVA: 0x16AD96C Offset: 0x16AD96C VA: 0x16AD96C
	internal void <GetReturnTokenAsStringAndPreSetLabelSymbol>b__0(bool downloadSuccess, string iconName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass232_0 // TypeDefIndex: 14687
{

	// Fields
	public UIGachaNB2RewardWndController <>4__this; // 0x10
	public CommonRewardItemInfo info; // 0x18

	// Methods

	// RVA: 0x16ADB90 Offset: 0x16ADB90 VA: 0x16ADB90
	public void .ctor() { }

	// RVA: 0x16ADB98 Offset: 0x16ADB98 VA: 0x16ADB98
	internal void <ShowRewardFeatureViewNew>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass233_0 // TypeDefIndex: 14688
{

	// Fields
	public Action afterFeatureClose; // 0x10
	public CommonRewardItemInfo info; // 0x18
	public UIGachaNB2RewardWndController <>4__this; // 0x20

	// Methods

	// RVA: 0x16ADE4C Offset: 0x16ADE4C VA: 0x16ADE4C
	public void .ctor() { }

	// RVA: 0x16ADE54 Offset: 0x16ADE54 VA: 0x16ADE54
	internal void <ShowRewardFeatureWithInterval>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass235_0 // TypeDefIndex: 14689
{

	// Fields
	public UIGachaNB2RewardWndController <>4__this; // 0x10
	public bool needProcessExtraAward; // 0x18

	// Methods

	// RVA: 0x16AE028 Offset: 0x16AE028 VA: 0x16AE028
	public void .ctor() { }

	// RVA: 0x16AE030 Offset: 0x16AE030 VA: 0x16AE030
	internal void <ShowRewardsAtFirst>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass240_0 // TypeDefIndex: 14690
{

	// Fields
	public UIGachaNB2RewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x16AE054 Offset: 0x16AE054 VA: 0x16AE054
	public void .ctor() { }

	// RVA: 0x16AE05C Offset: 0x16AE05C VA: 0x16AE05C
	internal void <ShowGuaranteedDrop>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass241_0 // TypeDefIndex: 14691
{

	// Fields
	public UIGachaNB2RewardWndController <>4__this; // 0x10
	public GachaLegendaryInfoData infoData; // 0x18

	// Methods

	// RVA: 0x16AE330 Offset: 0x16AE330 VA: 0x16AE330
	public void .ctor() { }

	// RVA: 0x16AE338 Offset: 0x16AE338 VA: 0x16AE338
	internal void <ShowGachaTipsView>b__0(bool downloadSuccess, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass266_0 // TypeDefIndex: 14692
{

	// Fields
	public UIGachaNB2RewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x16AE63C Offset: 0x16AE63C VA: 0x16AE63C
	public void .ctor() { }

	// RVA: 0x16AE644 Offset: 0x16AE644 VA: 0x16AE644
	internal void <StartPermanentStep4>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass267_0 // TypeDefIndex: 14693
{

	// Fields
	public UIGachaNB2RewardWndController <>4__this; // 0x10
	public List<CommonRewardItemInfo> showCongratulationsList; // 0x18

	// Methods

	// RVA: 0x16AE66C Offset: 0x16AE66C VA: 0x16AE66C
	public void .ctor() { }

	// RVA: 0x16AE674 Offset: 0x16AE674 VA: 0x16AE674
	internal void <StartPermanentStep5>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_0 // TypeDefIndex: 14694
{

	// Fields
	public CSSharedItemData itemData; // 0x10

	// Methods

	// RVA: 0x16AE69C Offset: 0x16AE69C VA: 0x16AE69C
	public void .ctor() { }

	// RVA: 0x16AE6A4 Offset: 0x16AE6A4 VA: 0x16AE6A4
	internal bool <FastEquipWithNoLimit>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass301_1 // TypeDefIndex: 14695
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x16AE6D4 Offset: 0x16AE6D4 VA: 0x16AE6D4
	public void .ctor() { }

	// RVA: 0x16AE6DC Offset: 0x16AE6DC VA: 0x16AE6DC
	internal bool <FastEquipWithNoLimit>b__1(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass325_0 // TypeDefIndex: 14696
{

	// Fields
	public PetSkinData skinData; // 0x10

	// Methods

	// RVA: 0x16AE70C Offset: 0x16AE70C VA: 0x16AE70C
	public void .ctor() { }

	// RVA: 0x16AE714 Offset: 0x16AE714 VA: 0x16AE714
	internal bool <SetPetSkinToggleInfo>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowRewardFeatureViewNew>d__237 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14697
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2RewardWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16AE744 Offset: 0x16AE744 VA: 0x16AE744
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16AE770 Offset: 0x16AE770 VA: 0x16AE770 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16AE774 Offset: 0x16AE774 VA: 0x16AE774 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16AE84C Offset: 0x16AE84C VA: 0x16AE84C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16AE854 Offset: 0x16AE854 VA: 0x16AE854 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16AE894 Offset: 0x16AE894 VA: 0x16AE894 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
