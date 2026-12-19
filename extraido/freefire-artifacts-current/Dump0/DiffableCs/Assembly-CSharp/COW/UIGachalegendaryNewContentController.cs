// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachalegendaryNewContentController : UIGachaContentBase, IUIModelDataChangeObserver, IClothTriggerEffectPreviewContext // TypeDefIndex: 20699
{

	// Fields
	private UIGachalegendaryNewContentView m_View; // 0x138
	private List<UICollectionVehicleSkinScoreItemController> m_VeicleSkinScoreList; // 0x140
	private UIFrontEndPreviewWeaponPropertyPanelBaseController m_weaponPropertyCtrl; // 0x148
	private UILegendAvatarTransformAnimController m_AvatarTransformCtrl; // 0x150
	public const string DISCOUNT_BUBBLE_SHOWED_KEY = "DISCOUNT_BUBBLE_SHOWED_KEY_{0}_{1}_{2}";
	private const string m_PrizePreviewVFXKey = "TokenTowerVFX_{0}_{1}_AccountId_{2}";
	private const uint m_GrowUpTime = 1;
	private uint m_SpacingDistance; // 0x158
	private bool m_ShowAvatarTransformUI; // 0x15C
	private uint m_AvatarTransformID; // 0x160
	private const uint FIRSTCALIBRATIONLENGTH = 45;
	private const uint THREEGACHAINTERVAL = 145;
	private const uint FOURGACHAINTERVAL = 140;
	private const uint FIVEGACHAINTERVAL = 120;
	private const int PROGRESSHEIGHTWITHTHREEITEM = 335;
	private const int PROGRESSHEIGHTWITHF0URITEM = 465;
	private const int PROGRESSHEIGHTWITHFIVEITEM = 525;
	private const int PRIVILEGEPANELBGWITHOUTITEM = 57;
	private const int PRIVILEGEPANELBGPADDING = 18;
	private Vector3 m_AvatarTransformWithCDN; // 0x164
	private Vector3 m_AvatarTransformWithoutCDN; // 0x170
	private Vector3 m_PrivilegePanelPosWithCDN; // 0x17C
	private Vector3 m_PrivilegePanelPosWithoutCDN; // 0x188
	private Vector3 m_PropertyBtnPosWithCDN; // 0x194
	private Vector3 m_PropertyBtnPosWithoutCDN; // 0x1A0
	private uint m_CurrentTokenNum; // 0x1AC
	private uint m_CurrentExchangingTokenNum; // 0x1B0
	private uint m_CurrentExchangingGachaID; // 0x1B4
	private uint m_LegendClothId; // 0x1B8
	private bool m_UseCDNProgressBar; // 0x1BC
	private GachaLegendaryInfoData m_GachaInfoData; // 0x1C0
	private UILegendDrawAnimPopWindowController m_AnimPopWnd; // 0x1C8
	private GachaDesc m_GachaDesc; // 0x1D0
	private List<LegendClothPrivilege> m_PrivilegeList; // 0x1D8
	private List<UIGachaLegendaryNewPrivilegeItemController> m_PrivilegeItemList; // 0x1E0
	private List<UIGachalegendaryNewContentController.ExtendedGachaPrivilege> m_ExtendedPrivilegeList; // 0x1E8
	private FrontEndPreviewPrivilegeContextAdapter m_PrivilegeContextAdapter; // 0x1F0
	private uint m_DelayCallStopShowPrivilege; // 0x1F8
	private const float m_ShowLoopPrivilegeTime = 10;
	private PreviewShowItemParams m_SavedPreviewParams; // 0x1FC
	private PreviewShowAvatarParams m_SavedAvatarParams; // 0x208
	private uint m_ClothOrBundleId; // 0x260
	private bool m_IsFemaleAvatar; // 0x264
	private List<Transform> m_SpotPosTranList; // 0x268
	private List<Transform> m_ExtraItemTransList; // 0x270
	private List<Transform> m_SpotSpriteTranList; // 0x278
	private List<UINetworkTexture> m_CDNSegmentList; // 0x280
	private List<UIProgressBar> m_CDNSegmentProgressBarList; // 0x288
	private List<ExchangedAward> m_ExtraRewardList; // 0x290
	private List<ItemTagInfo> m_LaunchTagItemList; // 0x298
	private List<UIGachaLengendaryExtraListItemController> m_ExtraRewardItemList; // 0x2A0
	private Coroutine m_ProgressCoroutine; // 0x2A8
	private UILegendGachaAdsController m_LegendGachaAds; // 0x2B0
	private GameObject m_TokenVfx; // 0x2B8
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x2C0
	private uint m_BundleID; // 0x2C8
	private uint m_TransformAfterSingleAnimDelayCall; // 0x2CC
	[CompilerGenerated]
	private bool <IsPreviewingPrivilege>k__BackingField; // 0x2D0
	private UIFrontEndPreviewCollectionOnTrialController m_TrialBtnCtrl; // 0x2D8
	private uint m_RewardId; // 0x2E0
	private Coroutine m_DelayHideDiscountBubbleCoroutine; // 0x2E8
	private bool m_IsRepurchasing; // 0x2F0
	private const int m_MaxShowCount = 4;
	private ClothTriggerEffectPreviewHandler m_ClothTriggerEffectPreviewHandler; // 0x2F8

	// Properties
	public bool IsPreviewingPrivilege { get; set; }
	private FrontEndPreviewComponent COW.IClothTriggerEffectPreviewContext.FrontEndPreviewComponent { get; }
	private uint COW.IClothTriggerEffectPreviewContext.ClothOrBundleId { get; set; }
	private uint COW.IClothTriggerEffectPreviewContext.ClothesSetID { get; }
	private bool COW.IClothTriggerEffectPreviewContext.IsFemaleAvatar { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x31D1260 Offset: 0x31D1260 VA: 0x31D1260
	public bool get_IsPreviewingPrivilege() { }

	[CompilerGenerated]
	// RVA: 0x31D1268 Offset: 0x31D1268 VA: 0x31D1268
	private void set_IsPreviewingPrivilege(bool value) { }

	// RVA: 0x31D1270 Offset: 0x31D1270 VA: 0x31D1270
	public static ResourceID GetResourceID() { }

	// RVA: 0x31D131C Offset: 0x31D131C VA: 0x31D131C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31D3090 Offset: 0x31D3090 VA: 0x31D3090
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x31D3194 Offset: 0x31D3194 VA: 0x31D3194 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x31D31FC Offset: 0x31D31FC VA: 0x31D31FC
	public Transform GetKillNotifyContainer() { }

	// RVA: 0x31D3264 Offset: 0x31D3264 VA: 0x31D3264
	public Transform GetAnnouncementContainer() { }

	// RVA: 0x31D32CC Offset: 0x31D32CC VA: 0x31D32CC Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x31D3334 Offset: 0x31D3334 VA: 0x31D3334
	private void RefreshPrimeShowState() { }

	// RVA: 0x31D1B04 Offset: 0x31D1B04 VA: 0x31D1B04
	private void SetInitialState() { }

	// RVA: 0x31D373C Offset: 0x31D373C VA: 0x31D373C Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x31D3CE0 Offset: 0x31D3CE0 VA: 0x31D3CE0 Slot: 63
	public override void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x31D3F88 Offset: 0x31D3F88 VA: 0x31D3F88
	private void OnLegendAnimPopEnd(uint gachaID) { }

	// RVA: 0x31D4084 Offset: 0x31D4084 VA: 0x31D4084 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x31D4188 Offset: 0x31D4188 VA: 0x31D4188 Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x31D4554 Offset: 0x31D4554 VA: 0x31D4554
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x31D4814 Offset: 0x31D4814 VA: 0x31D4814
	private bool HasSpecialToken() { }

	// RVA: 0x31D4880 Offset: 0x31D4880 VA: 0x31D4880
	public void PlayLengendaryAnim(string anim) { }

	// RVA: 0x31D4950 Offset: 0x31D4950 VA: 0x31D4950
	private void RefreshProgressValue() { }

	[IteratorStateMachine]
	// RVA: 0x31D4AA8 Offset: 0x31D4AA8 VA: 0x31D4AA8
	private IEnumerator PlayProgressAnim(int startPoint, int endPoint) { }

	// RVA: 0x31D1B94 Offset: 0x31D1B94 VA: 0x31D1B94
	private void SetProgressBarValue(uint tokenNum) { }

	// RVA: 0x31D4B7C Offset: 0x31D4B7C VA: 0x31D4B7C
	private void OnLuckProgressClick() { }

	// RVA: 0x31D4CF8 Offset: 0x31D4CF8 VA: 0x31D4CF8
	private void RefreshCountDownLabel() { }

	// RVA: 0x31D4DE0 Offset: 0x31D4DE0 VA: 0x31D4DE0
	private void SetCDNSpinForTokens() { }

	// RVA: 0x31D504C Offset: 0x31D504C VA: 0x31D504C
	private void RefreshDiscountBubble() { }

	// RVA: 0x31D53B0 Offset: 0x31D53B0 VA: 0x31D53B0
	private void ShowDiscountBubble() { }

	// RVA: 0x31D5318 Offset: 0x31D5318 VA: 0x31D5318
	private void HideDiscountBubble() { }

	[IteratorStateMachine]
	// RVA: 0x31D5470 Offset: 0x31D5470 VA: 0x31D5470
	private IEnumerator DelayHideDiscountBubbleCoroutine() { }

	// RVA: 0x31D5524 Offset: 0x31D5524 VA: 0x31D5524
	private void OnBuyBtnSwitchBtnClick() { }

	// RVA: 0x31D55C4 Offset: 0x31D55C4 VA: 0x31D55C4
	private void OnBuyBtnPopMenuOpened() { }

	// RVA: 0x31D5770 Offset: 0x31D5770 VA: 0x31D5770
	private void RefreshGuaranteedDrop() { }

	[IDTag(0)]
	// RVA: 0x31D59A8 Offset: 0x31D59A8 VA: 0x31D59A8
	private void SetGuaranteedDropText(UILabel label, ResourceID resID) { }

	// RVA: 0x31D5FF0 Offset: 0x31D5FF0 VA: 0x31D5FF0
	private void SetSymbolLabelAtlasInfo(UILabel label, ResourceID resID) { }

	// RVA: 0x31D5D44 Offset: 0x31D5D44 VA: 0x31D5D44
	private void SetGuaranteedDropCDNBg() { }

	[IDTag(1)]
	// RVA: 0x31D5BB4 Offset: 0x31D5BB4 VA: 0x31D5BB4
	private void SetGuaranteedDropText() { }

	// RVA: 0x31D5F10 Offset: 0x31D5F10 VA: 0x31D5F10
	private void RefreshGuaranteedDropHighlight() { }

	// RVA: 0x31D626C Offset: 0x31D626C VA: 0x31D626C
	private void RefreshProgressBarValueOnShowContent() { }

	// RVA: 0x31D6358 Offset: 0x31D6358 VA: 0x31D6358
	private void RefreshLegendClothPrivilege() { }

	// RVA: 0x31D6C24 Offset: 0x31D6C24 VA: 0x31D6C24
	private void AddWeaponPrivileges(uint rewardId) { }

	// RVA: 0x31D70C0 Offset: 0x31D70C0 VA: 0x31D70C0
	private void AddTriggerEffects(uint rewardId) { }

	// RVA: 0x31D7EF8 Offset: 0x31D7EF8 VA: 0x31D7EF8
	private void TryMergeKillAndBeKilled(List<uint> effectTriggerIDs, uint itemId) { }

	// RVA: 0x31D8418 Offset: 0x31D8418 VA: 0x31D8418
	private void TryMergeKillAndKnockDown(List<uint> effectTriggerIDs, uint itemId) { }

	// RVA: 0x31D7B40 Offset: 0x31D7B40 VA: 0x31D7B40
	private void SetPrivilegePreviewPanelCDNBg(int privilegeCount) { }

	// RVA: 0x31D7D30 Offset: 0x31D7D30 VA: 0x31D7D30
	private void SetPrivilegePreviewGotoText() { }

	// RVA: 0x31D8AF8 Offset: 0x31D8AF8 VA: 0x31D8AF8
	private void AdjustPrivilegePanelBg() { }

	// RVA: 0x31D8BEC Offset: 0x31D8BEC VA: 0x31D8BEC
	public void OnPrivilegeItemClick(LegendClothPrivilege privilege) { }

	// RVA: 0x31D91DC Offset: 0x31D91DC VA: 0x31D91DC
	public void OnWeaponPrivilegeClick(uint featureId) { }

	// RVA: 0x31D9A98 Offset: 0x31D9A98 VA: 0x31D9A98
	public void OnTriggerEffectClick(uint triggerID) { }

	// RVA: 0x31D9D8C Offset: 0x31D9D8C VA: 0x31D9D8C
	private float GetReturnDelayTimeForTriggerEffect(uint triggerID, ClothTriggerEffectPreviewData data) { }

	// RVA: 0x31D9EAC Offset: 0x31D9EAC VA: 0x31D9EAC
	private ResourceID GetTriggerEffectAnimResourceID(uint triggerID) { }

	// RVA: 0x31DA518 Offset: 0x31DA518 VA: 0x31DA518
	private float GetAnimationClipDuration(ResourceID animResID) { }

	// RVA: 0x31D960C Offset: 0x31D960C VA: 0x31D960C
	private void OnStartPreviewPrivilegeForWeaponOrTrigger(uint privilegeId, bool isWeaponPrivilege) { }

	// RVA: 0x31DADB4 Offset: 0x31DADB4 VA: 0x31DADB4
	private void ReturnToIdle() { }

	// RVA: 0x31DAE78 Offset: 0x31DAE78 VA: 0x31DAE78
	private void RestorePreviousPreviewState() { }

	// RVA: 0x31D8D08 Offset: 0x31D8D08 VA: 0x31D8D08
	private void OnStartPreviewPrivilege(LegendClothPrivilege privilege) { }

	// RVA: 0x31D434C Offset: 0x31D434C VA: 0x31D434C
	private void OnEndPreviewPrivilege(UiEmoteAnimEndContext ctx) { }

	// RVA: 0x31DA90C Offset: 0x31DA90C VA: 0x31DA90C
	private void RefreshTrialBtn(uint privilegeId = 0) { }

	// RVA: 0x31D905C Offset: 0x31D905C VA: 0x31D905C
	private void UnSelectAllPrivilegeItem() { }

	// RVA: 0x31DA7DC Offset: 0x31DA7DC VA: 0x31DA7DC
	private void SetPrivilegeQualityBG(EInventory.RareType rare) { }

	[IteratorStateMachine]
	// RVA: 0x31DB68C Offset: 0x31DB68C VA: 0x31DB68C
	private IEnumerator CoRefreshDebrisGuide() { }

	// RVA: 0x31DB740 Offset: 0x31DB740 VA: 0x31DB740
	private void RefreshDebrisGuide() { }

	// RVA: 0x31DB534 Offset: 0x31DB534 VA: 0x31DB534
	private void ShowCollectionTrailGuide() { }

	// RVA: 0x31DB980 Offset: 0x31DB980 VA: 0x31DB980
	private void OnGuideClose() { }

	// RVA: 0x31DB9E4 Offset: 0x31DB9E4 VA: 0x31DB9E4
	private void SetCDNTitle() { }

	// RVA: 0x31DBB08 Offset: 0x31DBB08 VA: 0x31DBB08
	private void OnLegendGachaAdsClick() { }

	// RVA: 0x31DBB94 Offset: 0x31DBB94 VA: 0x31DBB94
	private void OnClickRewardPoolBtn() { }

	// RVA: 0x31DBF60 Offset: 0x31DBF60 VA: 0x31DBF60 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x31DBFD0 Offset: 0x31DBFD0 VA: 0x31DBFD0 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x31DC038 Offset: 0x31DC038 VA: 0x31DC038 Slot: 85
	public override void OnGachaSceneShowTypeChange(UIGachaSceneShowType type) { }

	// RVA: 0x31DCBAC Offset: 0x31DCBAC VA: 0x31DCBAC Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x31DD510 Offset: 0x31DD510 VA: 0x31DD510 Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x31DD5D4 Offset: 0x31DD5D4 VA: 0x31DD5D4 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x31DD9F8 Offset: 0x31DD9F8 VA: 0x31DD9F8 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x31DDCE8 Offset: 0x31DDCE8 VA: 0x31DDCE8 Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x31DDDE0 Offset: 0x31DDDE0 VA: 0x31DDDE0 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x31DED78 Offset: 0x31DED78 VA: 0x31DED78
	private void HideExtraListItemVfx() { }

	// RVA: 0x31D3B0C Offset: 0x31D3B0C VA: 0x31D3B0C
	public void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x31DF064 Offset: 0x31DF064 VA: 0x31DF064
	private void ShowExchangeResultWnd(object[] data) { }

	// RVA: 0x31DF344 Offset: 0x31DF344 VA: 0x31DF344
	private void OnCloseCommonRewardWindow(UiGachaOnCloseRewardpanelContext ctx) { }

	// RVA: 0x31DF6B0 Offset: 0x31DF6B0 VA: 0x31DF6B0 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x31DF7A8 Offset: 0x31DF7A8 VA: 0x31DF7A8
	private void OnRewardWndRepurchase() { }

	// RVA: 0x31DF80C Offset: 0x31DF80C VA: 0x31DF80C
	private void OnCancelPurchase() { }

	// RVA: 0x31DF63C Offset: 0x31DF63C VA: 0x31DF63C
	private void ResetInfoState() { }

	// RVA: 0x31DF56C Offset: 0x31DF56C VA: 0x31DF56C
	private void ShowTokenVfx() { }

	[IteratorStateMachine]
	// RVA: 0x31DFA2C Offset: 0x31DFA2C VA: 0x31DFA2C
	private IEnumerator TokenVFXCoroutine() { }

	// RVA: 0x31DD158 Offset: 0x31DD158 VA: 0x31DD158
	private void BeginPlayDrawAnim() { }

	// RVA: 0x31DEE50 Offset: 0x31DEE50 VA: 0x31DEE50
	private void EndPlayDrawAnim() { }

	// RVA: 0x31D2D44 Offset: 0x31D2D44 VA: 0x31D2D44
	private void InitExtraRewardItems() { }

	// RVA: 0x31D38C0 Offset: 0x31D38C0 VA: 0x31D38C0
	private void OnExchangeAnimInterfaceMaskClick() { }

	// RVA: 0x31DFAE0 Offset: 0x31DFAE0 VA: 0x31DFAE0
	private bool SetCDNProgressBarMain() { }

	// RVA: 0x31DFCCC Offset: 0x31DFCCC VA: 0x31DFCCC
	private void SetCDNProgressBarSegment() { }

	// RVA: 0x31E04FC Offset: 0x31E04FC VA: 0x31E04FC
	private void SetDefaultProgressBar() { }

	// RVA: 0x31DDC60 Offset: 0x31DDC60 VA: 0x31DDC60
	private void RefreshExtraRewardList() { }

	// RVA: 0x31E0B74 Offset: 0x31E0B74 VA: 0x31E0B74
	private void OnShowExchangeAnim(UiGachaExchangeSucessContext ctx) { }

	// RVA: 0x31DE05C Offset: 0x31DE05C VA: 0x31DE05C
	private void RefreshGachaAds() { }

	// RVA: 0x31E1120 Offset: 0x31E1120 VA: 0x31E1120
	private void SetPreviewBtnSmallCDNBg() { }

	// RVA: 0x31E12EC Offset: 0x31E12EC VA: 0x31E12EC
	private void SetPreviewBtnWithoutCDNText() { }

	// RVA: 0x31E0D8C Offset: 0x31E0D8C VA: 0x31E0D8C
	private void SetPreviewBtnBigCDNBg() { }

	// RVA: 0x31E0F58 Offset: 0x31E0F58 VA: 0x31E0F58
	private void SetPreviewBtnWithCDNText() { }

	// RVA: 0x31D20F4 Offset: 0x31D20F4 VA: 0x31D20F4
	private void InitSpotSpriteTranList() { }

	// RVA: 0x31D1DE0 Offset: 0x31D1DE0 VA: 0x31D1DE0
	private void InitPosTransList() { }

	// RVA: 0x31D2408 Offset: 0x31D2408 VA: 0x31D2408
	private void InitTransList() { }

	// RVA: 0x31D271C Offset: 0x31D271C VA: 0x31D271C
	private void InitCDNSegmentList() { }

	// RVA: 0x31D2A30 Offset: 0x31D2A30 VA: 0x31D2A30
	private void InitCDNSegmentProgressBarList() { }

	// RVA: 0x31E14B4 Offset: 0x31E14B4 VA: 0x31E14B4
	private void InitWeaponScoreItem() { }

	// RVA: 0x31DDB70 Offset: 0x31DDB70 VA: 0x31DDB70
	private uint GetBundleID() { }

	// RVA: 0x31E1618 Offset: 0x31E1618 VA: 0x31E1618
	private void OnLegendClothGotoBtnClick() { }

	// RVA: 0x31E1DF8 Offset: 0x31E1DF8 VA: 0x31E1DF8
	private void OnPropertyBtnClick() { }

	// RVA: 0x31DDF38 Offset: 0x31DDF38 VA: 0x31DDF38
	private void ResetTransformAvatarData() { }

	// RVA: 0x31E1F6C Offset: 0x31E1F6C VA: 0x31E1F6C
	private void OnShowAvatarTramsformAnimAfterSingleAnim() { }

	// RVA: 0x31E20A0 Offset: 0x31E20A0 VA: 0x31E20A0
	private void ShowAvatarTramsformAnimByIndex(uint TransformDataID, int index) { }

	// RVA: 0x31DE5D4 Offset: 0x31DE5D4 VA: 0x31DE5D4
	private void RefreshShowAvatarTransform() { }

	// RVA: 0x31DC0B0 Offset: 0x31DC0B0 VA: 0x31DC0B0
	private void RefreshShowWeaponOrVehicle() { }

	// RVA: 0x31E2210 Offset: 0x31E2210 VA: 0x31E2210
	private void SetPropertyBtnCDNBg() { }

	// RVA: 0x31DB078 Offset: 0x31DB078 VA: 0x31DB078
	private void SetLaunchTagData() { }

	// RVA: 0x31D2F18 Offset: 0x31D2F18 VA: 0x31D2F18
	private void ShowLaunchTag(bool show) { }

	// RVA: 0x31DF888 Offset: 0x31DF888 VA: 0x31DF888
	private GameObject GetTokenVfx() { }

	// RVA: 0x31E23DC Offset: 0x31E23DC VA: 0x31E23DC Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x31E2468 Offset: 0x31E2468 VA: 0x31E2468 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x31E2570 Offset: 0x31E2570 VA: 0x31E2570 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x31E2648 Offset: 0x31E2648 VA: 0x31E2648 Slot: 90
	private FrontEndPreviewComponent COW.IClothTriggerEffectPreviewContext.get_FrontEndPreviewComponent() { }

	// RVA: 0x31E26A8 Offset: 0x31E26A8 VA: 0x31E26A8 Slot: 91
	private uint COW.IClothTriggerEffectPreviewContext.get_ClothOrBundleId() { }

	// RVA: 0x31E2708 Offset: 0x31E2708 VA: 0x31E2708 Slot: 92
	private void COW.IClothTriggerEffectPreviewContext.set_ClothOrBundleId(uint value) { }

	// RVA: 0x31E2770 Offset: 0x31E2770 VA: 0x31E2770 Slot: 93
	private uint COW.IClothTriggerEffectPreviewContext.get_ClothesSetID() { }

	// RVA: 0x31E27CC Offset: 0x31E27CC VA: 0x31E27CC Slot: 94
	private bool COW.IClothTriggerEffectPreviewContext.get_IsFemaleAvatar() { }

	// RVA: 0x31E282C Offset: 0x31E282C VA: 0x31E282C Slot: 95
	private void COW.IClothTriggerEffectPreviewContext.set_IsFemaleAvatar(bool value) { }

	// RVA: 0x31E2894 Offset: 0x31E2894 VA: 0x31E2894 Slot: 96
	private void COW.IClothTriggerEffectPreviewContext.SwtichEffectAvatarPreview(bool isAvatarPreview) { }

	// RVA: 0x31E292C Offset: 0x31E292C VA: 0x31E292C Slot: 97
	private void COW.IClothTriggerEffectPreviewContext.RefreshPreview(uint clothID, int clothEffectTriggerID, bool refreshNow, EPrivilegePreviewType privilegePreviewType) { }

	// RVA: 0x31E2AD8 Offset: 0x31E2AD8 VA: 0x31E2AD8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x31E2E5C Offset: 0x31E2E5C VA: 0x31E2E5C
	private void <SetCDNSpinForTokens>b__89_0() { }

	[CompilerGenerated]
	// RVA: 0x31E2E88 Offset: 0x31E2E88 VA: 0x31E2E88
	private void <SetGuaranteedDropCDNBg>b__99_0() { }

	[CompilerGenerated]
	// RVA: 0x31E2EC0 Offset: 0x31E2EC0 VA: 0x31E2EC0
	private void <SetPrivilegePreviewPanelCDNBg>b__109_0() { }

	[CompilerGenerated]
	// RVA: 0x31E2EF8 Offset: 0x31E2EF8 VA: 0x31E2EF8
	private void <ShowExchangeResultWnd>b__145_0() { }

	[CompilerGenerated]
	// RVA: 0x31E305C Offset: 0x31E305C VA: 0x31E305C
	private void <SetCDNProgressBarMain>b__157_0() { }

	[CompilerGenerated]
	// RVA: 0x31E3094 Offset: 0x31E3094 VA: 0x31E3094
	private void <SetPreviewBtnSmallCDNBg>b__163_0() { }

	[CompilerGenerated]
	// RVA: 0x31E30CC Offset: 0x31E30CC VA: 0x31E30CC
	private void <SetPreviewBtnBigCDNBg>b__165_0() { }

	[CompilerGenerated]
	// RVA: 0x31E3104 Offset: 0x31E3104 VA: 0x31E3104
	private void <OnShowAvatarTramsformAnimAfterSingleAnim>b__177_0() { }

	[CompilerGenerated]
	// RVA: 0x31E3228 Offset: 0x31E3228 VA: 0x31E3228
	private void <SetPropertyBtnCDNBg>b__181_0() { }

	// RVA: 0x31E3260 Offset: 0x31E3260 VA: 0x31E3260
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x31E3268 Offset: 0x31E3268 VA: 0x31E3268
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x31E3270 Offset: 0x31E3270 VA: 0x31E3270
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x31E3278 Offset: 0x31E3278 VA: 0x31E3278
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x31E3280 Offset: 0x31E3280 VA: 0x31E3280
	public void <>iFixBaseProxy_InitShowOptionalDownloadInfo(List<ResourceID> P0) { }

	// RVA: 0x31E3288 Offset: 0x31E3288 VA: 0x31E3288
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x31E3290 Offset: 0x31E3290 VA: 0x31E3290
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x31E3298 Offset: 0x31E3298 VA: 0x31E3298
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x31E32A0 Offset: 0x31E32A0 VA: 0x31E32A0
	public void <>iFixBaseProxy_OnGachaSceneShowTypeChange(UIGachaSceneShowType P0) { }

	// RVA: 0x31E32A8 Offset: 0x31E32A8 VA: 0x31E32A8
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x31E32B0 Offset: 0x31E32B0 VA: 0x31E32B0
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x31E32B8 Offset: 0x31E32B8 VA: 0x31E32B8
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x31E32C0 Offset: 0x31E32C0 VA: 0x31E32C0
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x31E32C8 Offset: 0x31E32C8 VA: 0x31E32C8
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x31E32D0 Offset: 0x31E32D0 VA: 0x31E32D0
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x31E32D8 Offset: 0x31E32D8 VA: 0x31E32D8
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x31E32E0 Offset: 0x31E32E0 VA: 0x31E32E0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x31E32E8 Offset: 0x31E32E8 VA: 0x31E32E8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EGachaPrivilegeType // TypeDefIndex: 20689
{

	// Fields
	public int value__; // 0x0
	public const UIGachalegendaryNewContentController.EGachaPrivilegeType LegendClothPrivilege = 0;
	public const UIGachalegendaryNewContentController.EGachaPrivilegeType WeaponPrivilege = 1;
	public const UIGachalegendaryNewContentController.EGachaPrivilegeType TriggerEffect = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExtendedGachaPrivilege // TypeDefIndex: 20690
{

	// Fields
	[CompilerGenerated]
	private UIGachalegendaryNewContentController.EGachaPrivilegeType <PrivilegeType>k__BackingField; // 0x10
	[CompilerGenerated]
	private LegendClothPrivilege <LegendClothPrivilege>k__BackingField; // 0x18
	[CompilerGenerated]
	private uint <WeaponPrivilegeFeatureId>k__BackingField; // 0x20
	[CompilerGenerated]
	private uint <TriggerEffectId>k__BackingField; // 0x24
	[CompilerGenerated]
	private ResourceID <Icon>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <TitleKey>k__BackingField; // 0x30
	[CompilerGenerated]
	private EInventory.RareType <Rare>k__BackingField; // 0x38

	// Properties
	public UIGachalegendaryNewContentController.EGachaPrivilegeType PrivilegeType { get; set; }
	public LegendClothPrivilege LegendClothPrivilege { get; set; }
	public uint WeaponPrivilegeFeatureId { get; set; }
	public uint TriggerEffectId { get; set; }
	public ResourceID Icon { get; set; }
	public string TitleKey { get; set; }
	public EInventory.RareType Rare { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x31E32F0 Offset: 0x31E32F0 VA: 0x31E32F0
	public UIGachalegendaryNewContentController.EGachaPrivilegeType get_PrivilegeType() { }

	[CompilerGenerated]
	// RVA: 0x31E32F8 Offset: 0x31E32F8 VA: 0x31E32F8
	public void set_PrivilegeType(UIGachalegendaryNewContentController.EGachaPrivilegeType value) { }

	[CompilerGenerated]
	// RVA: 0x31E3300 Offset: 0x31E3300 VA: 0x31E3300
	public LegendClothPrivilege get_LegendClothPrivilege() { }

	[CompilerGenerated]
	// RVA: 0x31E3308 Offset: 0x31E3308 VA: 0x31E3308
	public void set_LegendClothPrivilege(LegendClothPrivilege value) { }

	[CompilerGenerated]
	// RVA: 0x31E3310 Offset: 0x31E3310 VA: 0x31E3310
	public uint get_WeaponPrivilegeFeatureId() { }

	[CompilerGenerated]
	// RVA: 0x31E3318 Offset: 0x31E3318 VA: 0x31E3318
	public void set_WeaponPrivilegeFeatureId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x31E3320 Offset: 0x31E3320 VA: 0x31E3320
	public uint get_TriggerEffectId() { }

	[CompilerGenerated]
	// RVA: 0x31E3328 Offset: 0x31E3328 VA: 0x31E3328
	public void set_TriggerEffectId(uint value) { }

	[CompilerGenerated]
	// RVA: 0x31E3330 Offset: 0x31E3330 VA: 0x31E3330
	public ResourceID get_Icon() { }

	[CompilerGenerated]
	// RVA: 0x31E3338 Offset: 0x31E3338 VA: 0x31E3338
	public void set_Icon(ResourceID value) { }

	[CompilerGenerated]
	// RVA: 0x31E3340 Offset: 0x31E3340 VA: 0x31E3340
	public string get_TitleKey() { }

	[CompilerGenerated]
	// RVA: 0x31E3348 Offset: 0x31E3348 VA: 0x31E3348
	public void set_TitleKey(string value) { }

	[CompilerGenerated]
	// RVA: 0x31E3350 Offset: 0x31E3350 VA: 0x31E3350
	public EInventory.RareType get_Rare() { }

	[CompilerGenerated]
	// RVA: 0x31E3358 Offset: 0x31E3358 VA: 0x31E3358
	public void set_Rare(EInventory.RareType value) { }

	// RVA: 0x31E3360 Offset: 0x31E3360 VA: 0x31E3360
	public void .ctor(LegendClothPrivilege legendPrivilege) { }

	// RVA: 0x31E33C8 Offset: 0x31E33C8 VA: 0x31E33C8
	public void .ctor(uint weaponFeatureId, ResourceID icon, string titleKey, bool isWeaponPrivilege) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass179_0 // TypeDefIndex: 20691
{

	// Fields
	public UIGachalegendaryNewContentController <>4__this; // 0x10
	public uint transformID; // 0x18

	// Methods

	// RVA: 0x31E3444 Offset: 0x31E3444 VA: 0x31E3444
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass179_1 // TypeDefIndex: 20692
{

	// Fields
	public int index; // 0x10
	public UIGachalegendaryNewContentController.<>c__DisplayClass179_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x31E344C Offset: 0x31E344C VA: 0x31E344C
	public void .ctor() { }

	// RVA: 0x31E3454 Offset: 0x31E3454 VA: 0x31E3454
	internal void <RefreshShowAvatarTransform>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 20693
{

	// Fields
	public UIGachalegendaryNewContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x31E3488 Offset: 0x31E3488 VA: 0x31E3488
	public void .ctor() { }

	// RVA: 0x31E3490 Offset: 0x31E3490 VA: 0x31E3490
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass97_0 // TypeDefIndex: 20694
{

	// Fields
	public UILabel label; // 0x10
	public UIGachalegendaryNewContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x31E367C Offset: 0x31E367C VA: 0x31E367C
	public void .ctor() { }

	// RVA: 0x31E3684 Offset: 0x31E3684 VA: 0x31E3684
	internal void <SetGuaranteedDropText>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoRefreshDebrisGuide>d__127 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20695
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachalegendaryNewContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31E3998 Offset: 0x31E3998 VA: 0x31E3998
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31E39C4 Offset: 0x31E39C4 VA: 0x31E39C4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31E39C8 Offset: 0x31E39C8 VA: 0x31E39C8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31E3A4C Offset: 0x31E3A4C VA: 0x31E3A4C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31E3A54 Offset: 0x31E3A54 VA: 0x31E3A54 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31E3A94 Offset: 0x31E3A94 VA: 0x31E3A94 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideDiscountBubbleCoroutine>d__93 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20696
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachalegendaryNewContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31E3A9C Offset: 0x31E3A9C VA: 0x31E3A9C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31E3AC8 Offset: 0x31E3AC8 VA: 0x31E3AC8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31E3ACC Offset: 0x31E3ACC VA: 0x31E3ACC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31E3BB0 Offset: 0x31E3BB0 VA: 0x31E3BB0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31E3BB8 Offset: 0x31E3BB8 VA: 0x31E3BB8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31E3BF8 Offset: 0x31E3BF8 VA: 0x31E3BF8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnim>d__85 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20697
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachalegendaryNewContentController <>4__this; // 0x20
	public int endPoint; // 0x28
	public int startPoint; // 0x2C
	private float <perGrowUpTime>5__2; // 0x30
	private float <perTimeChange>5__3; // 0x34
	private int <i>5__4; // 0x38
	private float <cur_time>5__5; // 0x3C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31E3C00 Offset: 0x31E3C00 VA: 0x31E3C00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31E3C2C Offset: 0x31E3C2C VA: 0x31E3C2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31E3C30 Offset: 0x31E3C30 VA: 0x31E3C30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31E3F40 Offset: 0x31E3F40 VA: 0x31E3F40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31E3F48 Offset: 0x31E3F48 VA: 0x31E3F48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31E3F88 Offset: 0x31E3F88 VA: 0x31E3F88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TokenVFXCoroutine>d__152 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20698
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachalegendaryNewContentController <>4__this; // 0x20
	private float <mF1>5__2; // 0x28
	private float <mF2>5__3; // 0x2C
	private float <timeCounter>5__4; // 0x30
	private Vector3 <startPos>5__5; // 0x34
	private Vector3 <endPos>5__6; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x31E3F90 Offset: 0x31E3F90 VA: 0x31E3F90
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x31E3FBC Offset: 0x31E3FBC VA: 0x31E3FBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x31E3FC0 Offset: 0x31E3FC0 VA: 0x31E3FC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x31E4270 Offset: 0x31E4270 VA: 0x31E4270 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x31E4278 Offset: 0x31E4278 VA: 0x31E4278 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x31E42B8 Offset: 0x31E42B8 VA: 0x31E42B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
