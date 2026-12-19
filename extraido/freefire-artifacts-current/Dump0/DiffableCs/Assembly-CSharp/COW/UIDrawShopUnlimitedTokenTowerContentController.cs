// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedTokenTowerContentController : UIDrawShopContentBaseController // TypeDefIndex: 20401
{

	// Fields
	private const int MIN_REWARD_COUNT = 3;
	private const int MAX_REWARD_COUNT = 5;
	private const int PROGRESS_WIDTH_3_ITEMS = 513;
	private const int PROGRESS_WIDTH_4_ITEMS = 513;
	private const int PROGRESS_WIDTH_5_ITEMS = 525;
	private static readonly int[] SPOT_X_POS_3_ITEMS; // 0x0
	private static readonly int[] SPOT_X_POS_4_ITEMS; // 0x8
	private static readonly int[] SPOT_X_POS_5_ITEMS; // 0x10
	private const float PROGRESS_ANIM_DURATION = 1;
	private const float ITEM_SHAKE_INTERVAL = 2;
	private const float FLYDURATION = 0.3;
	private const float TOKEN_BURST_DURATION = 0.3;
	private uint m_CachedCardPoolIndexForAnimation; // 0x170
	private UIModelDrawShop.EDrawShopDrawType m_CachedCardPoolTypeForAnimation; // 0x174
	protected UIDrawShopUnlimitedTokenTowerContentViewSetting m_contentViewSetting; // 0x178
	private uint m_ChestId; // 0x180
	private uint m_CurrentTokenProgress; // 0x184
	private bool m_UseCDNProgressBar; // 0x188
	private Coroutine m_ProgressCoroutine; // 0x190
	private uint m_CurrentSelectedPoolAwardIndex; // 0x198
	private bool m_IsAnimationPlaying; // 0x19C
	private UIModelDrawShop.EDrawShopTokenTowerType m_changeSkinType; // 0x1A0
	private const string DRAW_SHOP_TOWER_TOKEN_FLY_IN_END = "DrawShopTowerTokenFlyInFinish";
	private List<UIDrawShopUnlimitedTokenTowerProgressItemController> m_ProgressItemList; // 0x1A8
	private List<Transform> m_SpotPosTranList; // 0x1B0
	private List<Transform> m_SpotSpriteTranList; // 0x1B8
	private List<Transform> m_SpotSpriteBGTranList; // 0x1C0
	private List<Transform> m_SpotContainerList; // 0x1C8
	private List<UINetworkTexture> m_CDNSegmentList; // 0x1D0
	private List<UINetworkTexture> m_CDNSpotNodeList; // 0x1D8
	private bool m_UseCDNProgressMain; // 0x1E0
	private bool m_UseCDNProgressNode; // 0x1E1
	private uint m_CDNProgressMainGeneration; // 0x1E4
	private UIDrawShopUnlimitedTokenTowerCardPoolController m_CardPoolController; // 0x1E8
	protected UIDrawShopUnlimitedBuyBtnController m_BuyController; // 0x1F0
	private UIDrawShopUnlimitedELS_TT53PrivilegeController m_ELS_TT53PrivilegeController; // 0x1F8
	private UIModelDrawShop.DrawShopTowerContentData m_ContentData; // 0x200
	private Coroutine m_ShakeCoroutine; // 0x208
	private bool m_HasClaimableReward; // 0x210
	private GameObject m_ProgressVFX; // 0x218
	private Coroutine m_TokenVfxCoroutine; // 0x220
	private uint m_TokenCountBeforeDraw; // 0x228
	private int m_PendingTokenFlyCount; // 0x22C
	private bool m_ShouldPlayProgressAnimation; // 0x230
	private bool m_ShouldPlayCardPoolAnimAfterTokenFly; // 0x231
	private uint m_DisplayedTokenProgress; // 0x234
	private UICommonGuideController m_NoItemSelectedGuideCtrl; // 0x238
	private GameObject m_TitleVFXInstance; // 0x240
	private ResourceID m_TitleVFXResId; // 0x248
	private uint m_TitleVFXLoadTicket; // 0x24C
	private uint m_TitleVFXRequestVersion; // 0x250
	private bool m_TitleVFXLoadPending; // 0x254
	private GameObject m_EntranceVFXInstance; // 0x258
	private ResourceID m_EntranceVFXResId; // 0x260
	private GameObject m_EntranceBottomRightVFXInstance; // 0x268
	private ResourceID m_EntranceBottomRightVFXResId; // 0x270
	private GameObject m_EntranceTopRightVFXInstance; // 0x278
	private ResourceID m_EntranceTopRightVFXResId; // 0x280
	private readonly Dictionary<VFXCreateHelper, string> m_TokenFlyVFXOriginalResIds; // 0x288
	private Color m_OrigTimeIconColor; // 0x290
	private bool m_TimeIconColorCached; // 0x2A0
	private Color m_OrigCountdownColor; // 0x2A4
	private bool m_CountdownColorCached; // 0x2B4

	// Methods

	// RVA: 0x3062A00 Offset: 0x3062A00 VA: 0x3062A00
	public static ResourceID GetResourceID() { }

	// RVA: 0x305ED84 Offset: 0x305ED84 VA: 0x305ED84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3062AB4 Offset: 0x3062AB4 VA: 0x3062AB4
	private void InitCGReplayNodes() { }

	// RVA: 0x3064154 Offset: 0x3064154 VA: 0x3064154 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x305F4A8 Offset: 0x305F4A8 VA: 0x305F4A8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x305F584 Offset: 0x305F584 VA: 0x305F584 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3064780 Offset: 0x3064780 VA: 0x3064780
	private void InitCDNAndLocalizationKey() { }

	// RVA: 0x30647F0 Offset: 0x30647F0 VA: 0x30647F0
	private void RefreshTitle() { }

	// RVA: 0x30651C0 Offset: 0x30651C0 VA: 0x30651C0
	private void RefreshTitleVFX() { }

	// RVA: 0x30655D0 Offset: 0x30655D0 VA: 0x30655D0
	private void OnTitleVFXLoaded(uint requestVersion, ResourceID resID, bool succeeded, Object obj) { }

	// RVA: 0x306591C Offset: 0x306591C VA: 0x306591C
	private void OnTitleVFXInstantiated(uint requestVersion, ResourceID resID, GameObject instance) { }

	// RVA: 0x306458C Offset: 0x306458C VA: 0x306458C
	private void DestroyTitleVFX() { }

	// RVA: 0x3065C28 Offset: 0x3065C28 VA: 0x3065C28
	private void RefreshEntranceVFX() { }

	// RVA: 0x306604C Offset: 0x306604C VA: 0x306604C
	private void DestroyEntranceVFX() { }

	// RVA: 0x3066170 Offset: 0x3066170 VA: 0x3066170
	private void RefreshEntranceBottomRightVFX() { }

	// RVA: 0x3066594 Offset: 0x3066594 VA: 0x3066594
	private void DestroyEntranceBottomRightVFX() { }

	// RVA: 0x30666B8 Offset: 0x30666B8 VA: 0x30666B8
	private void RefreshEntranceTopRightVFX() { }

	// RVA: 0x3066ADC Offset: 0x3066ADC VA: 0x3066ADC
	private void DestroyEntranceTopRightVFX() { }

	// RVA: 0x3066C00 Offset: 0x3066C00 VA: 0x3066C00
	private void CreateAllEntranceVFX() { }

	// RVA: 0x3064718 Offset: 0x3064718 VA: 0x3064718
	private void DestroyAllEntranceVFX() { }

	// RVA: 0x3064A30 Offset: 0x3064A30 VA: 0x3064A30
	private void RefreshBG() { }

	// RVA: 0x3066C70 Offset: 0x3066C70 VA: 0x3066C70
	protected void RestoreBGVFX() { }

	// RVA: 0x3064BE4 Offset: 0x3064BE4 VA: 0x3064BE4
	private void RefreshChangeSkinCDN() { }

	// RVA: 0x3066EA8 Offset: 0x3066EA8 VA: 0x3066EA8
	private void RefreshGuaranteeBgCdn(DrawShopTowerChangeSkinDesc skinDesc) { }

	// RVA: 0x3064258 Offset: 0x3064258 VA: 0x3064258
	private void StopGuaranteeBgCdnDownload() { }

	// RVA: 0x3062D2C Offset: 0x3062D2C VA: 0x3062D2C
	private void InitModel() { }

	// RVA: 0x3063E40 Offset: 0x3063E40 VA: 0x3063E40
	private void RegisterEvents() { }

	// RVA: 0x3062D80 Offset: 0x3062D80 VA: 0x3062D80
	private void InitTransformLists() { }

	// RVA: 0x3067068 Offset: 0x3067068 VA: 0x3067068
	private void TryInitProgressItems() { }

	// RVA: 0x306438C Offset: 0x306438C VA: 0x306438C
	private void ClearProgressItems() { }

	// RVA: 0x3067378 Offset: 0x3067378 VA: 0x3067378
	public void SetViewData(uint chestId) { }

	// RVA: 0x30673E4 Offset: 0x30673E4 VA: 0x30673E4
	public void RefreshUI() { }

	// RVA: 0x30674FC Offset: 0x30674FC VA: 0x30674FC
	private void LoadContentData() { }

	// RVA: 0x306772C Offset: 0x306772C VA: 0x306772C
	private void RefreshELS_TT53PrivilegeBtn() { }

	// RVA: 0x3068E48 Offset: 0x3068E48 VA: 0x3068E48
	private void RefreshCardPool() { }

	// RVA: 0x3069184 Offset: 0x3069184 VA: 0x3069184
	private void UpdateCardPoolState() { }

	// RVA: 0x306925C Offset: 0x306925C VA: 0x306925C
	private void ClearCardPoolSelectedState() { }

	// RVA: 0x306932C Offset: 0x306932C VA: 0x306932C Slot: 116
	protected virtual void RefreshCardPoolAnimationDisplay(bool isSingle, uint index) { }

	// RVA: 0x3069424 Offset: 0x3069424 VA: 0x3069424
	private void RefreshCardPoolImmediateWithFlash(bool isSingle, uint index) { }

	// RVA: 0x306951C Offset: 0x306951C VA: 0x306951C Slot: 76
	public override void OnAnimationComplete() { }

	// RVA: 0x3069588 Offset: 0x3069588 VA: 0x3069588
	private void StopCardPoolAnimationDisplay() { }

	// RVA: 0x3069660 Offset: 0x3069660 VA: 0x3069660
	private void RefreshDrawResultImmediateWithFlash(UIModelDrawShop.EDrawShopDrawType drawType, uint index) { }

	// RVA: 0x3069CA0 Offset: 0x3069CA0 VA: 0x3069CA0 Slot: 110
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x3069D10 Offset: 0x3069D10 VA: 0x3069D10 Slot: 111
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x3069D80 Offset: 0x3069D80 VA: 0x3069D80 Slot: 112
	public override GameObject GetTimeContainsObject() { }

	// RVA: 0x3069DE8 Offset: 0x3069DE8 VA: 0x3069DE8 Slot: 113
	public override GameObject GetGuaranteedDropObject() { }

	// RVA: 0x3069E50 Offset: 0x3069E50 VA: 0x3069E50 Slot: 114
	public override GameObject GetBuyButtonObject() { }

	// RVA: 0x3069120 Offset: 0x3069120 VA: 0x3069120
	public void OnShowContent() { }

	// RVA: 0x3069F2C Offset: 0x3069F2C VA: 0x3069F2C
	public void OnHideContent() { }

	// RVA: 0x30675C0 Offset: 0x30675C0 VA: 0x30675C0
	private void RefreshTokenProgressBar() { }

	// RVA: 0x306A580 Offset: 0x306A580 VA: 0x306A580
	private void UpdateCDNProgressSkinFlags() { }

	// RVA: 0x306B8AC Offset: 0x306B8AC VA: 0x306B8AC
	private void SetSpotSpriteActive(int index, bool active) { }

	// RVA: 0x306B7C8 Offset: 0x306B7C8 VA: 0x306B7C8
	private void ApplyCDNProgressSkin(int rewardCount) { }

	// RVA: 0x306BB38 Offset: 0x306BB38 VA: 0x306BB38
	private void ApplyCDNProgressMain(DrawShopTowerChangeSkinDesc skinDesc, string language, int rewardCount) { }

	// RVA: 0x306BF9C Offset: 0x306BF9C VA: 0x306BF9C
	private void ApplyCDNProgressNodes(DrawShopTowerChangeSkinDesc skinDesc, string language, int rewardCount) { }

	// RVA: 0x306C384 Offset: 0x306C384 VA: 0x306C384
	private void RefreshTokenProgressVFX() { }

	// RVA: 0x3068800 Offset: 0x3068800 VA: 0x3068800
	private void RefreshTopRightVFX() { }

	// RVA: 0x3068A50 Offset: 0x3068A50 VA: 0x3068A50
	private void RefreshTokenFlyVFX() { }

	// RVA: 0x306C6BC Offset: 0x306C6BC VA: 0x306C6BC
	private void ApplyTokenFlyVFX(VFXCreateHelper helper, string configVFXName) { }

	// RVA: 0x306A078 Offset: 0x306A078 VA: 0x306A078
	private List<UIModelDrawShop.DrawShopTokenProgressShowData> GetTokenProgressShowDataList() { }

	// RVA: 0x306A6A8 Offset: 0x306A6A8 VA: 0x306A6A8
	private bool SetCDNProgressBarMain() { }

	// RVA: 0x306A87C Offset: 0x306A87C VA: 0x306A87C
	private void SetCDNProgressBarLayout(int rewardCount) { }

	// RVA: 0x306C9DC Offset: 0x306C9DC VA: 0x306C9DC
	private void SetCDNProgressBarLayoutSimple(int rewardCount) { }

	// RVA: 0x306ADFC Offset: 0x306ADFC VA: 0x306ADFC
	private void SetDefaultProgressBarLayout(int rewardCount) { }

	// RVA: 0x306C650 Offset: 0x306C650 VA: 0x306C650
	private int GetProgressBarWidth(int rewardCount) { }

	// RVA: 0x306CCA8 Offset: 0x306CCA8 VA: 0x306CCA8
	private int[] GetSpotXPositions(int rewardCount) { }

	// RVA: 0x306CDF8 Offset: 0x306CDF8 VA: 0x306CDF8
	private void SetDefaultProgressBarLayoutSimple(int rewardCount) { }

	// RVA: 0x306B33C Offset: 0x306B33C VA: 0x306B33C
	private void SetupProgressItems() { }

	// RVA: 0x306D040 Offset: 0x306D040 VA: 0x306D040
	private void RefreshProgressBarValue() { }

	// RVA: 0x30698B0 Offset: 0x30698B0 VA: 0x30698B0
	private void SetProgressBarValue(uint tokenProgress) { }

	[IteratorStateMachine]
	// RVA: 0x306D164 Offset: 0x306D164 VA: 0x306D164
	private IEnumerator PlayProgressAnimation(int startTokenCount, int endTokenCount) { }

	// RVA: 0x306D230 Offset: 0x306D230 VA: 0x306D230
	private int GetTierForTokenCount(uint tokenCount, List<UIModelDrawShop.DrawShopTokenProgressShowData> progressDataList) { }

	// RVA: 0x306D34C Offset: 0x306D34C VA: 0x306D34C
	private float GetProgressValueForTier(int tier, int totalTiers) { }

	// RVA: 0x305DDC4 Offset: 0x305DDC4 VA: 0x305DDC4 Slot: 58
	protected override void InitBuyButtons() { }

	// RVA: 0x306D4A4 Offset: 0x306D4A4 VA: 0x306D4A4
	public void TryInitELS_TT53PrivilegeBtn() { }

	// RVA: 0x306D500 Offset: 0x306D500 VA: 0x306D500 Slot: 94
	public override void RefreshBuyButtonState() { }

	// RVA: 0x3069034 Offset: 0x3069034 VA: 0x3069034
	private void RefreshBuyBtnState() { }

	// RVA: 0x306D5F8 Offset: 0x306D5F8 VA: 0x306D5F8 Slot: 59
	protected override void OnRefreshContentUI() { }

	// RVA: 0x306D694 Offset: 0x306D694 VA: 0x306D694 Slot: 60
	protected override UIWidget GetContentPreviewBorder() { }

	// RVA: 0x306D770 Offset: 0x306D770 VA: 0x306D770 Slot: 61
	protected override FrontendPreviewType GetContentPreviewType() { }

	// RVA: 0x306D7D0 Offset: 0x306D7D0 VA: 0x306D7D0 Slot: 62
	protected override UIDrawShopUnlimitedCardPoolController GetCardPoolController() { }

	// RVA: 0x3062994 Offset: 0x3062994 VA: 0x3062994 Slot: 82
	public override void ResetToDefaultPreview() { }

	// RVA: 0x305F68C Offset: 0x305F68C VA: 0x305F68C Slot: 69
	public override void OnContentShow() { }

	// RVA: 0x3060008 Offset: 0x3060008 VA: 0x3060008 Slot: 66
	public override void OnContentClose() { }

	// RVA: 0x3068C08 Offset: 0x3068C08 VA: 0x3068C08
	private void CheckClaimableRewards() { }

	// RVA: 0x306D884 Offset: 0x306D884 VA: 0x306D884
	private void StartShakeAnimationIfNeeded() { }

	// RVA: 0x306DA90 Offset: 0x306DA90 VA: 0x306DA90
	private void StopShakeAnimation() { }

	// RVA: 0x306DC60 Offset: 0x306DC60 VA: 0x306DC60
	private void OnClickBuyTokenBtn() { }

	// RVA: 0x306E0A4 Offset: 0x306E0A4 VA: 0x306E0A4
	private void OnClickTokenIconBtn() { }

	// RVA: 0x306E1C8 Offset: 0x306E1C8 VA: 0x306E1C8
	private void OnProgressItemClick(int index, DrawShopTowerRewardDesc rewardDesc) { }

	// RVA: 0x306E28C Offset: 0x306E28C VA: 0x306E28C
	private void ShowItemPreview(uint itemId) { }

	// RVA: 0x306E2F0 Offset: 0x306E2F0 VA: 0x306E2F0
	private void OnCardPoolItemSelected(UiDrawshopUnlimitedCardPoolItemSelectedContext ctx) { }

	[IDTag(0)]
	// RVA: 0x3061AEC Offset: 0x3061AEC VA: 0x3061AEC
	public void ShowPreview(uint itemID = 0) { }

	[IDTag(1)]
	// RVA: 0x306E42C Offset: 0x306E42C VA: 0x306E42C
	public void ShowPreview(BaseItemInfo itemInfo) { }

	// RVA: 0x306E5EC Offset: 0x306E5EC VA: 0x306E5EC
	private void OnTitleBtnClick() { }

	// RVA: 0x306E640 Offset: 0x306E640 VA: 0x306E640
	private void OnAnimEvtOccur(string param) { }

	// RVA: 0x306E704 Offset: 0x306E704 VA: 0x306E704
	private void StartTokenFly() { }

	// RVA: 0x306E84C Offset: 0x306E84C VA: 0x306E84C
	private void OnProgressBarClick() { }

	// RVA: 0x3067858 Offset: 0x3067858 VA: 0x3067858
	private void RefreshTokenInfo() { }

	// RVA: 0x3067E24 Offset: 0x3067E24 VA: 0x3067E24
	private void RefreshCountDownLabel() { }

	// RVA: 0x306E9C0 Offset: 0x306E9C0 VA: 0x306E9C0
	private void RefreshTimeTextColor() { }

	// RVA: 0x306EB1C Offset: 0x306EB1C VA: 0x306EB1C
	private void ApplyWidgetTextColor(UIWidget widget, string hexColor, ref Color originalColor, ref bool cached) { }

	// RVA: 0x306822C Offset: 0x306822C VA: 0x306822C
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x306DFB8 Offset: 0x306DFB8 VA: 0x306DFB8
	private uint GetTokenInCardPool() { }

	// RVA: 0x306ECE0 Offset: 0x306ECE0 VA: 0x306ECE0
	private ResourceID GetTokenIconRes() { }

	// RVA: 0x306EF14 Offset: 0x306EF14 VA: 0x306EF14
	private void SetGuaranteedDropText(UILabel label, uint guaranteedDrop, ResourceID resID) { }

	// RVA: 0x30685A8 Offset: 0x30685A8 VA: 0x30685A8
	private void RefreshBigAwardProgress() { }

	// RVA: 0x3068724 Offset: 0x3068724 VA: 0x3068724
	private void RefreshVFXState() { }

	// RVA: 0x30641B8 Offset: 0x30641B8 VA: 0x30641B8
	private void StopAllAnimations() { }

	// RVA: 0x306F304 Offset: 0x306F304 VA: 0x306F304
	private void PlayTokenFlyStartVFX() { }

	// RVA: 0x306F648 Offset: 0x306F648 VA: 0x306F648
	private void PlayNextTokenFly() { }

	[IteratorStateMachine]
	// RVA: 0x306E7A0 Offset: 0x306E7A0 VA: 0x306E7A0
	private IEnumerator TokenFlyInCoroutine() { }

	// RVA: 0x306F6D4 Offset: 0x306F6D4 VA: 0x306F6D4
	private void PlayProgressFillSound() { }

	// RVA: 0x306F540 Offset: 0x306F540 VA: 0x306F540
	private void PlayTokenFlaySound() { }

	// RVA: 0x306F728 Offset: 0x306F728 VA: 0x306F728
	private void PlayProgressCompleteSound() { }

	// RVA: 0x306D830 Offset: 0x306D830 VA: 0x306D830
	private void PlayClaimableSound() { }

	// RVA: 0x306F77C Offset: 0x306F77C VA: 0x306F77C
	private void PlayClaimSound() { }

	// RVA: 0x306F7D8 Offset: 0x306F7D8 VA: 0x306F7D8
	private void PlayRareRewardSound() { }

	// RVA: 0x306F82C Offset: 0x306F82C VA: 0x306F82C Slot: 87
	public override void OnDrawSuccess(object[] param) { }

	// RVA: 0x306F8B4 Offset: 0x306F8B4 VA: 0x306F8B4 Slot: 88
	public override void OnDrawFailed(object[] param) { }

	// RVA: 0x306F92C Offset: 0x306F92C VA: 0x306F92C Slot: 93
	public override void OnItemOwnershipStateChanged() { }

	// RVA: 0x3060680 Offset: 0x3060680 VA: 0x3060680 Slot: 73
	public override void OnSkipDrawAnimation() { }

	// RVA: 0x306FA2C Offset: 0x306FA2C VA: 0x306FA2C Slot: 103
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x306FAD4 Offset: 0x306FAD4 VA: 0x306FAD4 Slot: 104
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3060C98 Offset: 0x3060C98 VA: 0x3060C98 Slot: 105
	protected override void OnRewardWindowClosed(object[] param) { }

	// RVA: 0x3061DAC Offset: 0x3061DAC VA: 0x3061DAC
	public uint GetDefaultPreviewItemID() { }

	// RVA: 0x306FC48 Offset: 0x306FC48 VA: 0x306FC48
	private void OnNoItemSelected(uint drawShopId) { }

	// RVA: 0x306FCC0 Offset: 0x306FCC0 VA: 0x306FCC0
	private void ShowNoItemSelectedGuide() { }

	// RVA: 0x3069F94 Offset: 0x3069F94 VA: 0x3069F94
	private void CloseNoItemSelectedGuide() { }

	// RVA: 0x306FFA0 Offset: 0x306FFA0 VA: 0x306FFA0 Slot: 72
	public override void OnAnimEvent(string param) { }

	// RVA: 0x3070078 Offset: 0x3070078 VA: 0x3070078 Slot: 86
	protected override void TryShowContentGuide() { }

	// RVA: 0x30701A0 Offset: 0x30701A0 VA: 0x30701A0
	private void ShowTowerGuideStep1() { }

	// RVA: 0x3070560 Offset: 0x3070560 VA: 0x3070560
	private void ShowTowerGuideStep2() { }

	// RVA: 0x3070900 Offset: 0x3070900 VA: 0x3070900
	private void ShowTowerGuideStep3() { }

	// RVA: 0x3070CA0 Offset: 0x3070CA0 VA: 0x3070CA0
	private void ShowTowerGuideStep4() { }

	// RVA: 0x30628B0 Offset: 0x30628B0 VA: 0x30628B0 Slot: 83
	protected override uint[] GetCarouselModelIds() { }

	// RVA: 0x3071040 Offset: 0x3071040 VA: 0x3071040 Slot: 84
	protected override float GetCarouselInterval() { }

	// RVA: 0x30710CC Offset: 0x30710CC VA: 0x30710CC Slot: 85
	protected override void ShowCarouselPreview(uint itemId) { }

	// RVA: 0x305DB5C Offset: 0x305DB5C VA: 0x305DB5C
	public void .ctor() { }

	// RVA: 0x3071138 Offset: 0x3071138 VA: 0x3071138
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3071264 Offset: 0x3071264 VA: 0x3071264
	private void <RefreshTitle>b__54_0() { }

	[CompilerGenerated]
	// RVA: 0x307129C Offset: 0x307129C VA: 0x307129C
	private void <RefreshChangeSkinCDN>b__80_0() { }

	[CompilerGenerated]
	// RVA: 0x30712C8 Offset: 0x30712C8 VA: 0x30712C8
	private void <RefreshChangeSkinCDN>b__80_1() { }

	[CompilerGenerated]
	// RVA: 0x30712F4 Offset: 0x30712F4 VA: 0x30712F4
	private void <RefreshChangeSkinCDN>b__80_2() { }

	[CompilerGenerated]
	// RVA: 0x3071320 Offset: 0x3071320 VA: 0x3071320
	private void <RefreshChangeSkinCDN>b__80_3() { }

	[CompilerGenerated]
	// RVA: 0x307134C Offset: 0x307134C VA: 0x307134C
	private void <RefreshCountDownLabel>b__158_0() { }

	[CompilerGenerated]
	// RVA: 0x3071378 Offset: 0x3071378 VA: 0x3071378
	private void <ShowNoItemSelectedGuide>b__190_0() { }

	[CompilerGenerated]
	// RVA: 0x3071388 Offset: 0x3071388 VA: 0x3071388
	private void <ShowTowerGuideStep1>b__194_0() { }

	[CompilerGenerated]
	// RVA: 0x307145C Offset: 0x307145C VA: 0x307145C
	private void <ShowTowerGuideStep2>b__195_0() { }

	[CompilerGenerated]
	// RVA: 0x3071530 Offset: 0x3071530 VA: 0x3071530
	private void <ShowTowerGuideStep3>b__196_0() { }

	[CompilerGenerated]
	// RVA: 0x3071604 Offset: 0x3071604 VA: 0x3071604
	private void <ShowTowerGuideStep4>b__197_0() { }

	// RVA: 0x307160C Offset: 0x307160C VA: 0x307160C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3071614 Offset: 0x3071614 VA: 0x3071614
	public void <>iFixBaseProxy_OnContentShow() { }

	// RVA: 0x307161C Offset: 0x307161C VA: 0x307161C
	public void <>iFixBaseProxy_OnContentClose() { }

	// RVA: 0x3071624 Offset: 0x3071624 VA: 0x3071624
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x307162C Offset: 0x307162C VA: 0x307162C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3071634 Offset: 0x3071634 VA: 0x3071634
	public void <>iFixBaseProxy_OnDrawSuccess(object[] P0) { }

	// RVA: 0x307163C Offset: 0x307163C VA: 0x307163C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x3071644 Offset: 0x3071644 VA: 0x3071644
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x307164C Offset: 0x307164C VA: 0x307164C
	public void <>iFixBaseProxy_OnRewardWindowClosed(object[] P0) { }

	// RVA: 0x3071654 Offset: 0x3071654 VA: 0x3071654
	public void <>iFixBaseProxy_OnSkipDrawAnimation() { }

	// RVA: 0x307165C Offset: 0x307165C VA: 0x307165C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3071664 Offset: 0x3071664 VA: 0x3071664
	public void <>iFixBaseProxy_OnAnimationComplete() { }

	// RVA: 0x307166C Offset: 0x307166C VA: 0x307166C
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x3071674 Offset: 0x3071674 VA: 0x3071674
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x307167C Offset: 0x307167C VA: 0x307167C
	public GameObject <>iFixBaseProxy_GetTimeContainsObject() { }

	// RVA: 0x3071684 Offset: 0x3071684 VA: 0x3071684
	public GameObject <>iFixBaseProxy_GetGuaranteedDropObject() { }

	// RVA: 0x307168C Offset: 0x307168C VA: 0x307168C
	public GameObject <>iFixBaseProxy_GetBuyButtonObject() { }

	// RVA: 0x3071694 Offset: 0x3071694 VA: 0x3071694
	public void <>iFixBaseProxy_RefreshBuyButtonState() { }

	// RVA: 0x307169C Offset: 0x307169C VA: 0x307169C
	public UIDrawShopUnlimitedCardPoolController <>iFixBaseProxy_GetCardPoolController() { }

	// RVA: 0x30716A4 Offset: 0x30716A4 VA: 0x30716A4
	public void <>iFixBaseProxy_ResetToDefaultPreview() { }

	// RVA: 0x30716AC Offset: 0x30716AC VA: 0x30716AC
	public void <>iFixBaseProxy_OnDrawFailed(object[] P0) { }

	// RVA: 0x30716B4 Offset: 0x30716B4 VA: 0x30716B4
	public void <>iFixBaseProxy_OnItemOwnershipStateChanged() { }

	// RVA: 0x30716BC Offset: 0x30716BC VA: 0x30716BC
	public void <>iFixBaseProxy_OnAnimEvent(string P0) { }

	// RVA: 0x30716C4 Offset: 0x30716C4 VA: 0x30716C4
	public void <>iFixBaseProxy_TryShowContentGuide() { }

	// RVA: 0x30716CC Offset: 0x30716CC VA: 0x30716CC
	public uint[] <>iFixBaseProxy_GetCarouselModelIds() { }

	// RVA: 0x30716D4 Offset: 0x30716D4 VA: 0x30716D4
	public float <>iFixBaseProxy_GetCarouselInterval() { }

	// RVA: 0x30716DC Offset: 0x30716DC VA: 0x30716DC
	public void <>iFixBaseProxy_ShowCarouselPreview(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20394
{

	// Fields
	public static readonly UIDrawShopUnlimitedTokenTowerContentController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__49_0; // 0x8
	public static Comparison<UIModelDrawShop.DrawShopTokenProgressShowData> <>9__118_0; // 0x10

	// Methods

	// RVA: 0x30716E4 Offset: 0x30716E4 VA: 0x30716E4
	private static void .cctor() { }

	// RVA: 0x3071748 Offset: 0x3071748 VA: 0x3071748
	public void .ctor() { }

	// RVA: 0x3071750 Offset: 0x3071750 VA: 0x3071750
	internal void <InitCGReplayNodes>b__49_0() { }

	// RVA: 0x30717E8 Offset: 0x30717E8 VA: 0x30717E8
	internal int <GetTokenProgressShowDataList>b__118_0(UIModelDrawShop.DrawShopTokenProgressShowData a, UIModelDrawShop.DrawShopTokenProgressShowData b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass111_0 // TypeDefIndex: 20395
{

	// Fields
	public uint generation; // 0x10
	public UIDrawShopUnlimitedTokenTowerContentController <>4__this; // 0x18
	public UIProgressBar progressBar; // 0x20
	public UITexture localFront; // 0x28
	public UITexture cdnTex; // 0x30
	public int progressBarWidth; // 0x38

	// Methods

	// RVA: 0x3071814 Offset: 0x3071814 VA: 0x3071814
	public void .ctor() { }

	// RVA: 0x307181C Offset: 0x307181C VA: 0x307181C
	internal void <ApplyCDNProgressMain>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass168_0 // TypeDefIndex: 20396
{

	// Fields
	public UILabel label; // 0x10
	public uint guaranteedDrop; // 0x18

	// Methods

	// RVA: 0x30719E8 Offset: 0x30719E8 VA: 0x30719E8
	public void .ctor() { }

	// RVA: 0x30719F0 Offset: 0x30719F0 VA: 0x30719F0
	internal void <SetGuaranteedDropText>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 20397
{

	// Fields
	public UIDrawShopUnlimitedTokenTowerContentController <>4__this; // 0x10
	public uint requestVersion; // 0x18
	public ResourceID resID; // 0x1C

	// Methods

	// RVA: 0x3071CE4 Offset: 0x3071CE4 VA: 0x3071CE4
	public void .ctor() { }

	// RVA: 0x3071CEC Offset: 0x3071CEC VA: 0x3071CEC
	internal void <RefreshTitleVFX>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 20398
{

	// Fields
	public UIDrawShopUnlimitedTokenTowerContentController <>4__this; // 0x10
	public uint requestVersion; // 0x18
	public ResourceID resID; // 0x1C

	// Methods

	// RVA: 0x3071D18 Offset: 0x3071D18 VA: 0x3071D18
	public void .ctor() { }

	// RVA: 0x3071D20 Offset: 0x3071D20 VA: 0x3071D20
	internal void <OnTitleVFXLoaded>b__0(GameObject instance) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnimation>d__129 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20399
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public int startTokenCount; // 0x20
	public int endTokenCount; // 0x24
	public UIDrawShopUnlimitedTokenTowerContentController <>4__this; // 0x28
	private List<UIModelDrawShop.DrawShopTokenProgressShowData> <progressDataList>5__2; // 0x30
	private int <endTier>5__3; // 0x38
	private float <startProgressValue>5__4; // 0x3C
	private float <endProgressValue>5__5; // 0x40
	private float <elapsed>5__6; // 0x44
	private float <duration>5__7; // 0x48
	private int <lastCompletedTier>5__8; // 0x4C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3071D48 Offset: 0x3071D48 VA: 0x3071D48
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3071D74 Offset: 0x3071D74 VA: 0x3071D74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3071D78 Offset: 0x3071D78 VA: 0x3071D78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3072508 Offset: 0x3072508 VA: 0x3072508 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3072510 Offset: 0x3072510 VA: 0x3072510 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3072550 Offset: 0x3072550 VA: 0x3072550 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TokenFlyInCoroutine>d__174 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20400
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopUnlimitedTokenTowerContentController <>4__this; // 0x20
	private float <timeCounter>5__2; // 0x28
	private Vector3 <startPos>5__3; // 0x2C
	private Vector3 <endPos>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3072558 Offset: 0x3072558 VA: 0x3072558
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3072584 Offset: 0x3072584 VA: 0x3072584 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3072588 Offset: 0x3072588 VA: 0x3072588 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x30729E0 Offset: 0x30729E0 VA: 0x30729E0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x30729E8 Offset: 0x30729E8 VA: 0x30729E8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3072A28 Offset: 0x3072A28 VA: 0x3072A28 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
