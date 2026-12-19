// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaSilverbladeContentController : UIGachaContentBase, IUIModelDataChangeObserver // TypeDefIndex: 20755
{

	// Fields
	private UIGachaSilverbladeContentView m_View; // 0x138
	private const string m_PrizePreviewVFXKey = "TokenTowerVFX_{0}_{1}_AccountId_{2}";
	private const string m_DownloadAnimCheckEverydayKey = "SilverbladeDownloadAnimCheckEveryday_{0}_{1}";
	public const string m_CanSkipDrawAnimKey = "SilverbladeCanSkipDrawAnim_{0}_{1}";
	private const string m_DrawTransitionRewardAnimEvt = "UIFX_UIEvent_Silverblade_Gacha_Reward";
	private const float m_ShowContentUIOnShowFirstFreeNoticeDelayTime = 0.5;
	private const float m_DrawTransitionFallbackTime = 6;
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
	private const float END_PREVIEW_PRIVILEGE_DELAY_TIME = 3;
	private const float LOADING_INFO_CARD_PREVIEW_TIME = 8;
	private const float UI_DISSOLVE_MAX_SAMPLE_TIME = 0.99;
	private const string ALPHA_SEPARATE_KEYWORD = "ALPHASEPERATE";
	private static readonly int s_AlphaTexID; // 0x0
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
	private List<LegendClothPrivilege> m_PrivilegeList; // 0x1B8
	private List<UIGachaSilverbladePrivilegeItemController> m_PrivilegeItemList; // 0x1C0
	private List<Transform> m_PrivilegeTransList; // 0x1C8
	private UINewDownloadInfoController m_PrivilegeDownloadCtrl; // 0x1D0
	private bool m_IsShowPrivilegeDownloadView; // 0x1D8
	private int m_PrivilegeDownloadIndex; // 0x1DC
	private List<Transform> m_ExtraItemTransList; // 0x1E0
	private List<Transform> m_ExtraItemPosList; // 0x1E8
	private List<ExchangedAward> m_ExtraRewardList; // 0x1F0
	private List<ItemTagInfo> m_LaunchTagItemList; // 0x1F8
	private List<UIProgressBar> m_ProgressBarList; // 0x200
	private List<UIGachaSilverbladeExtraListItemController> m_ExtraRewardItemList; // 0x208
	private Coroutine m_ProgressCoroutine; // 0x210
	private Coroutine m_ShowBubbleCoroutine; // 0x218
	private GameObject m_TokenVfx; // 0x220
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x228
	private uint m_BundleID; // 0x230
	private uint m_TransformAfterSingleAnimDelayCall; // 0x234
	private uint m_EndPreviewPrivilegeDelayCall; // 0x238
	private uint m_DrawTransitionDelayCall; // 0x23C
	private int m_EnterVOSoundTicket; // 0x240
	private int m_DrawVOSoundTicket; // 0x244
	private int m_DrawAnimSoundTicket; // 0x248
	private uint m_ShowContentUIOnShowFirstFreeNoticeDelayCall; // 0x24C
	private Coroutine m_FirstDrawNoticeDisappearTailCoroutine; // 0x250
	private GameObject m_FristDrawNoticeDisappearTrail; // 0x258
	private GameObject m_FristDrawNoticeBtnVFX; // 0x260
	[CompilerGenerated]
	private bool <IsPreviewingPrivilege>k__BackingField; // 0x268
	private Coroutine m_DelayHideDiscountBubbleCoroutine; // 0x270
	private bool m_IsRepurchasing; // 0x278
	private bool m_IsHidingContentUI; // 0x279
	private bool m_IsPlayingDrawAnim; // 0x27A
	private bool m_CanSkipDrawAnim; // 0x27B
	private GameObject m_GyroscopeSceneEffect; // 0x280
	private SilverbladeIdlePresentationController m_IdlePresentation; // 0x288
	private SilverbladeIdlePresentationController.DisplayState m_IdleDisplayState; // 0x290
	private bool m_NeedPlayEntryAnim; // 0x294
	private GyroVFXController m_UIDissolveGyro; // 0x298
	private VFXCreateHelper[] m_UIDissolveVFXHelpers; // 0x2A0
	private Dictionary<Material, Material> m_AlphaSeparateMaterials; // 0x2A8
	private bool m_IsGyroscopeSceneEffectHiddenByPreviewPopWindow; // 0x2B0
	private bool m_IsPreviewTemporarilyHidden; // 0x2B1
	private SilverbladeLayeredMusicPlayer m_LayeredMusicPlayer; // 0x2B8

	// Properties
	public bool IsPreviewingPrivilege { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x32317D4 Offset: 0x32317D4 VA: 0x32317D4
	public bool get_IsPreviewingPrivilege() { }

	[CompilerGenerated]
	// RVA: 0x32317DC Offset: 0x32317DC VA: 0x32317DC
	private void set_IsPreviewingPrivilege(bool value) { }

	// RVA: 0x32317E4 Offset: 0x32317E4 VA: 0x32317E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3231898 Offset: 0x3231898 VA: 0x3231898 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x32333D4 Offset: 0x32333D4 VA: 0x32333D4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3234174 Offset: 0x3234174 VA: 0x3234174 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3234688 Offset: 0x3234688 VA: 0x3234688 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x32347C4 Offset: 0x32347C4 VA: 0x32347C4
	private bool HasSilverbladeRewardWndOpen() { }

	// RVA: 0x32345AC Offset: 0x32345AC VA: 0x32345AC
	private void RestoreBuyBtnVFX() { }

	// RVA: 0x3234BC8 Offset: 0x3234BC8 VA: 0x3234BC8
	private void ShowContentUI(bool needPlayAnim = false) { }

	// RVA: 0x32359FC Offset: 0x32359FC VA: 0x32359FC
	private void HideContentUI() { }

	// RVA: 0x3235AF4 Offset: 0x3235AF4 VA: 0x3235AF4
	private void CheckCanShowPrimeAccess() { }

	// RVA: 0x3235BF8 Offset: 0x3235BF8 VA: 0x3235BF8 Slot: 88
	public override Transform GetPrimeCountDownPos() { }

	// RVA: 0x3235C60 Offset: 0x3235C60 VA: 0x3235C60 Slot: 89
	public override Transform GetNoPrimeTipsTrans() { }

	// RVA: 0x3235CC8 Offset: 0x3235CC8 VA: 0x3235CC8
	private void RefreshPrimeShowState() { }

	// RVA: 0x3232BA4 Offset: 0x3232BA4 VA: 0x3232BA4
	private void InitProgressBarList() { }

	// RVA: 0x3232054 Offset: 0x3232054 VA: 0x3232054
	private void SetInitialState() { }

	// RVA: 0x32361B8 Offset: 0x32361B8 VA: 0x32361B8 Slot: 63
	public override void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x3236478 Offset: 0x3236478 VA: 0x3236478 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x3236628 Offset: 0x3236628 VA: 0x3236628 Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x3236A44 Offset: 0x3236A44 VA: 0x3236A44 Slot: 66
	public override void OnRecoverPreview() { }

	// RVA: 0x3236EE4 Offset: 0x3236EE4 VA: 0x3236EE4
	private bool HasSpecialToken() { }

	// RVA: 0x3236F50 Offset: 0x3236F50 VA: 0x3236F50
	private bool HasBigPrizeInResult(GachaResultInfo info) { }

	// RVA: 0x3237080 Offset: 0x3237080 VA: 0x3237080
	private void RefreshProgressValue() { }

	[IteratorStateMachine]
	// RVA: 0x32373F8 Offset: 0x32373F8 VA: 0x32373F8
	private IEnumerator PlayProgressAnim(int startPoint, int endPoint) { }

	// RVA: 0x32371D8 Offset: 0x32371D8 VA: 0x32371D8
	private void SetProgressBarValue(uint tokenNum) { }

	// RVA: 0x32374F4 Offset: 0x32374F4 VA: 0x32374F4
	private void RefreshProgressBarVFX(float value) { }

	// RVA: 0x3237564 Offset: 0x3237564 VA: 0x3237564
	private void RefreshCountDownLabel() { }

	// RVA: 0x323764C Offset: 0x323764C VA: 0x323764C
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x3237848 Offset: 0x3237848 VA: 0x3237848
	private void SetGuaranteedDropText(UILabel label, ResourceID resID) { }

	// RVA: 0x3237B3C Offset: 0x3237B3C VA: 0x3237B3C
	private void SetSymbolLabelAtlasInfo(UILabel label, ResourceID resID) { }

	// RVA: 0x3237DB8 Offset: 0x3237DB8 VA: 0x3237DB8
	private void RefreshProgressBarValueOnShowContent() { }

	// RVA: 0x3237A54 Offset: 0x3237A54 VA: 0x3237A54
	private void RefreshGuaranteedDropHighlight() { }

	// RVA: 0x323535C Offset: 0x323535C VA: 0x323535C
	private void RefreshDiscountBubble() { }

	// RVA: 0x3237F3C Offset: 0x3237F3C VA: 0x3237F3C
	private void ShowDiscountBubble() { }

	// RVA: 0x3237EA4 Offset: 0x3237EA4 VA: 0x3237EA4
	private void HideDiscountBubble() { }

	[IteratorStateMachine]
	// RVA: 0x3237FFC Offset: 0x3237FFC VA: 0x3237FFC
	private IEnumerator DelayHideDiscountBubbleCoroutine() { }

	// RVA: 0x32380D8 Offset: 0x32380D8 VA: 0x32380D8
	private void OnBuyBtnPopMenuOpened() { }

	// RVA: 0x3238284 Offset: 0x3238284 VA: 0x3238284
	private void RefreshLegendClothPrivilege() { }

	// RVA: 0x32386F4 Offset: 0x32386F4 VA: 0x32386F4
	private void ResetPrivilegeDownloadView() { }

	// RVA: 0x32387FC Offset: 0x32387FC VA: 0x32387FC
	private void ShowPrivilegeDownloadView(int index) { }

	// RVA: 0x3238B20 Offset: 0x3238B20 VA: 0x3238B20
	public void OnPrivilegeItemClick(LegendClothPrivilege privilege, int index) { }

	// RVA: 0x3239064 Offset: 0x3239064 VA: 0x3239064
	private void OnStartPreviewPrivilege(LegendClothPrivilege privilege, int index) { }

	// RVA: 0x3239588 Offset: 0x3239588 VA: 0x3239588
	private void OnAnimEvt(string data) { }

	// RVA: 0x3233690 Offset: 0x3233690 VA: 0x3233690
	private void SetPreviewMaskActive(bool active) { }

	// RVA: 0x32397A8 Offset: 0x32397A8 VA: 0x32397A8
	private void OnPreviewMaskBtnClick() { }

	// RVA: 0x323670C Offset: 0x323670C VA: 0x323670C
	public void EndPreviewPrivilege(bool needDelay = false, float delayTime = 3) { }

	// RVA: 0x3239A70 Offset: 0x3239A70 VA: 0x3239A70
	private void OnEndPreviewPrivilege(UiEmoteAnimEndContext ctx) { }

	// RVA: 0x3238D80 Offset: 0x3238D80 VA: 0x3238D80
	private void UnSelectAllPrivilegeItem() { }

	// RVA: 0x3239478 Offset: 0x3239478 VA: 0x3239478
	private void SetPrivilegeQualityBG(EInventory.RareType rare) { }

	[IteratorStateMachine]
	// RVA: 0x3239B38 Offset: 0x3239B38 VA: 0x3239B38
	private IEnumerator CoRefreshDebrisGuide() { }

	// RVA: 0x3239C14 Offset: 0x3239C14 VA: 0x3239C14
	private void RefreshDebrisGuide() { }

	// RVA: 0x3239E54 Offset: 0x3239E54 VA: 0x3239E54
	private void OnGuideClose() { }

	// RVA: 0x3239EB4 Offset: 0x3239EB4 VA: 0x3239EB4
	private void SetCDNTitle() { }

	// RVA: 0x3239FD8 Offset: 0x3239FD8 VA: 0x3239FD8
	private void SetSecondCDNTitle() { }

	// RVA: 0x323A1F4 Offset: 0x323A1F4 VA: 0x323A1F4
	private void SetCDNBg() { }

	// RVA: 0x323A250 Offset: 0x323A250 VA: 0x323A250
	private void OnLegendGachaAdsClick() { }

	// RVA: 0x323A2DC Offset: 0x323A2DC VA: 0x323A2DC
	private void OnClickRewardPoolBtn() { }

	// RVA: 0x323A69C Offset: 0x323A69C VA: 0x323A69C Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x323A70C Offset: 0x323A70C VA: 0x323A70C Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x323A774 Offset: 0x323A774 VA: 0x323A774 Slot: 85
	public override void OnGachaSceneShowTypeChange(UIGachaSceneShowType type) { }

	// RVA: 0x323A7E4 Offset: 0x323A7E4 VA: 0x323A7E4
	private void OnPurchaseConfirmWndOpen() { }

	// RVA: 0x323A8A4 Offset: 0x323A8A4 VA: 0x323A8A4 Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x323B584 Offset: 0x323B584 VA: 0x323B584 Slot: 73
	public override void OnSkipAnim() { }

	// RVA: 0x323B88C Offset: 0x323B88C VA: 0x323B88C Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x323B950 Offset: 0x323B950 VA: 0x323B950 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x323BD58 Offset: 0x323BD58 VA: 0x323BD58 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x323C3F8 Offset: 0x323C3F8 VA: 0x323C3F8 Slot: 70
	public override void RefreshBuyBtnState() { }

	// RVA: 0x323C4B8 Offset: 0x323C4B8 VA: 0x323C4B8 Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x323C6C4 Offset: 0x323C6C4 VA: 0x323C6C4 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x32320FC Offset: 0x32320FC VA: 0x32320FC
	private void InitUIDissolveGyro() { }

	// RVA: 0x323CE14 Offset: 0x323CE14 VA: 0x323CE14
	private void InitUIDissolveVFXHelpers() { }

	// RVA: 0x323347C Offset: 0x323347C VA: 0x323347C
	private void ReleaseUIDissolveVFXHelpers() { }

	// RVA: 0x323D188 Offset: 0x323D188 VA: 0x323D188
	private void OnUIDissolveVFXCreated(VFXCreateHelper helper) { }

	// RVA: 0x323CD38 Offset: 0x323CD38 VA: 0x323CD38
	private void ResetUIDissolvePose() { }

	// RVA: 0x3234534 Offset: 0x3234534 VA: 0x3234534
	private void ResetIdleDisplayState() { }

	// RVA: 0x32322F0 Offset: 0x32322F0 VA: 0x32322F0
	private void ApplyAtlasAlphaToDissolveSprites() { }

	// RVA: 0x3233E18 Offset: 0x3233E18 VA: 0x3233E18
	private void ReleaseAlphaSeparateMaterials() { }

	// RVA: 0x3236AE8 Offset: 0x3236AE8 VA: 0x3236AE8
	private void ShowGyroscopeSceneEffect() { }

	// RVA: 0x3234A2C Offset: 0x3234A2C VA: 0x3234A2C
	public void RefreshIdlePlaybackState() { }

	// RVA: 0x32398B0 Offset: 0x32398B0 VA: 0x32398B0
	private bool CanInteractWithPreview() { }

	// RVA: 0x323D278 Offset: 0x323D278 VA: 0x323D278
	private void ConfigureGyroscopeSceneEffectCameraLayering() { }

	// RVA: 0x32337D0 Offset: 0x32337D0 VA: 0x32337D0
	private void DestroyGyroscopeSceneEffect() { }

	// RVA: 0x323D76C Offset: 0x323D76C VA: 0x323D76C
	private void PlayLayeredMusic() { }

	// RVA: 0x3233B24 Offset: 0x3233B24 VA: 0x3233B24
	private void StopLayeredMusic(bool restoreBGM) { }

	// RVA: 0x32360D0 Offset: 0x32360D0 VA: 0x32360D0
	private void RefreshLookChangeUI(SilverbladeIdlePresentationController.DisplayState state) { }

	// RVA: 0x3238F00 Offset: 0x3238F00 VA: 0x3238F00
	private void SetGachaBgEffectVisible(bool visible) { }

	// RVA: 0x323D918 Offset: 0x323D918 VA: 0x323D918
	public void HideGyroscopeSceneEffectForPreviewPopWindow() { }

	// RVA: 0x323D980 Offset: 0x323D980 VA: 0x323D980
	public void RecoverGyroscopeSceneEffectAfterPreviewPopWindow() { }

	// RVA: 0x3234DD0 Offset: 0x3234DD0 VA: 0x3234DD0
	private void TryShowDownloadBubble() { }

	// RVA: 0x323DB18 Offset: 0x323DB18 VA: 0x323DB18
	private void StartShowDownloadBubbleCoroutine() { }

	// RVA: 0x3239500 Offset: 0x3239500 VA: 0x3239500
	private void StopShowDownloadBubbleCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x323DBF4 Offset: 0x323DBF4 VA: 0x323DBF4
	private IEnumerator ShowDownloadBubble() { }

	// RVA: 0x323CAF0 Offset: 0x323CAF0 VA: 0x323CAF0
	private void HideExtraListItemVfx() { }

	// RVA: 0x323DD50 Offset: 0x323DD50 VA: 0x323DD50
	private bool ShouldShowFirstDrawFreeNotice() { }

	// RVA: 0x3234D1C Offset: 0x3234D1C VA: 0x3234D1C
	private void RefreshFirstDrawFreeNotice(bool needAnimation = true) { }

	// RVA: 0x323DE7C Offset: 0x323DE7C VA: 0x323DE7C
	private void OnFirstFreeDrawNoticeBtnClick() { }

	// RVA: 0x323B67C Offset: 0x323B67C VA: 0x323B67C
	public void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x323E2CC Offset: 0x323E2CC VA: 0x323E2CC
	private void ShowExchangeResultWnd(object[] data) { }

	// RVA: 0x323E590 Offset: 0x323E590 VA: 0x323E590
	private void OnCloseCommonRewardWindow(UiGachaOnCloseRewardpanelContext ctx) { }

	// RVA: 0x323E898 Offset: 0x323E898 VA: 0x323E898 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x323E9C0 Offset: 0x323E9C0 VA: 0x323E9C0
	private void OnRewardWndRepurchase() { }

	// RVA: 0x323EA24 Offset: 0x323EA24 VA: 0x323EA24
	private void OnCancelPurchase() { }

	// RVA: 0x323E824 Offset: 0x323E824 VA: 0x323E824
	private void ResetInfoState() { }

	// RVA: 0x323E754 Offset: 0x323E754 VA: 0x323E754
	private void ShowTokenVfx() { }

	[IteratorStateMachine]
	// RVA: 0x323EC50 Offset: 0x323EC50 VA: 0x323EC50
	private IEnumerator TokenVFXCoroutine() { }

	// RVA: 0x323B220 Offset: 0x323B220 VA: 0x323B220
	private void BeginPlayDrawAnim() { }

	// RVA: 0x323AE78 Offset: 0x323AE78 VA: 0x323AE78
	private void BeginPlayPrizeDrawAnim(bool hasBigPrize) { }

	// RVA: 0x323E130 Offset: 0x323E130 VA: 0x323E130
	private void EndPlayDrawAnim() { }

	// RVA: 0x323ED2C Offset: 0x323ED2C VA: 0x323ED2C
	private void PlayDrawTransitionAnim(bool hasBigPrize) { }

	// RVA: 0x323F1F4 Offset: 0x323F1F4 VA: 0x323F1F4
	private void OnDrawTransitionAnimEnd() { }

	// RVA: 0x323972C Offset: 0x323972C VA: 0x323972C
	private void OnDrawTransitionRewardAnimEvt() { }

	// RVA: 0x323F064 Offset: 0x323F064 VA: 0x323F064
	private void StopDrawTransitionAnim() { }

	// RVA: 0x3233D5C Offset: 0x3233D5C VA: 0x3233D5C
	private void CancelDrawTransitionDelayCall() { }

	// RVA: 0x32342BC Offset: 0x32342BC VA: 0x32342BC
	private void InterruptDrawTransitionAnim() { }

	// RVA: 0x323CBC4 Offset: 0x323CBC4 VA: 0x323CBC4
	private void PlayEnterVO() { }

	// RVA: 0x3234330 Offset: 0x3234330 VA: 0x3234330
	private void StopEnterVO() { }

	// RVA: 0x323EFA0 Offset: 0x323EFA0 VA: 0x323EFA0
	private void PlayDrawVO(ResourceID voID) { }

	// RVA: 0x32343DC Offset: 0x32343DC VA: 0x32343DC
	private void StopDrawVO() { }

	// RVA: 0x323F0FC Offset: 0x323F0FC VA: 0x323F0FC
	private void PlayDrawAnimSound() { }

	// RVA: 0x3234488 Offset: 0x3234488 VA: 0x3234488
	private void StopDrawAnimSound() { }

	// RVA: 0x32329D0 Offset: 0x32329D0 VA: 0x32329D0
	private void InitExtraRewardItems() { }

	// RVA: 0x323F28C Offset: 0x323F28C VA: 0x323F28C
	private void OnExchangeAnimInterfaceMaskClick() { }

	// RVA: 0x323BFD8 Offset: 0x323BFD8 VA: 0x323BFD8
	private void RefreshExtraRewardList() { }

	// RVA: 0x323F4FC Offset: 0x323F4FC VA: 0x323F4FC
	private void OnShowExchangeAnim(UiGachaExchangeSucessContext ctx) { }

	// RVA: 0x323C8D0 Offset: 0x323C8D0 VA: 0x323C8D0
	private void RefreshGachaAds() { }

	// RVA: 0x32326BC Offset: 0x32326BC VA: 0x32326BC
	private void InitTransList() { }

	// RVA: 0x3232EB8 Offset: 0x3232EB8 VA: 0x3232EB8
	private void InitPrivilgeTransList() { }

	// RVA: 0x323BEE8 Offset: 0x323BEE8 VA: 0x323BEE8
	private uint GetBundleID() { }

	// RVA: 0x323F714 Offset: 0x323F714 VA: 0x323F714
	private void OnLegendClothGotoBtnClick() { }

	// RVA: 0x323FEAC Offset: 0x323FEAC VA: 0x323FEAC
	private void OnDownloadBubbleBtnClick() { }

	// RVA: 0x3240084 Offset: 0x3240084 VA: 0x3240084
	private void OnPropertyBtnClick() { }

	// RVA: 0x32401F4 Offset: 0x32401F4 VA: 0x32401F4
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x3235658 Offset: 0x3235658 VA: 0x3235658
	private void SetLaunchTagData() { }

	// RVA: 0x323324C Offset: 0x323324C VA: 0x323324C
	private void ShowLaunchTag(bool show) { }

	// RVA: 0x323EAAC Offset: 0x323EAAC VA: 0x323EAAC
	private GameObject GetTokenVfx() { }

	// RVA: 0x3234024 Offset: 0x3234024 VA: 0x3234024
	private void CancelDelayCall(bool isHiding = false) { }

	// RVA: 0x3240260 Offset: 0x3240260 VA: 0x3240260 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x324031C Offset: 0x324031C VA: 0x324031C Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3240808 Offset: 0x3240808 VA: 0x3240808
	public void .ctor() { }

	// RVA: 0x3240B04 Offset: 0x3240B04 VA: 0x3240B04
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3240B78 Offset: 0x3240B78 VA: 0x3240B78
	private void <OnUIInit>b__89_0() { }

	[CompilerGenerated]
	// RVA: 0x3240B84 Offset: 0x3240B84 VA: 0x3240B84
	private void <EndPreviewPrivilege>b__132_0() { }

	[CompilerGenerated]
	// RVA: 0x3240B90 Offset: 0x3240B90 VA: 0x3240B90
	private void <ShowExchangeResultWnd>b__184_0() { }

	// RVA: 0x3240CF4 Offset: 0x3240CF4 VA: 0x3240CF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3240CFC Offset: 0x3240CFC VA: 0x3240CFC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3240D04 Offset: 0x3240D04 VA: 0x3240D04
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3240D0C Offset: 0x3240D0C VA: 0x3240D0C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3240D14 Offset: 0x3240D14 VA: 0x3240D14
	public Transform <>iFixBaseProxy_GetPrimeCountDownPos() { }

	// RVA: 0x3240D1C Offset: 0x3240D1C VA: 0x3240D1C
	public Transform <>iFixBaseProxy_GetNoPrimeTipsTrans() { }

	// RVA: 0x3240D24 Offset: 0x3240D24 VA: 0x3240D24
	public void <>iFixBaseProxy_InitShowOptionalDownloadInfo(List<ResourceID> P0) { }

	// RVA: 0x3240D2C Offset: 0x3240D2C VA: 0x3240D2C
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x3240D34 Offset: 0x3240D34 VA: 0x3240D34
	public void <>iFixBaseProxy_OnRecoverPreview() { }

	// RVA: 0x3240D3C Offset: 0x3240D3C VA: 0x3240D3C
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x3240D44 Offset: 0x3240D44 VA: 0x3240D44
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x3240D4C Offset: 0x3240D4C VA: 0x3240D4C
	public void <>iFixBaseProxy_OnGachaSceneShowTypeChange(UIGachaSceneShowType P0) { }

	// RVA: 0x3240D54 Offset: 0x3240D54 VA: 0x3240D54
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x3240D5C Offset: 0x3240D5C VA: 0x3240D5C
	public void <>iFixBaseProxy_OnSkipAnim() { }

	// RVA: 0x3240D64 Offset: 0x3240D64 VA: 0x3240D64
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x3240D6C Offset: 0x3240D6C VA: 0x3240D6C
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x3240D74 Offset: 0x3240D74 VA: 0x3240D74
	public void <>iFixBaseProxy_RefreshBuyBtnState() { }

	// RVA: 0x3240D7C Offset: 0x3240D7C VA: 0x3240D7C
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x3240D84 Offset: 0x3240D84 VA: 0x3240D84
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x3240D8C Offset: 0x3240D8C VA: 0x3240D8C
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x3240D94 Offset: 0x3240D94 VA: 0x3240D94
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x3240D9C Offset: 0x3240D9C VA: 0x3240D9C
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 20747
{

	// Fields
	public UIGachaSilverbladeContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x3236470 Offset: 0x3236470 VA: 0x3236470
	public void .ctor() { }

	// RVA: 0x3240DA4 Offset: 0x3240DA4 VA: 0x3240DA4
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass115_0 // TypeDefIndex: 20748
{

	// Fields
	public UILabel label; // 0x10
	public UIGachaSilverbladeContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x3237B34 Offset: 0x3237B34 VA: 0x3237B34
	public void .ctor() { }

	// RVA: 0x3241148 Offset: 0x3241148 VA: 0x3241148
	internal void <SetGuaranteedDropText>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass126_0 // TypeDefIndex: 20749
{

	// Fields
	public UIGachaSilverbladeContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x3238B18 Offset: 0x3238B18 VA: 0x3238B18
	public void .ctor() { }

	// RVA: 0x324145C Offset: 0x324145C VA: 0x324145C
	internal void <ShowPrivilegeDownloadView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoRefreshDebrisGuide>d__136 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20750
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3239BE8 Offset: 0x3239BE8 VA: 0x3239BE8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3241600 Offset: 0x3241600 VA: 0x3241600 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3241604 Offset: 0x3241604 VA: 0x3241604 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3241684 Offset: 0x3241684 VA: 0x3241684 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x324168C Offset: 0x324168C VA: 0x324168C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x32416CC Offset: 0x32416CC VA: 0x32416CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideDiscountBubbleCoroutine>d__122 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20751
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x32380AC Offset: 0x32380AC VA: 0x32380AC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x32416D4 Offset: 0x32416D4 VA: 0x32416D4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x32416D8 Offset: 0x32416D8 VA: 0x32416D8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x32417BC Offset: 0x32417BC VA: 0x32417BC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x32417C4 Offset: 0x32417C4 VA: 0x32417C4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3241804 Offset: 0x3241804 VA: 0x3241804 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnim>d__110 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20752
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeContentController <>4__this; // 0x20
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
	// RVA: 0x32374C8 Offset: 0x32374C8 VA: 0x32374C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x324180C Offset: 0x324180C VA: 0x324180C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3241810 Offset: 0x3241810 VA: 0x3241810 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3241AF4 Offset: 0x3241AF4 VA: 0x3241AF4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3241AFC Offset: 0x3241AFC VA: 0x3241AFC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3241B3C Offset: 0x3241B3C VA: 0x3241B3C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDownloadBubble>d__178 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20753
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x323DCA4 Offset: 0x323DCA4 VA: 0x323DCA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3241B44 Offset: 0x3241B44 VA: 0x3241B44 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3241B48 Offset: 0x3241B48 VA: 0x3241B48 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3241D74 Offset: 0x3241D74 VA: 0x3241D74 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3241D7C Offset: 0x3241D7C VA: 0x3241D7C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3241DBC Offset: 0x3241DBC VA: 0x3241DBC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TokenVFXCoroutine>d__191 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20754
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaSilverbladeContentController <>4__this; // 0x20
	private float <timeCounter>5__2; // 0x28
	private Vector3 <startPos>5__3; // 0x2C
	private Vector3 <endPos>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x323ED00 Offset: 0x323ED00 VA: 0x323ED00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3241DC4 Offset: 0x3241DC4 VA: 0x3241DC4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3241DC8 Offset: 0x3241DC8 VA: 0x3241DC8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3241FC0 Offset: 0x3241FC0 VA: 0x3241FC0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3241FC8 Offset: 0x3241FC8 VA: 0x3241FC8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3242008 Offset: 0x3242008 VA: 0x3242008 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
