// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaELS_TT53ContentController : UIGachaContentBase, IUIModelDataChangeObserver // TypeDefIndex: 20616
{

	// Fields
	private UIGachaELS_TT53ContentView m_View; // 0x138
	public const uint OutputBundleId = 278039634;
	private const string m_PrizePreviewVFXKey = "TokenTowerVFX_{0}_{1}_AccountId_{2}";
	private const string m_DownloadAnimCheckEverydayKey = "ELS_TT53DownloadAnimCheckEveryday_{0}_{1}";
	public const string m_CanSkipDrawAnimKey = "ELS_TT53CanSkipDrawAnim_{0}_{1}";
	private const float m_ShowContentUIOnShowFirstFreeNoticeDelayTime = 0.5;
	private const uint m_GrowUpTime = 1;
	private uint m_SpacingDistance; // 0x140
	private bool m_ShowAvatarTransformUI; // 0x144
	private uint m_AvatarTransformID; // 0x148
	private float TimedAudioTimer; // 0x14C
	private bool TimedAudioTimerBlocked; // 0x150
	private bool TimedAudioTimerStarted; // 0x151
	private const uint FIRSTCALIBRATIONLENGTH = 45;
	private const uint THREEGACHAINTERVAL = 145;
	private const uint FOURGACHAINTERVAL = 140;
	private const uint FIVEGACHAINTERVAL = 120;
	private const int PROGRESSHEIGHTWITHTHREEITEM = 335;
	private const int PROGRESSHEIGHTWITHF0URITEM = 465;
	private const int PROGRESSHEIGHTWITHFIVEITEM = 525;
	private const int PRIVILEGEPANELBGWITHOUTITEM = 57;
	private const int PRIVILEGEPANELBGPADDING = 18;
	private const float SHOWDOWNLOADBUBBLETIME = 10;
	private const float TimedAudioTime = 20;
	private Vector3 m_AvatarTransformWithCDN; // 0x154
	private Vector3 m_AvatarTransformWithoutCDN; // 0x160
	private Vector3 m_PrivilegePanelPosWithoutCDN; // 0x16C
	private Vector3 m_PropertyBtnPosWithCDN; // 0x178
	private Vector3 m_PropertyBtnPosWithoutCDN; // 0x184
	private uint m_CurrentTokenNum; // 0x190
	private uint m_CurrentExchangingGachaID; // 0x194
	private uint m_CurrentExchangingConditionNum; // 0x198
	private uint m_LegendClothId; // 0x19C
	private GachaLegendaryInfoData m_GachaInfoData; // 0x1A0
	private GachaDesc m_GachaDesc; // 0x1A8
	private List<ResourceID> m_AnimResList; // 0x1B0
	private UIGachaBuyBtnController m_GachaBuyBtnCtrl_WithSwitch; // 0x1B8
	private UIGachaBuyBtnController m_GachaBuyBtnCtrl_NoSwitch; // 0x1C0
	private List<LegendClothPrivilege> m_PrivilegeList; // 0x1C8
	private List<UIGachaELS_TT53PrivilegeItemController> m_PrivilegeItemList; // 0x1D0
	private List<Transform> m_PrivilegeTransList; // 0x1D8
	private UINewDownloadInfoController m_PrivilegeDownloadCtrl; // 0x1E0
	private bool m_IsShowPrivilegeDownloadView; // 0x1E8
	private int m_PrivilegeDownloadIndex; // 0x1EC
	private List<Transform> m_ExtraItemTransList; // 0x1F0
	private List<Transform> m_ExtraItemPosList; // 0x1F8
	private List<ExchangedAward> m_ExtraRewardList; // 0x200
	private List<ItemTagInfo> m_LaunchTagItemList; // 0x208
	private List<UIProgressBar> m_ProgressBarList; // 0x210
	private List<UIGachaELS_TT53ExtraListItemController> m_ExtraRewardItemList; // 0x218
	private GameObject m_ProgressBarVFX; // 0x220
	private Coroutine m_ProgressCoroutine; // 0x228
	private Coroutine m_ShowBubbleCoroutine; // 0x230
	private GameObject m_TokenVfx; // 0x238
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x240
	private uint m_BundleID; // 0x248
	private uint m_TransformAfterSingleAnimDelayCall; // 0x24C
	private uint m_EndPreviewPrivilegeDelayCall; // 0x250
	private uint m_ShowContentUIOnShowFirstFreeNoticeDelayCall; // 0x254
	private Coroutine m_FirstDrawNoticeDisappearTailCoroutine; // 0x258
	private GameObject m_FristDrawNoticeDisappearTrail; // 0x260
	private GameObject m_FristDrawNoticeBtnVFX; // 0x268
	[CompilerGenerated]
	private bool <IsPreviewingPrivilege>k__BackingField; // 0x270
	private Coroutine m_DelayHideDiscountBubbleCoroutine; // 0x278
	private bool m_IsRepurchasing; // 0x280
	private UIGachaELS_TT53ContentCustomizedBackgroundController m_CustomizedBackgroundCtrl; // 0x288
	private bool m_IsHidingContentUI; // 0x290
	private bool m_IsPlayingDrawAnim; // 0x291
	private bool m_CanSkipDrawAnim; // 0x292
	private bool m_IsPlayingBGM; // 0x293

	// Properties
	public bool IsPreviewingPrivilege { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x31611B0 Offset: 0x31611B0 VA: 0x31611B0
	public bool get_IsPreviewingPrivilege() { }

	[CompilerGenerated]
	// RVA: 0x31611B8 Offset: 0x31611B8 VA: 0x31611B8
	private void set_IsPreviewingPrivilege(bool value) { }

	// RVA: 0x31611C0 Offset: 0x31611C0 VA: 0x31611C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3161274 Offset: 0x3161274 VA: 0x3161274 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x31626A4 Offset: 0x31626A4 VA: 0x31626A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3162864 Offset: 0x3162864 VA: 0x3162864 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x31628D4 Offset: 0x31628D4 VA: 0x31628D4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3162C18 Offset: 0x3162C18 VA: 0x3162C18
	private void PlayBGM() { }

	// RVA: 0x3162A5C Offset: 0x3162A5C VA: 0x3162A5C
	private void StopBGM() { }

	// RVA: 0x3162DD4 Offset: 0x3162DD4 VA: 0x3162DD4
	private void InitCustomizedBackground() { }

	// RVA: 0x3162984 Offset: 0x3162984 VA: 0x3162984
	public void HideCustomizedBackgroundVFX() { }

	// RVA: 0x3163220 Offset: 0x3163220 VA: 0x3163220
	public void ShowLoopVFX() { }

	// RVA: 0x3163318 Offset: 0x3163318 VA: 0x3163318
	private void OnShowLoopVFX() { }

	// RVA: 0x3163430 Offset: 0x3163430 VA: 0x3163430
	private void ShowContentUI(bool needPlayAnim = false) { }

	// RVA: 0x3164468 Offset: 0x3164468 VA: 0x3164468
	private void HideContentUI() { }

	// RVA: 0x3163F88 Offset: 0x3163F88 VA: 0x3163F88
	private void PlayShowContentUIAnim() { }

	// RVA: 0x3164624 Offset: 0x3164624 VA: 0x3164624
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x3164728 Offset: 0x3164728 VA: 0x3164728 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x3164790 Offset: 0x3164790 VA: 0x3164790 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x31647F8 Offset: 0x31647F8 VA: 0x31647F8
	private void RefreshPrimeShowState() { }

	// RVA: 0x3161F74 Offset: 0x3161F74 VA: 0x3161F74
	private void InitProgressBarList() { }

	// RVA: 0x31619FC Offset: 0x31619FC VA: 0x31619FC
	private void SetInitialState() { }

	// RVA: 0x3164C00 Offset: 0x3164C00 VA: 0x3164C00 Slot: 63
	public override void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x3164EB8 Offset: 0x3164EB8 VA: 0x3164EB8 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x31651A0 Offset: 0x31651A0 VA: 0x31651A0 Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x31655EC Offset: 0x31655EC VA: 0x31655EC
	private bool HasSpecialToken() { }

	// RVA: 0x3165658 Offset: 0x3165658 VA: 0x3165658
	private void RefreshProgressValue() { }

	[IteratorStateMachine]
	// RVA: 0x31659A4 Offset: 0x31659A4 VA: 0x31659A4
	private IEnumerator PlayProgressAnim(int startPoint, int endPoint) { }

	// RVA: 0x31657B0 Offset: 0x31657B0 VA: 0x31657B0
	private void SetProgressBarValue(uint tokenNum) { }

	// RVA: 0x3165A78 Offset: 0x3165A78 VA: 0x3165A78
	private void RefreshProgressBarVFX(float value) { }

	// RVA: 0x3165E00 Offset: 0x3165E00 VA: 0x3165E00
	private void RefreshCountDownLabel() { }

	// RVA: 0x3165EE8 Offset: 0x3165EE8 VA: 0x3165EE8
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x31660E4 Offset: 0x31660E4 VA: 0x31660E4
	private void SetGuaranteedDropText(UILabel label, ResourceID resID) { }

	// RVA: 0x31663D0 Offset: 0x31663D0 VA: 0x31663D0
	private void SetSymbolLabelAtlasInfo(UILabel label, ResourceID resID) { }

	// RVA: 0x316664C Offset: 0x316664C VA: 0x316664C
	private void RefreshProgressBarValueOnShowContent() { }

	// RVA: 0x31662F0 Offset: 0x31662F0 VA: 0x31662F0
	private void RefreshGuaranteedDropHighlight() { }

	// RVA: 0x3163CA0 Offset: 0x3163CA0 VA: 0x3163CA0
	private void RefreshDiscountBubble() { }

	// RVA: 0x31667D0 Offset: 0x31667D0 VA: 0x31667D0
	private void ShowDiscountBubble() { }

	// RVA: 0x3166738 Offset: 0x3166738 VA: 0x3166738
	private void HideDiscountBubble() { }

	[IteratorStateMachine]
	// RVA: 0x3166890 Offset: 0x3166890 VA: 0x3166890
	private IEnumerator DelayHideDiscountBubbleCoroutine() { }

	// RVA: 0x3166944 Offset: 0x3166944 VA: 0x3166944
	private void OnBuyBtnSwitchBtnClick() { }

	// RVA: 0x31669E4 Offset: 0x31669E4 VA: 0x31669E4
	private void RefreshLegendClothPrivilege() { }

	// RVA: 0x3166E50 Offset: 0x3166E50 VA: 0x3166E50
	private void ResetPrivilegeDownloadView() { }

	// RVA: 0x3166F58 Offset: 0x3166F58 VA: 0x3166F58
	private void ShowPrivilegeDownloadView(int index) { }

	// RVA: 0x3167274 Offset: 0x3167274 VA: 0x3167274
	public void OnPrivilegeItemClick(LegendClothPrivilege privilege, int index) { }

	// RVA: 0x3167610 Offset: 0x3167610 VA: 0x3167610
	private void OnStartPreviewPrivilege(LegendClothPrivilege privilege, int index) { }

	// RVA: 0x3167D1C Offset: 0x3167D1C VA: 0x3167D1C
	private void OnAnimEvt(string data) { }

	// RVA: 0x3165270 Offset: 0x3165270 VA: 0x3165270
	public void EndPreviewPrivilege(bool needDelay = false) { }

	// RVA: 0x3167E34 Offset: 0x3167E34 VA: 0x3167E34
	private void OnEndPreviewPrivilege(UiEmoteAnimEndContext ctx) { }

	// RVA: 0x3167490 Offset: 0x3167490 VA: 0x3167490
	private void UnSelectAllPrivilegeItem() { }

	// RVA: 0x3167B00 Offset: 0x3167B00 VA: 0x3167B00
	private void SetPrivilegeQualityBG(EInventory.RareType rare) { }

	[IteratorStateMachine]
	// RVA: 0x3167EF8 Offset: 0x3167EF8 VA: 0x3167EF8
	private IEnumerator CoRefreshDebrisGuide() { }

	// RVA: 0x3167FAC Offset: 0x3167FAC VA: 0x3167FAC
	private void RefreshDebrisGuide() { }

	// RVA: 0x31681EC Offset: 0x31681EC VA: 0x31681EC
	private void OnGuideClose() { }

	// RVA: 0x316824C Offset: 0x316824C VA: 0x316824C
	private void SetCDNTitle() { }

	// RVA: 0x3168370 Offset: 0x3168370 VA: 0x3168370
	private void SetCDNBg() { }

	// RVA: 0x31683CC Offset: 0x31683CC VA: 0x31683CC
	private void OnLegendGachaAdsClick() { }

	// RVA: 0x3168458 Offset: 0x3168458 VA: 0x3168458
	private void OnClickRewardPoolBtn() { }

	// RVA: 0x3168818 Offset: 0x3168818 VA: 0x3168818 Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x3168888 Offset: 0x3168888 VA: 0x3168888 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x31688F0 Offset: 0x31688F0 VA: 0x31688F0 Slot: 85
	public override void OnGachaSceneShowTypeChange(UIGachaSceneShowType type) { }

	// RVA: 0x3168960 Offset: 0x3168960 VA: 0x3168960
	private void OnPurchaseConfirmWndOpen() { }

	// RVA: 0x3168A28 Offset: 0x3168A28 VA: 0x3168A28 Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x3169160 Offset: 0x3169160 VA: 0x3169160 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x3169250 Offset: 0x3169250 VA: 0x3169250 Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x3169314 Offset: 0x3169314 VA: 0x3169314 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x316971C Offset: 0x316971C VA: 0x316971C Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x316A004 Offset: 0x316A004 VA: 0x316A004 Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x316A0C8 Offset: 0x316A0C8 VA: 0x316A0C8 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x3163794 Offset: 0x3163794 VA: 0x3163794
	private void TryShowDownloadBubble() { }

	// RVA: 0x316A5A0 Offset: 0x316A5A0 VA: 0x316A5A0
	private void StartShowDownloadBubbleCoroutine() { }

	// RVA: 0x316A67C Offset: 0x316A67C VA: 0x316A67C
	private void StopShowDownloadBubbleCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x316A704 Offset: 0x316A704 VA: 0x316A704
	private IEnumerator ShowDownloadBubble() { }

	// RVA: 0x316A4C8 Offset: 0x316A4C8 VA: 0x316A4C8
	private void HideExtraListItemVfx() { }

	// RVA: 0x3163634 Offset: 0x3163634 VA: 0x3163634
	private void RefreshFirstDrawFreeNotice(bool needAnimation = true) { }

	// RVA: 0x316A7B8 Offset: 0x316A7B8 VA: 0x316A7B8
	private void OnFirstFreeDrawNoticeBtnClick() { }

	// RVA: 0x3168FE0 Offset: 0x3168FE0 VA: 0x3168FE0
	public void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x316ABC0 Offset: 0x316ABC0 VA: 0x316ABC0
	private void ShowExchangeResultWnd(object[] data) { }

	// RVA: 0x316B274 Offset: 0x316B274 VA: 0x316B274
	private void OnCloseCommonRewardWindow(UiGachaOnCloseRewardpanelContext ctx) { }

	// RVA: 0x316B578 Offset: 0x316B578 VA: 0x316B578 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x316B620 Offset: 0x316B620 VA: 0x316B620
	private void OnRewardWndRepurchase() { }

	// RVA: 0x316B684 Offset: 0x316B684 VA: 0x316B684
	private void OnCancelPurchase() { }

	// RVA: 0x316B504 Offset: 0x316B504 VA: 0x316B504
	private void ResetInfoState() { }

	// RVA: 0x316B434 Offset: 0x316B434 VA: 0x316B434
	private void ShowTokenVfx() { }

	[IteratorStateMachine]
	// RVA: 0x316B8A4 Offset: 0x316B8A4 VA: 0x316B8A4
	private IEnumerator TokenVFXCoroutine() { }

	// RVA: 0x316B958 Offset: 0x316B958 VA: 0x316B958
	private void BeginPlayDrawAnim() { }

	// RVA: 0x316BD5C Offset: 0x316BD5C VA: 0x316BD5C
	private void BeginPlayPrizeDrawAnim() { }

	// RVA: 0x316AA34 Offset: 0x316AA34 VA: 0x316AA34
	private void EndPlayDrawAnim() { }

	// RVA: 0x3161DA0 Offset: 0x3161DA0 VA: 0x3161DA0
	private void InitExtraRewardItems() { }

	// RVA: 0x316C1F8 Offset: 0x316C1F8 VA: 0x316C1F8
	private void OnExchangeAnimInterfaceMaskClick() { }

	// RVA: 0x31699AC Offset: 0x31699AC VA: 0x31699AC
	private void RefreshExtraRewardList() { }

	// RVA: 0x316C390 Offset: 0x316C390 VA: 0x316C390
	private void OnShowExchangeAnim(UiGachaExchangeSucessContext ctx) { }

	// RVA: 0x316A2A8 Offset: 0x316A2A8 VA: 0x316A2A8
	private void RefreshGachaAds() { }

	// RVA: 0x3161A8C Offset: 0x3161A8C VA: 0x3161A8C
	private void InitTransList() { }

	// RVA: 0x3162288 Offset: 0x3162288 VA: 0x3162288
	private void InitPrivilgeTransList() { }

	// RVA: 0x31698BC Offset: 0x31698BC VA: 0x31698BC
	private uint GetBundleID() { }

	// RVA: 0x316C5A8 Offset: 0x316C5A8 VA: 0x316C5A8
	private void OnLegendClothGotoBtnClick() { }

	// RVA: 0x316CD40 Offset: 0x316CD40 VA: 0x316CD40
	private void OnDownloadBubbleBtnClick() { }

	// RVA: 0x316CF18 Offset: 0x316CF18 VA: 0x316CF18
	private void OnPropertyBtnClick() { }

	// RVA: 0x316D088 Offset: 0x316D088 VA: 0x316D088
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x31640C4 Offset: 0x31640C4 VA: 0x31640C4
	private void SetLaunchTagData() { }

	// RVA: 0x316251C Offset: 0x316251C VA: 0x316251C
	private void ShowLaunchTag(bool show) { }

	// RVA: 0x316B700 Offset: 0x316B700 VA: 0x316B700
	private GameObject GetTokenVfx() { }

	// RVA: 0x3162714 Offset: 0x3162714 VA: 0x3162714
	private void CancelDelayCall(bool isHiding = false) { }

	// RVA: 0x316D0F4 Offset: 0x316D0F4 VA: 0x316D0F4 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x316D1B0 Offset: 0x316D1B0 VA: 0x316D1B0 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x316D698 Offset: 0x316D698 VA: 0x316D698
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x316D940 Offset: 0x316D940 VA: 0x316D940
	private void <OnUIInit>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x316D948 Offset: 0x316D948 VA: 0x316D948
	private void <InitCustomizedBackground>b__80_0() { }

	[CompilerGenerated]
	// RVA: 0x316D950 Offset: 0x316D950 VA: 0x316D950
	private void <EndPreviewPrivilege>b__118_0() { }

	[CompilerGenerated]
	// RVA: 0x316D958 Offset: 0x316D958 VA: 0x316D958
	private void <ShowExchangeResultWnd>b__148_0() { }

	// RVA: 0x316DABC Offset: 0x316DABC VA: 0x316DABC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x316DAC4 Offset: 0x316DAC4 VA: 0x316DAC4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x316DACC Offset: 0x316DACC VA: 0x316DACC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x316DAD4 Offset: 0x316DAD4 VA: 0x316DAD4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x316DADC Offset: 0x316DADC VA: 0x316DADC
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x316DAE4 Offset: 0x316DAE4 VA: 0x316DAE4
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x316DAEC Offset: 0x316DAEC VA: 0x316DAEC
	public void <>iFixBaseProxy_InitShowOptionalDownloadInfo(List<ResourceID> P0) { }

	// RVA: 0x316DAF4 Offset: 0x316DAF4 VA: 0x316DAF4
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x316DAFC Offset: 0x316DAFC VA: 0x316DAFC
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x316DB04 Offset: 0x316DB04 VA: 0x316DB04
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x316DB0C Offset: 0x316DB0C VA: 0x316DB0C
	public void <>iFixBaseProxy_OnGachaSceneShowTypeChange(UIGachaSceneShowType P0) { }

	// RVA: 0x316DB14 Offset: 0x316DB14 VA: 0x316DB14
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x316DB1C Offset: 0x316DB1C VA: 0x316DB1C
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x316DB24 Offset: 0x316DB24 VA: 0x316DB24
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x316DB2C Offset: 0x316DB2C VA: 0x316DB2C
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x316DB34 Offset: 0x316DB34 VA: 0x316DB34
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x316DB3C Offset: 0x316DB3C VA: 0x316DB3C
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x316DB44 Offset: 0x316DB44 VA: 0x316DB44
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x316DB4C Offset: 0x316DB4C VA: 0x316DB4C
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x316DB54 Offset: 0x316DB54 VA: 0x316DB54
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20606
{

	// Fields
	public static readonly UIGachaELS_TT53ContentController.<>c <>9; // 0x0
	public static Predicate<CommonRewardItemInfo> <>9__148_1; // 0x8

	// Methods

	// RVA: 0x318BB2C Offset: 0x318BB2C VA: 0x318BB2C
	private static void .cctor() { }

	// RVA: 0x318BB90 Offset: 0x318BB90 VA: 0x318BB90
	public void .ctor() { }

	// RVA: 0x318BB98 Offset: 0x318BB98 VA: 0x318BB98
	internal bool <ShowExchangeResultWnd>b__148_1(CommonRewardItemInfo reward) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 20607
{

	// Fields
	public UILabel label; // 0x10
	public UIGachaELS_TT53ContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x318BBC4 Offset: 0x318BBC4 VA: 0x318BBC4
	public void .ctor() { }

	// RVA: 0x318BBCC Offset: 0x318BBCC VA: 0x318BBCC
	internal void <SetGuaranteedDropText>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass114_0 // TypeDefIndex: 20608
{

	// Fields
	public UIGachaELS_TT53ContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x318BEE0 Offset: 0x318BEE0 VA: 0x318BEE0
	public void .ctor() { }

	// RVA: 0x318BEE8 Offset: 0x318BEE8 VA: 0x318BEE8
	internal void <ShowPrivilegeDownloadView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass148_0 // TypeDefIndex: 20609
{

	// Fields
	public RewardWndCfg cfg; // 0x10

	// Methods

	// RVA: 0x318C08C Offset: 0x318C08C VA: 0x318C08C
	public void .ctor() { }

	// RVA: 0x318C094 Offset: 0x318C094 VA: 0x318C094
	internal void <ShowExchangeResultWnd>b__2() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass93_0 // TypeDefIndex: 20610
{

	// Fields
	public UIGachaELS_TT53ContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x318C0FC Offset: 0x318C0FC VA: 0x318C0FC
	public void .ctor() { }

	// RVA: 0x318C104 Offset: 0x318C104 VA: 0x318C104
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoRefreshDebrisGuide>d__122 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20611
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x318C454 Offset: 0x318C454 VA: 0x318C454
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x318C480 Offset: 0x318C480 VA: 0x318C480 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x318C484 Offset: 0x318C484 VA: 0x318C484 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x318C508 Offset: 0x318C508 VA: 0x318C508 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x318C510 Offset: 0x318C510 VA: 0x318C510 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x318C550 Offset: 0x318C550 VA: 0x318C550 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideDiscountBubbleCoroutine>d__110 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20612
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x318C558 Offset: 0x318C558 VA: 0x318C558
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x318C584 Offset: 0x318C584 VA: 0x318C584 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x318C588 Offset: 0x318C588 VA: 0x318C588 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x318C66C Offset: 0x318C66C VA: 0x318C66C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x318C674 Offset: 0x318C674 VA: 0x318C674 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x318C6B4 Offset: 0x318C6B4 VA: 0x318C6B4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnim>d__98 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20613
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53ContentController <>4__this; // 0x20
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
	// RVA: 0x318C6BC Offset: 0x318C6BC VA: 0x318C6BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x318C6E8 Offset: 0x318C6E8 VA: 0x318C6E8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x318C6EC Offset: 0x318C6EC VA: 0x318C6EC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x318C980 Offset: 0x318C980 VA: 0x318C980 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x318C988 Offset: 0x318C988 VA: 0x318C988 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x318C9C8 Offset: 0x318C9C8 VA: 0x318C9C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDownloadBubble>d__143 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20614
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x318C9D0 Offset: 0x318C9D0 VA: 0x318C9D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x318C9FC Offset: 0x318C9FC VA: 0x318C9FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x318CA00 Offset: 0x318CA00 VA: 0x318CA00 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x318CC2C Offset: 0x318CC2C VA: 0x318CC2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x318CC34 Offset: 0x318CC34 VA: 0x318CC34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x318CC74 Offset: 0x318CC74 VA: 0x318CC74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TokenVFXCoroutine>d__155 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20615
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaELS_TT53ContentController <>4__this; // 0x20
	private float <timeCounter>5__2; // 0x28
	private Vector3 <startPos>5__3; // 0x2C
	private Vector3 <endPos>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x318CC7C Offset: 0x318CC7C VA: 0x318CC7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x318CCA8 Offset: 0x318CCA8 VA: 0x318CCA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x318CCAC Offset: 0x318CCAC VA: 0x318CCAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x318CEA4 Offset: 0x318CEA4 VA: 0x318CEA4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x318CEAC Offset: 0x318CEAC VA: 0x318CEAC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x318CEEC Offset: 0x318CEEC VA: 0x318CEEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
