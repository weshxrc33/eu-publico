// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaNB2ContentController : UIGachaContentBase, IUIModelDataChangeObserver // TypeDefIndex: 14676
{

	// Fields
	private UIGachaNB2ContentView m_View; // 0x138
	public const uint OutputBundleId = 282558546;
	public const uint OutputTransformerId = 282151803;
	public const string OutputBundleHackShareCDN = "OB50/CSH/2NBLR_SHARE.jpg";
	private const string m_PrizePreviewVFXKey = "TokenTowerVFX_{0}_{1}_AccountId_{2}";
	private const string m_NB2FirstFreeDrawKey = "NB2FirstFreeDraw_{0}_{1}";
	private const string m_NB2DownloadAnimCheckEverydayKey = "NB2DownloadAnimCheckEveryday_{0}_{1}";
	private const uint m_GrowUpTime = 1;
	private uint m_SpacingDistance; // 0x140
	private bool m_ShowAvatarTransformUI; // 0x144
	private uint m_AvatarTransformID; // 0x148
	private float TimedAudioTimer; // 0x14C
	private bool TimedAudioTimerBlocked; // 0x150
	private bool TimedAudioTimerStarted; // 0x151
	private bool m_IsContentHidden; // 0x152
	private int m_TimedAudioSoundTicket; // 0x154
	private Coroutine m_TimedAudioSoundTicketCoroutine; // 0x158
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
	private Vector3 m_AvatarTransformWithCDN; // 0x160
	private Vector3 m_AvatarTransformWithoutCDN; // 0x16C
	private Vector3 m_PrivilegePanelPosWithoutCDN; // 0x178
	private Vector3 m_PropertyBtnPosWithCDN; // 0x184
	private Vector3 m_PropertyBtnPosWithoutCDN; // 0x190
	private uint m_CurrentTokenNum; // 0x19C
	private uint m_CurrentExchangingGachaID; // 0x1A0
	private uint m_CurrentExchangingConditionNum; // 0x1A4
	private uint m_LegendClothId; // 0x1A8
	private GachaLegendaryInfoData m_GachaInfoData; // 0x1B0
	private GameObject m_DrawAnim1; // 0x1B8
	private GameObject m_DrawAnim2; // 0x1C0
	private GachaDesc m_GachaDesc; // 0x1C8
	private List<ResourceID> m_AnimResList; // 0x1D0
	private List<Transform> m_ExtraItemTransList; // 0x1D8
	private List<Transform> m_ExtraItemPosList; // 0x1E0
	private List<ExchangedAward> m_ExtraRewardList; // 0x1E8
	private List<ItemTagInfo> m_LaunchTagItemList; // 0x1F0
	private List<UIProgressBar> m_ProgressBarList; // 0x1F8
	private List<UIGachaNB2ExtraListItemController> m_ExtraRewardItemList; // 0x200
	private Coroutine m_ProgressCoroutine; // 0x208
	private Coroutine m_ShowBubbleCoroutine; // 0x210
	private GameObject m_TokenVfx; // 0x218
	private UILaunchTagFrameController m_LaunchTagCtrl; // 0x220
	private uint m_BundleID; // 0x228
	private uint m_TransformAfterSingleAnimDelayCall; // 0x22C
	private bool m_HasShownRewardWnd; // 0x230

	// Methods

	// RVA: 0x16810FC Offset: 0x16810FC VA: 0x16810FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x16811A8 Offset: 0x16811A8 VA: 0x16811A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1681F30 Offset: 0x1681F30 VA: 0x1681F30
	private void InitProgressBarList() { }

	// RVA: 0x16818D4 Offset: 0x16818D4 VA: 0x16818D4
	private void SetInitialState() { }

	// RVA: 0x1682410 Offset: 0x1682410 VA: 0x1682410 Slot: 63
	public override void InitShowOptionalDownloadInfo(List<ResourceID> resList) { }

	// RVA: 0x16826C0 Offset: 0x16826C0 VA: 0x16826C0 Slot: 59
	protected override void InitGachaContentBuyBtn() { }

	// RVA: 0x16827D4 Offset: 0x16827D4 VA: 0x16827D4 Slot: 65
	public override void OnTempHidePreview() { }

	// RVA: 0x168290C Offset: 0x168290C VA: 0x168290C
	private bool HasSpecialToken() { }

	// RVA: 0x1682970 Offset: 0x1682970 VA: 0x1682970
	public void PlayLengendaryAnim(string anim) { }

	// RVA: 0x1682A38 Offset: 0x1682A38 VA: 0x1682A38
	private void RefreshProgressValue() { }

	[IteratorStateMachine]
	// RVA: 0x1682CC4 Offset: 0x1682CC4 VA: 0x1682CC4
	private IEnumerator PlayProgressAnim(int startPoint, int endPoint) { }

	// RVA: 0x1682B88 Offset: 0x1682B88 VA: 0x1682B88
	private void SetProgressBarValue(uint tokenNum) { }

	// RVA: 0x1682D90 Offset: 0x1682D90 VA: 0x1682D90
	private void OnLuckProgressClick() { }

	// RVA: 0x1682DE4 Offset: 0x1682DE4 VA: 0x1682DE4
	private void RefreshCountDownLabel() { }

	// RVA: 0x1682EC4 Offset: 0x1682EC4 VA: 0x1682EC4
	private void RefreshGuaranteedDrop() { }

	// RVA: 0x168301C Offset: 0x168301C VA: 0x168301C
	private void SetGuaranteedDropText(UILabel label, ResourceID resID) { }

	// RVA: 0x1683264 Offset: 0x1683264 VA: 0x1683264
	private void SetSymbolLabelAtlasInfo(UILabel label, ResourceID resID) { }

	// RVA: 0x1683210 Offset: 0x1683210 VA: 0x1683210
	private void SetGuaranteedDropCDNBg() { }

	// RVA: 0x16834D8 Offset: 0x16834D8 VA: 0x16834D8
	private void RefreshProgressBarValueOnShowContent() { }

	// RVA: 0x16835BC Offset: 0x16835BC VA: 0x16835BC
	private void RefreshLegendClothPrivilege() { }

	// RVA: 0x1683628 Offset: 0x1683628 VA: 0x1683628
	private void SetPrivilegePreviewPanelCDNBg(int privilegeCount) { }

	// RVA: 0x1683684 Offset: 0x1683684 VA: 0x1683684
	private void SetPrivilegePreviewGotoText() { }

	// RVA: 0x16836D8 Offset: 0x16836D8 VA: 0x16836D8
	public void OnPrivilegeItemClick(LegendClothPrivilege privilege) { }

	// RVA: 0x1683844 Offset: 0x1683844 VA: 0x1683844
	private void OnStartPreviewPrivilege(LegendClothPrivilege privilege) { }

	// RVA: 0x16838F4 Offset: 0x16838F4 VA: 0x16838F4
	private void OnAnimEvt(string data) { }

	// RVA: 0x16846D0 Offset: 0x16846D0 VA: 0x16846D0
	public void ReplayDrawAnim2() { }

	// RVA: 0x1684490 Offset: 0x1684490 VA: 0x1684490
	private ResourceID GetResourceIDWithCurrentSuffix(string voiceResIdStr) { }

	// RVA: 0x1684590 Offset: 0x1684590 VA: 0x1684590
	private void PlayTimedAudioVoice(ResourceID voiceID) { }

	[IteratorStateMachine]
	// RVA: 0x16849B8 Offset: 0x16849B8 VA: 0x16849B8
	private IEnumerator ClearTimedAudioSoundTicket(float clipLength) { }

	// RVA: 0x16848F0 Offset: 0x16848F0 VA: 0x16848F0
	private void StopTimedAudioVoice() { }

	// RVA: 0x1684A7C Offset: 0x1684A7C VA: 0x1684A7C
	private void StopTimedAudioPlayback() { }

	// RVA: 0x1684AE8 Offset: 0x1684AE8 VA: 0x1684AE8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1684BA0 Offset: 0x1684BA0 VA: 0x1684BA0
	private void Update() { }

	// RVA: 0x1684C20 Offset: 0x1684C20 VA: 0x1684C20
	private void OnEndPreviewPrivilegeInActive(UiEmoteAnimEndContext ctx) { }

	// RVA: 0x16828B8 Offset: 0x16828B8 VA: 0x16828B8
	private void OnEndPreviewPrivilege() { }

	// RVA: 0x16838A0 Offset: 0x16838A0 VA: 0x16838A0
	private void UnSelectAllPrivilegeItem() { }

	// RVA: 0x1684C7C Offset: 0x1684C7C VA: 0x1684C7C
	private void SetPrivilegeQualityBG(EInventory.RareType rare) { }

	[IteratorStateMachine]
	// RVA: 0x1684CD8 Offset: 0x1684CD8 VA: 0x1684CD8
	private IEnumerator CoRefreshDebrisGuide() { }

	// RVA: 0x1684D84 Offset: 0x1684D84 VA: 0x1684D84
	private void RefreshDebrisGuide() { }

	// RVA: 0x1684FBC Offset: 0x1684FBC VA: 0x1684FBC
	private void OnGuideClose() { }

	// RVA: 0x1685014 Offset: 0x1685014 VA: 0x1685014
	private void SetCDNTitle() { }

	// RVA: 0x1685130 Offset: 0x1685130 VA: 0x1685130
	private void SetCDNBg() { }

	// RVA: 0x16853E0 Offset: 0x16853E0 VA: 0x16853E0
	private void OnLegendGachaAdsClick() { }

	// RVA: 0x1685464 Offset: 0x1685464 VA: 0x1685464
	private void OnClickRewardPoolBtn() { }

	// RVA: 0x168581C Offset: 0x168581C VA: 0x168581C Slot: 78
	public override UIWidget GetPreviewSceneBorder(uint gachaID) { }

	// RVA: 0x1685884 Offset: 0x1685884 VA: 0x1685884 Slot: 79
	public override FrontendPreviewType GetFrontendPreviewType(uint gachaID) { }

	// RVA: 0x16858E4 Offset: 0x16858E4 VA: 0x16858E4 Slot: 85
	public override void OnGachaSceneShowTypeChange(UIGachaSceneShowType type) { }

	// RVA: 0x16859D8 Offset: 0x16859D8 VA: 0x16859D8
	private void DestoryDrawAnim() { }

	// RVA: 0x1685A2C Offset: 0x1685A2C VA: 0x1685A2C Slot: 71
	public override void OnPurchaseResult(bool isSuccess) { }

	// RVA: 0x1686B30 Offset: 0x1686B30 VA: 0x1686B30
	private void OnSkipBtnClick() { }

	// RVA: 0x1686E34 Offset: 0x1686E34 VA: 0x1686E34 Slot: 61
	protected override void BeforeNavigationToGachaReward() { }

	// RVA: 0x1686EF0 Offset: 0x1686EF0 VA: 0x1686EF0 Slot: 62
	protected override void OnNavigationToGachaReward(uint itemId) { }

	// RVA: 0x16872F0 Offset: 0x16872F0 VA: 0x16872F0 Slot: 60
	protected override void OnRefreshUIView() { }

	// RVA: 0x168797C Offset: 0x168797C VA: 0x168797C Slot: 67
	public override void OnHideContent() { }

	// RVA: 0x1687AB4 Offset: 0x1687AB4 VA: 0x1687AB4 Slot: 68
	public override void OnShowContent() { }

	// RVA: 0x168834C Offset: 0x168834C VA: 0x168834C
	private void TryShowDownloadBubble() { }

	// RVA: 0x1688850 Offset: 0x1688850 VA: 0x1688850
	private void StartShowDownloadBubbleCoroutine() { }

	// RVA: 0x168891C Offset: 0x168891C VA: 0x168891C
	private void StopShowDownloadBubbleCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x168899C Offset: 0x168899C VA: 0x168899C
	private IEnumerator ShowDownloadBubble() { }

	// RVA: 0x1688048 Offset: 0x1688048 VA: 0x1688048
	private void HideExtraListItemVfx() { }

	// RVA: 0x1688118 Offset: 0x1688118 VA: 0x1688118
	private void TryShowFirstDrawFreeNotice() { }

	// RVA: 0x1688A48 Offset: 0x1688A48 VA: 0x1688A48
	public void PauseAnim() { }

	// RVA: 0x1688AB4 Offset: 0x1688AB4 VA: 0x1688AB4
	public void ResumeAnim() { }

	// RVA: 0x1684324 Offset: 0x1684324 VA: 0x1684324
	public void ShowDrawResult(UIModelGacha.GachaDrawType dType, bool enableAnim = true) { }

	// RVA: 0x1688C6C Offset: 0x1688C6C VA: 0x1688C6C
	private void ShowExchangeResultWnd(object[] data) { }

	// RVA: 0x1688F28 Offset: 0x1688F28 VA: 0x1688F28
	private void OnCloseCommonRewardWindow(UiGachaOnCloseRewardpanelContext ctx) { }

	// RVA: 0x1689224 Offset: 0x1689224 VA: 0x1689224 Slot: 83
	protected override void OnCloseRewardPanel() { }

	// RVA: 0x16891B8 Offset: 0x16891B8 VA: 0x16891B8
	private void ResetInfoState() { }

	// RVA: 0x16890F8 Offset: 0x16890F8 VA: 0x16890F8
	private void ShowTokenVfx() { }

	[IteratorStateMachine]
	// RVA: 0x168942C Offset: 0x168942C VA: 0x168942C
	private IEnumerator TokenVFXCoroutine() { }

	// RVA: 0x1686448 Offset: 0x1686448 VA: 0x1686448
	private void BeginPlayDrawAnim() { }

	[IteratorStateMachine]
	// RVA: 0x16894D8 Offset: 0x16894D8 VA: 0x16894D8
	private IEnumerator DelayDestroyDrawAnim1() { }

	// RVA: 0x168625C Offset: 0x168625C VA: 0x168625C
	private void BeginPlayPrizeDrawAnim() { }

	// RVA: 0x1688B20 Offset: 0x1688B20 VA: 0x1688B20
	private void EndPlayDrawAnim() { }

	// RVA: 0x1681D64 Offset: 0x1681D64 VA: 0x1681D64
	private void InitExtraRewardItems() { }

	// RVA: 0x1689584 Offset: 0x1689584 VA: 0x1689584
	private void OnExchangeAnimInterfaceMaskClick() { }

	// RVA: 0x1689714 Offset: 0x1689714 VA: 0x1689714
	private bool SetCDNProgressBarMain() { }

	// RVA: 0x1689768 Offset: 0x1689768 VA: 0x1689768
	private void SetCDNProgressBarSegment() { }

	// RVA: 0x16897BC Offset: 0x16897BC VA: 0x16897BC
	private void SetDefaultProgressBar() { }

	// RVA: 0x168752C Offset: 0x168752C VA: 0x168752C
	private void RefreshExtraRewardList() { }

	// RVA: 0x1689CB0 Offset: 0x1689CB0 VA: 0x1689CB0
	private void OnShowExchangeAnim(UiGachaExchangeSucessContext ctx) { }

	// RVA: 0x1687D5C Offset: 0x1687D5C VA: 0x1687D5C
	private void RefreshGachaAds() { }

	// RVA: 0x1689EBC Offset: 0x1689EBC VA: 0x1689EBC
	private void SetPreviewBtnSmallCDNBg() { }

	// RVA: 0x1689F10 Offset: 0x1689F10 VA: 0x1689F10
	private void SetPreviewBtnWithoutCDNText() { }

	// RVA: 0x1689F64 Offset: 0x1689F64 VA: 0x1689F64
	private void SetPreviewBtnBigCDNBg() { }

	// RVA: 0x1689FB8 Offset: 0x1689FB8 VA: 0x1689FB8
	private void SetPreviewBtnWithCDNText() { }

	// RVA: 0x168195C Offset: 0x168195C VA: 0x168195C
	private void InitPosTransList() { }

	// RVA: 0x16819B0 Offset: 0x16819B0 VA: 0x16819B0
	private void InitTransList() { }

	// RVA: 0x1681CBC Offset: 0x1681CBC VA: 0x1681CBC
	private void InitCDNSegmentList() { }

	// RVA: 0x1681D10 Offset: 0x1681D10 VA: 0x1681D10
	private void InitCDNSegmentProgressBarList() { }

	// RVA: 0x168223C Offset: 0x168223C VA: 0x168223C
	private void InitPrivilgeTransList() { }

	// RVA: 0x168A00C Offset: 0x168A00C VA: 0x168A00C
	private void InitWeaponScoreItem() { }

	// RVA: 0x1687448 Offset: 0x1687448 VA: 0x1687448
	private uint GetBundleID() { }

	// RVA: 0x168A060 Offset: 0x168A060 VA: 0x168A060
	private void OnLegendClothGotoBtnClick() { }

	// RVA: 0x168A210 Offset: 0x168A210 VA: 0x168A210
	private void OnFirstFreeDrawNoticeMaskBtn() { }

	[IteratorStateMachine]
	// RVA: 0x168A314 Offset: 0x168A314 VA: 0x168A314
	private IEnumerator DelayCloseFirstFreeDrawNotice() { }

	// RVA: 0x168A3C0 Offset: 0x168A3C0 VA: 0x168A3C0
	private void OnDownloadBubbleBtnClick() { }

	// RVA: 0x168A590 Offset: 0x168A590 VA: 0x168A590
	private void OnOutFitBtnClick() { }

	// RVA: 0x168A648 Offset: 0x168A648 VA: 0x168A648
	private void OnPropertyBtnClick() { }

	// RVA: 0x1687C40 Offset: 0x1687C40 VA: 0x1687C40
	private void ResetTransformAvatarData() { }

	// RVA: 0x168A7B0 Offset: 0x168A7B0 VA: 0x168A7B0
	private void OnShowAvatarTramsformAnimAfterSingleAnim() { }

	// RVA: 0x168A804 Offset: 0x168A804 VA: 0x168A804
	private void OnPurchasePrepare(int value) { }

	// RVA: 0x168A868 Offset: 0x168A868 VA: 0x168A868
	private void ShowAvatarTramsformAnimByIndex(uint TransformDataID, int index) { }

	// RVA: 0x1687FF4 Offset: 0x1687FF4 VA: 0x1687FF4
	private void RefreshShowAvatarTransform() { }

	// RVA: 0x1685984 Offset: 0x1685984 VA: 0x1685984
	private void RefreshShowWeaponOrVehicle() { }

	// RVA: 0x168A9D0 Offset: 0x168A9D0 VA: 0x168A9D0
	private void SetPropertyBtnCDNBg() { }

	// RVA: 0x16875E0 Offset: 0x16875E0 VA: 0x16875E0
	private void SetLaunchTagData() { }

	// RVA: 0x1682290 Offset: 0x1682290 VA: 0x1682290
	private void ShowLaunchTag(bool show) { }

	// RVA: 0x1689388 Offset: 0x1689388 VA: 0x1689388
	private GameObject GetTokenVfx() { }

	// RVA: 0x168AA24 Offset: 0x168AA24 VA: 0x168AA24 Slot: 82
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x168AAD8 Offset: 0x168AAD8 VA: 0x168AAD8 Slot: 81
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x168AEA8 Offset: 0x168AEA8 VA: 0x168AEA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x168B0D8 Offset: 0x168B0D8 VA: 0x168B0D8
	private void <ShowExchangeResultWnd>b__119_0() { }

	// RVA: 0x168B238 Offset: 0x168B238 VA: 0x168B238
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x168B240 Offset: 0x168B240 VA: 0x168B240
	public void <>iFixBaseProxy_InitShowOptionalDownloadInfo(List<ResourceID> P0) { }

	// RVA: 0x168B248 Offset: 0x168B248 VA: 0x168B248
	public void <>iFixBaseProxy_OnTempHidePreview() { }

	// RVA: 0x168B250 Offset: 0x168B250 VA: 0x168B250
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x168B258 Offset: 0x168B258 VA: 0x168B258
	public UIWidget <>iFixBaseProxy_GetPreviewSceneBorder(uint P0) { }

	// RVA: 0x168B260 Offset: 0x168B260 VA: 0x168B260
	public FrontendPreviewType <>iFixBaseProxy_GetFrontendPreviewType(uint P0) { }

	// RVA: 0x168B268 Offset: 0x168B268 VA: 0x168B268
	public void <>iFixBaseProxy_OnGachaSceneShowTypeChange(UIGachaSceneShowType P0) { }

	// RVA: 0x168B270 Offset: 0x168B270 VA: 0x168B270
	public void <>iFixBaseProxy_OnPurchaseResult(bool P0) { }

	// RVA: 0x168B278 Offset: 0x168B278 VA: 0x168B278
	public void <>iFixBaseProxy_BeforeNavigationToGachaReward() { }

	// RVA: 0x168B280 Offset: 0x168B280 VA: 0x168B280
	public void <>iFixBaseProxy_OnNavigationToGachaReward(uint P0) { }

	// RVA: 0x168B288 Offset: 0x168B288 VA: 0x168B288
	public void <>iFixBaseProxy_OnHideContent() { }

	// RVA: 0x168B290 Offset: 0x168B290 VA: 0x168B290
	public void <>iFixBaseProxy_OnShowContent() { }

	// RVA: 0x168B298 Offset: 0x168B298 VA: 0x168B298
	public void <>iFixBaseProxy_OnCloseRewardPanel() { }

	// RVA: 0x168B2A0 Offset: 0x168B2A0 VA: 0x168B2A0
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x168B2A8 Offset: 0x168B2A8 VA: 0x168B2A8
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 14667
{

	// Fields
	public UIGachaNB2ContentController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x16A5E88 Offset: 0x16A5E88 VA: 0x16A5E88
	public void .ctor() { }

	// RVA: 0x16A5E90 Offset: 0x16A5E90 VA: 0x16A5E90
	internal void <InitShowOptionalDownloadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass70_0 // TypeDefIndex: 14668
{

	// Fields
	public UILabel label; // 0x10
	public UIGachaNB2ContentController <>4__this; // 0x18

	// Methods

	// RVA: 0x16A61E0 Offset: 0x16A61E0 VA: 0x16A61E0
	public void .ctor() { }

	// RVA: 0x16A61E8 Offset: 0x16A61E8 VA: 0x16A61E8
	internal void <SetGuaranteedDropText>b__0(bool downloadResult, string spriteName, bool hasPending) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ClearTimedAudioSoundTicket>d__83 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14669
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float clipLength; // 0x20
	public UIGachaNB2ContentController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16A64FC Offset: 0x16A64FC VA: 0x16A64FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A6528 Offset: 0x16A6528 VA: 0x16A6528 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A652C Offset: 0x16A652C VA: 0x16A652C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A6600 Offset: 0x16A6600 VA: 0x16A6600 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A6608 Offset: 0x16A6608 VA: 0x16A6608 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A6648 Offset: 0x16A6648 VA: 0x16A6648 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoRefreshDebrisGuide>d__92 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14670
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16A6650 Offset: 0x16A6650 VA: 0x16A6650
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A667C Offset: 0x16A667C VA: 0x16A667C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A6680 Offset: 0x16A6680 VA: 0x16A6680 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A6704 Offset: 0x16A6704 VA: 0x16A6704 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A670C Offset: 0x16A670C VA: 0x16A670C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A674C Offset: 0x16A674C VA: 0x16A674C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayCloseFirstFreeDrawNotice>d__150 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14671
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16A6754 Offset: 0x16A6754 VA: 0x16A6754
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A6780 Offset: 0x16A6780 VA: 0x16A6780 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A6784 Offset: 0x16A6784 VA: 0x16A6784 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A6870 Offset: 0x16A6870 VA: 0x16A6870 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A6878 Offset: 0x16A6878 VA: 0x16A6878 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A68B8 Offset: 0x16A68B8 VA: 0x16A68B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayDestroyDrawAnim1>d__126 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14672
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16A68C0 Offset: 0x16A68C0 VA: 0x16A68C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A68EC Offset: 0x16A68EC VA: 0x16A68EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A68F0 Offset: 0x16A68F0 VA: 0x16A68F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A6A2C Offset: 0x16A6A2C VA: 0x16A6A2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A6A34 Offset: 0x16A6A34 VA: 0x16A6A34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A6A74 Offset: 0x16A6A74 VA: 0x16A6A74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayProgressAnim>d__65 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14673
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2ContentController <>4__this; // 0x20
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
	// RVA: 0x16A6A7C Offset: 0x16A6A7C VA: 0x16A6A7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A6AA8 Offset: 0x16A6AA8 VA: 0x16A6AA8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A6AAC Offset: 0x16A6AAC VA: 0x16A6AAC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A6C78 Offset: 0x16A6C78 VA: 0x16A6C78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A6C80 Offset: 0x16A6C80 VA: 0x16A6C80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A6CC0 Offset: 0x16A6CC0 VA: 0x16A6CC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowDownloadBubble>d__113 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14674
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2ContentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16A6CC8 Offset: 0x16A6CC8 VA: 0x16A6CC8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A6CF4 Offset: 0x16A6CF4 VA: 0x16A6CF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A6CF8 Offset: 0x16A6CF8 VA: 0x16A6CF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A6F24 Offset: 0x16A6F24 VA: 0x16A6F24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A6F2C Offset: 0x16A6F2C VA: 0x16A6F2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A6F6C Offset: 0x16A6F6C VA: 0x16A6F6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TokenVFXCoroutine>d__124 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14675
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIGachaNB2ContentController <>4__this; // 0x20
	private float <timeCounter>5__2; // 0x28
	private Vector3 <startPos>5__3; // 0x2C
	private Vector3 <endPos>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16A6F74 Offset: 0x16A6F74 VA: 0x16A6F74
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16A6FA0 Offset: 0x16A6FA0 VA: 0x16A6FA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16A6FA4 Offset: 0x16A6FA4 VA: 0x16A6FA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16A719C Offset: 0x16A719C VA: 0x16A719C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16A71A4 Offset: 0x16A71A4 VA: 0x16A71A4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16A71E4 Offset: 0x16A71E4 VA: 0x16A71E4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
