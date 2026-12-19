// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINIP26SYSMainController : UIBigEventMainBaseController, UIModelNIP26SYS.INIP26SYSMain // TypeDefIndex: 15163
{

	// Fields
	private UINIP26SYSMainView m_View; // 0x260
	private bool m_InitData; // 0x268
	private bool m_Setting; // 0x269
	private UIModelNIP26SYS m_ModelNIP26SYS; // 0x270
	private uint m_TargetProgress; // 0x278
	private uint m_StartProgress; // 0x27C
	private uint m_CurrentProgress; // 0x280
	private float m_ProgessDuration; // 0x284
	private uint m_ProgressAnimKey; // 0x288
	private uint m_ProgressEffectKey; // 0x28C
	private List<GameObject> m_ProgressFlyEffectPool; // 0x290
	private List<uint> m_ProgressFlyEndDelayKeys; // 0x298
	private float m_MinBezierCurvature; // 0x2A0
	private float m_MaxBezierCurvature; // 0x2A4
	private bool m_EnableRandomCurvature; // 0x2A8
	private Vector3 m_ProgressThumbPosOffect; // 0x2AC
	private List<UIModelNIP26SYS.ProgressRewardBoxGo> m_listProgressRewardBoxes; // 0x2B8
	private UINIP26SYSProgressBarView m_ProgressBarView; // 0x2C0
	private bool m_ProgressAwardPending; // 0x2C8
	private const int MAIN_AUTO_POPUP_PRIORITY_CUMULATIVE_SIGN_IN = 150;
	private uint m_LastProgress; // 0x2CC
	private int m_LastProgressIndex; // 0x2D0
	private uint m_SkipPromptMaskDelayKey; // 0x2D4
	private UINIP26SYSMainController.EMainViewStatus m_ViewStatus; // 0x2D8
	private uint m_FirstInCtrlDelayCall; // 0x2DC
	private uint m_AnimDelayKey; // 0x2E0
	private uint m_SpineResumeDelayKey; // 0x2E4
	private bool m_PlayedFirstInAnim; // 0x2E8
	private GameObject m_FirstInVFXGo; // 0x2F0
	private VideoPlayer m_FirstInVideoPlayer; // 0x2F8
	private bool m_FirstInVideoPlaying; // 0x300
	private string m_PendingZoomInAnimName; // 0x308
	private UINIP26SYSStarBoardController m_StarBoardCtrl; // 0x310
	private UINIP26SYSStarBoardView m_StarBoardView; // 0x318
	private GameObject m_StarBoardInstance; // 0x320
	private int m_ActiveStarBoardStage; // 0x328
	private bool m_StarBoardPresented; // 0x32C
	private const int StarBoardWallFxIndex = 4;
	private const int StarBoardBottomFxIndex = 5;
	private readonly HashSet<uint> m_StarBoardLoadTickets; // 0x330
	private readonly GameObject[] m_StarBoardPrefabs; // 0x338
	private int m_StarBoardLoadsRemaining; // 0x340
	private bool m_StarBoardLoadFailed; // 0x344
	private bool m_StarBoardResourcesReady; // 0x345
	private uint m_CityLightHideKey; // 0x348
	private float m_CityLightUnlockTime; // 0x34C
	private readonly List<GameObject> m_ScoreFlyPool; // 0x350
	private readonly List<UINIP26SYSMainController.ScoreFlyTicket> m_ScoreFlyTickets; // 0x358
	private uint m_ScoreBoomHideKey; // 0x360
	private bool m_StarScoreFlyHolding; // 0x364
	private int m_StarScoreFlyHold; // 0x368
	private Action m_OnStarScoreFlyArrived; // 0x370
	private const float STAR_SCORE_ROLL_SOUND_FADE_OUT = 0.3;
	private int m_StarPickUnusedSummons; // 0x378
	private int m_StarPickHudRemain; // 0x37C
	private int m_StarPickFlowSerial; // 0x380
	private uint m_StarPickLookDelayKey; // 0x384
	private uint m_StarPickProgressFlyKey; // 0x388
	private bool m_StarPickLookPlaying; // 0x38C
	private bool m_StarPickLookAway; // 0x38D
	private string m_StarPickLookOutAnim; // 0x390
	private bool m_StarPickExitConfirm; // 0x398
	private bool m_StarPickHudBound; // 0x399
	private bool m_StarPickProgressHold; // 0x39A
	private bool m_StarPickProgressPending; // 0x39B
	private readonly List<GameObject> m_StarShotItems; // 0x3A0
	private readonly List<GameObject> m_StarShotOrder; // 0x3A8
	private readonly List<UINIP26SYSMainController.StarShotSlide> m_StarShotSlides; // 0x3B0
	private int m_StarShotVisualCount; // 0x3B8
	private float m_StarShotSlideElapsed; // 0x3BC
	private bool m_StarShotSliding; // 0x3C0
	private int m_StarShotBurstFrame; // 0x3C4
	private uint m_ScoreRuleAutoHideKey; // 0x3C8
	private uint m_ScoreRuleHideAnimKey; // 0x3CC
	private bool m_ScoreRulePanelShown; // 0x3D0
	private bool m_StarPickAllIn; // 0x3D1
	private bool m_GameRecordBound; // 0x3D2
	private uint m_IntegrationHudDelayKey; // 0x3D4
	private uint m_StarPickExitDelayKey; // 0x3D8
	private uint m_MainBgmDelayKey; // 0x3DC
	private bool m_StarPickBgmPlaying; // 0x3E0
	private uint m_StarGuideIdleKey; // 0x3E4
	private bool m_StarGuideIdleElapsed; // 0x3E8
	private bool m_StarGuideWaitPresentation; // 0x3E9
	private bool m_StarGuideShown; // 0x3EA
	private uint m_ShotContentHideAnimKey; // 0x3EC
	private bool m_ShotContentShown; // 0x3F0
	private int m_StarScoreFrom; // 0x3F4
	private int m_StarScoreTarget; // 0x3F8
	private int m_StarScoreDisplay; // 0x3FC
	private float m_StarScoreAnimElapsed; // 0x400
	private bool m_StarScoreAnimating; // 0x404
	private int m_StarScoreProgressBase; // 0x408
	private bool m_StarScoreProgressBaseReady; // 0x40C
	private uint m_StarScoreRollSoundID; // 0x410
	private bool m_StarPickLeaveLogPending; // 0x414
	private uint m_StarPickLogProcessId; // 0x418
	private int m_StarPickLogManualSummons; // 0x41C
	private uint m_StarPickLogStartToken; // 0x420
	private bool m_InitToken; // 0x424
	private uint m_TipsBtnClickKey; // 0x428
	private int m_TipsLastNum; // 0x42C
	private int m_TipsLastConsumeCount; // 0x430
	private int m_TipsLastSummons; // 0x434
	private int m_TipsLastFree; // 0x438

	// Properties
	protected override uint TokenId { get; }
	public bool IsPlaying { get; }
	public bool IsVaild { get; }
	protected override bool EnableTokenComplement { get; }

	// Methods

	// RVA: 0x186CA48 Offset: 0x186CA48 VA: 0x186CA48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x186CD8C Offset: 0x186CD8C VA: 0x186CD8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x186CC8C Offset: 0x186CC8C VA: 0x186CC8C
	private void InitView() { }

	// RVA: 0x186EAF0 Offset: 0x186EAF0 VA: 0x186EAF0
	private void LoadCDNTextureMainView() { }

	// RVA: 0x186ECE8 Offset: 0x186ECE8 VA: 0x186ECE8
	private void OnLoadCDNTextureMainViewComplete() { }

	// RVA: 0x186ED3C Offset: 0x186ED3C VA: 0x186ED3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x186EDE8 Offset: 0x186EDE8 VA: 0x186EDE8 Slot: 79
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x186EE40 Offset: 0x186EE40 VA: 0x186EE40 Slot: 78
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x186EE98 Offset: 0x186EE98 VA: 0x186EE98 Slot: 84
	protected override bool AutoOpenPeakDayWndEnabled() { }

	// RVA: 0x186EEEC Offset: 0x186EEEC VA: 0x186EEEC Slot: 86
	public override bool NeedRefreshPeakDayBtn() { }

	// RVA: 0x186EF44 Offset: 0x186EF44 VA: 0x186EF44 Slot: 80
	public override UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x186EF98 Offset: 0x186EF98 VA: 0x186EF98 Slot: 87
	public override void RefreshView() { }

	// RVA: 0x186F220 Offset: 0x186F220 VA: 0x186F220 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x186F5B4 Offset: 0x186F5B4 VA: 0x186F5B4 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x186F648 Offset: 0x186F648 VA: 0x186F648
	private void RefreshFrontEndBGM() { }

	// RVA: 0x186F788 Offset: 0x186F788 VA: 0x186F788 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x186FAA4 Offset: 0x186FAA4 VA: 0x186FAA4 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x186FC60 Offset: 0x186FC60 VA: 0x186FC60 Slot: 94
	protected override void OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x186FDC8 Offset: 0x186FDC8 VA: 0x186FDC8
	public void OpenBigEventEntranceID(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x1870068 Offset: 0x1870068 VA: 0x1870068
	private void OpenEntranceController(Type type) { }

	// RVA: 0x186D7F0 Offset: 0x186D7F0 VA: 0x186D7F0
	private void OnDestroyGuide() { }

	// RVA: 0x18702A0 Offset: 0x18702A0 VA: 0x18702A0
	public bool OnCheckIsTopPopupWindowsExist() { }

	// RVA: 0x186E948 Offset: 0x186E948 VA: 0x186E948
	protected void InitDataView() { }

	// RVA: 0x1870360 Offset: 0x1870360 VA: 0x1870360 Slot: 96
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1870954 Offset: 0x1870954 VA: 0x1870954 Slot: 97
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x187055C Offset: 0x187055C VA: 0x187055C
	private void OnSettingCallback() { }

	// RVA: 0x1870630 Offset: 0x1870630 VA: 0x1870630
	private void OnInfoCallback() { }

	// RVA: 0x186F1A8 Offset: 0x186F1A8 VA: 0x186F1A8
	private void TryRefreshPortraitCapture() { }

	// RVA: 0x1871704 Offset: 0x1871704 VA: 0x1871704
	private void OnAvatarClothUpdate(UiAvatarClothUpdateContext ctx) { }

	// RVA: 0x18717D8 Offset: 0x18717D8 VA: 0x18717D8
	private void OnAvatarStateChange(bool changed) { }

	// RVA: 0x1870840 Offset: 0x1870840 VA: 0x1870840
	private void OnProgressAwardCallback() { }

	// RVA: 0x1870898 Offset: 0x1870898 VA: 0x1870898
	private void OnRedCallback() { }

	// RVA: 0x187079C Offset: 0x187079C VA: 0x187079C
	private void OnProgressValCallback() { }

	// RVA: 0x1871994 Offset: 0x1871994 VA: 0x1871994 Slot: 102
	protected override void OnTokenChangedCallback() { }

	// RVA: 0x18708F0 Offset: 0x18708F0 VA: 0x18708F0
	private void OnActivityUpdateCallback() { }

	// RVA: 0x1870F10 Offset: 0x1870F10 VA: 0x1870F10
	private void UpdateNetworkBlock() { }

	// RVA: 0x1871A28 Offset: 0x1871A28 VA: 0x1871A28
	private void InitCommonView() { }

	// RVA: 0x1871D10 Offset: 0x1871D10 VA: 0x1871D10
	private void ShowTokenTips(uint tokenId, Vector3 position) { }

	// RVA: 0x1871E60 Offset: 0x1871E60 VA: 0x1871E60 Slot: 98
	protected override uint get_TokenId() { }

	// RVA: 0x1871ED0 Offset: 0x1871ED0 VA: 0x1871ED0 Slot: 99
	protected override bool IsTokenEnough() { }

	// RVA: 0x1871F54 Offset: 0x1871F54 VA: 0x1871F54 Slot: 100
	protected override string GetMissionTokenValLocKey() { }

	// RVA: 0x1870CAC Offset: 0x1870CAC VA: 0x1870CAC
	private void RefreshTokenBtn() { }

	// RVA: 0x1871FD4 Offset: 0x1871FD4 VA: 0x1871FD4
	private void OnClickTokenBtn() { }

	// RVA: 0x1872098 Offset: 0x1872098 VA: 0x1872098
	private void InitEntrance() { }

	// RVA: 0x1872954 Offset: 0x1872954 VA: 0x1872954
	public void RefreshStarPickEntranceState() { }

	// RVA: 0x18724C8 Offset: 0x18724C8 VA: 0x18724C8
	private void InitCommonEntranceView() { }

	// RVA: 0x1872BC8 Offset: 0x1872BC8 VA: 0x1872BC8
	private void SetEntranceCdnAndBubbleView() { }

	// RVA: 0x186D91C Offset: 0x186D91C VA: 0x186D91C
	public void InitCommonEntrance() { }

	// RVA: 0x1872D64 Offset: 0x1872D64 VA: 0x1872D64
	private void OnClickCloseBtn() { }

	// RVA: 0x1872E1C Offset: 0x1872E1C VA: 0x1872E1C
	private void OnClickRuleBtn() { }

	// RVA: 0x1873140 Offset: 0x1873140 VA: 0x1873140
	private void OnClickMissionBtn() { }

	// RVA: 0x18723C8 Offset: 0x18723C8 VA: 0x18723C8
	private void InitGamePlayTipsEntrance() { }

	// RVA: 0x1873410 Offset: 0x1873410 VA: 0x1873410
	private void OnClickGamePlayTipsBtn() { }

	// RVA: 0x1873558 Offset: 0x1873558 VA: 0x1873558
	public bool get_IsPlaying() { }

	// RVA: 0x1873648 Offset: 0x1873648 VA: 0x1873648
	private GameObject GetProgressFlyEffectFromPool() { }

	// RVA: 0x1873B58 Offset: 0x1873B58 VA: 0x1873B58
	private void ReturnProgressFlyEffectToPool(GameObject effect) { }

	// RVA: 0x186D984 Offset: 0x186D984 VA: 0x186D984
	private void InitProgressView() { }

	// RVA: 0x186CFE8 Offset: 0x186CFE8 VA: 0x186CFE8
	private void OnDestroyProgress() { }

	// RVA: 0x1873C40 Offset: 0x1873C40 VA: 0x1873C40
	private void SyncProgressBarTicks() { }

	// RVA: 0x1873E94 Offset: 0x1873E94 VA: 0x1873E94
	private void OnProgressDisplayChanged(uint progress) { }

	// RVA: 0x1873FB8 Offset: 0x1873FB8 VA: 0x1873FB8 Slot: 115
	public void RefershProgressInfoView() { }

	// RVA: 0x187100C Offset: 0x187100C VA: 0x187100C
	private void UpdateProgressData() { }

	// RVA: 0x1871930 Offset: 0x1871930 VA: 0x1871930
	public void PlayProgressEffect() { }

	// RVA: 0x1874378 Offset: 0x1874378 VA: 0x1874378
	public void PlayProgressSubmitFlyEffectFromClaim(uint nextProgress) { }

	// RVA: 0x18748B8 Offset: 0x18748B8 VA: 0x18748B8
	public void PlayProgressSubmitFlyEffect(uint nextProgress, Vector3 startPoint, Vector3 endPoint, float flyDuration) { }

	// RVA: 0x1874550 Offset: 0x1874550 VA: 0x1874550
	public void PlayProgressSubmitAnimatiom(uint simulateProgress) { }

	// RVA: 0x1874F28 Offset: 0x1874F28 VA: 0x1874F28
	private void OnProgressFinishCallback() { }

	// RVA: 0x18718AC Offset: 0x18718AC VA: 0x18718AC
	private void OnProgressAwardChanged() { }

	// RVA: 0x18751BC Offset: 0x18751BC VA: 0x18751BC
	private void TryFlushPendingProgressAward() { }

	// RVA: 0x1874208 Offset: 0x1874208 VA: 0x1874208
	private void UpdateProgressNodes() { }

	// RVA: 0x1872270 Offset: 0x1872270 VA: 0x1872270
	private void InitCumulativeSignInEntrance() { }

	// RVA: 0x187524C Offset: 0x187524C VA: 0x187524C Slot: 85
	public override UIBigEventPeakDayWndBaseController GetPeakDayWndCtrl() { }

	// RVA: 0x1875480 Offset: 0x1875480 VA: 0x1875480 Slot: 90
	protected override void RefreshPeakDayBtnView() { }

	// RVA: 0x186FD5C Offset: 0x186FD5C VA: 0x186FD5C
	public void OpenCumulativeSignInWnd() { }

	// RVA: 0x186F044 Offset: 0x186F044 VA: 0x186F044
	private void RefreshCumulativeSignInRedPoint() { }

	// RVA: 0x1875710 Offset: 0x1875710 VA: 0x1875710
	private bool TryShowCumulativeSignInAutoPopup() { }

	// RVA: 0x186E5BC Offset: 0x186E5BC VA: 0x186E5BC
	protected void InitStage() { }

	// RVA: 0x186D798 Offset: 0x186D798 VA: 0x186D798
	protected void OnDestroyStage() { }

	// RVA: 0x187155C Offset: 0x187155C VA: 0x187155C
	protected void InitStageAnim() { }

	// RVA: 0x18715F0 Offset: 0x18715F0 VA: 0x18715F0
	protected void InitShowStageAnimm() { }

	// RVA: 0x1875DF8 Offset: 0x1875DF8 VA: 0x1875DF8
	protected void ChangeStageVisable(bool isShowAnim = false) { }

	// RVA: 0x1875060 Offset: 0x1875060 VA: 0x1875060
	public void CheckChangeStage() { }

	// RVA: 0x1875D90 Offset: 0x1875D90 VA: 0x1875D90
	private void SyncLastProgressSnapshot() { }

	// RVA: 0x1875F34 Offset: 0x1875F34 VA: 0x1875F34
	private void PlayThirdTokenWithStageSwitch() { }

	// RVA: 0x1876258 Offset: 0x1876258 VA: 0x1876258 Slot: 114
	public void PlayShowSkipPromptAnim(bool isShow = true) { }

	// RVA: 0x1876034 Offset: 0x1876034 VA: 0x1876034
	private void PlayStageSwitchAnim() { }

	// RVA: 0x187636C Offset: 0x187636C VA: 0x187636C
	protected void OnChangeStageShow(bool isShowAnim = false) { }

	// RVA: 0x1876430 Offset: 0x1876430 VA: 0x1876430
	private void OnStageSwitchComplete() { }

	// RVA: 0x1876494 Offset: 0x1876494 VA: 0x1876494
	private void OnClickStageSkipBtn() { }

	// RVA: 0x18757D0 Offset: 0x18757D0 VA: 0x18757D0
	protected void ClearSkipPromptMaskDelay() { }

	// RVA: 0x1876638 Offset: 0x1876638 VA: 0x1876638
	private void OnFirstInAnimEnd(string zoomInAnimName) { }

	// RVA: 0x187164C Offset: 0x187164C VA: 0x187164C
	public void OnDataReady() { }

	// RVA: 0x18766CC Offset: 0x18766CC VA: 0x18766CC
	private void DoPlayZoomInWithStage(string zoomInAnimName) { }

	// RVA: 0x1875EB8 Offset: 0x1875EB8 VA: 0x1875EB8 Slot: 113
	public bool get_IsVaild() { }

	// RVA: 0x186E168 Offset: 0x186E168 VA: 0x186E168
	protected void InitAnimView() { }

	// RVA: 0x186F974 Offset: 0x186F974 VA: 0x186F974
	protected void OnPlayMainAnim() { }

	// RVA: 0x1876A50 Offset: 0x1876A50 VA: 0x1876A50
	private bool PlayMainFirstInAnim(ref float firstInDuration) { }

	// RVA: 0x1876ED0 Offset: 0x1876ED0 VA: 0x1876ED0
	private float PlayFirstInVideo() { }

	// RVA: 0x18773A4 Offset: 0x18773A4 VA: 0x18773A4
	private void SetFirstInVideoTimeout(float waitTime) { }

	// RVA: 0x18774D4 Offset: 0x18774D4 VA: 0x18774D4
	private void OnFirstInVideoPrepared(VideoPlayer videoPlayer) { }

	// RVA: 0x1877610 Offset: 0x1877610 VA: 0x1877610
	private void OnFirstInVideoFirstFrame(VideoPlayer videoPlayer, long frameIndex) { }

	// RVA: 0x1877864 Offset: 0x1877864 VA: 0x1877864
	private void OnFirstInVideoError(VideoPlayer videoPlayer, string message) { }

	// RVA: 0x1877240 Offset: 0x1877240 VA: 0x1877240
	private void AdaptFirstInVideoSize() { }

	// RVA: 0x1877AC0 Offset: 0x1877AC0 VA: 0x1877AC0
	private void OnFirstInVideoReachEnd(VideoPlayer videoPlayer) { }

	// RVA: 0x187794C Offset: 0x187794C VA: 0x187794C
	private void CompleteFirstInVideo() { }

	// RVA: 0x1876E54 Offset: 0x1876E54 VA: 0x1876E54
	private void SetFirstInVideoBgmMuted(bool isMuted) { }

	// RVA: 0x186F8E8 Offset: 0x186F8E8 VA: 0x186F8E8
	private void OnPlayNavigationInAnim() { }

	// RVA: 0x1876730 Offset: 0x1876730 VA: 0x1876730
	private float PlayZoomInAnim(string strAnim) { }

	// RVA: 0x186F3C4 Offset: 0x186F3C4 VA: 0x186F3C4
	private bool PlayZoomOutAnim(Action callback) { }

	// RVA: 0x1877E88 Offset: 0x1877E88 VA: 0x1877E88
	private void OnViewZoomOutCallback() { }

	// RVA: 0x1877E24 Offset: 0x1877E24 VA: 0x1877E24
	private void OnViewZoomInCallback() { }

	// RVA: 0x186CE98 Offset: 0x186CE98 VA: 0x186CE98
	protected void OnDestroyAnimation() { }

	// RVA: 0x1877B20 Offset: 0x1877B20 VA: 0x1877B20
	protected void OnDestroyFirstInVFXGo() { }

	// RVA: 0x186E710 Offset: 0x186E710 VA: 0x186E710
	private void InitStarBoard() { }

	// RVA: 0x18783C8 Offset: 0x18783C8 VA: 0x18783C8
	private void PreloadStarBoardResources() { }

	// RVA: 0x18786F4 Offset: 0x18786F4 VA: 0x18786F4
	private void OnStarBoardResourceLoaded(uint ticket, int index, bool success, Object resource) { }

	// RVA: 0x1875884 Offset: 0x1875884 VA: 0x1875884
	private bool RefreshCurrentStarBoard() { }

	// RVA: 0x1878B5C Offset: 0x1878B5C VA: 0x1878B5C
	private void BindScoreRankAnchor() { }

	// RVA: 0x1878974 Offset: 0x1878974 VA: 0x1878974
	private void SetStarBoardVisible(bool visible) { }

	// RVA: 0x1879088 Offset: 0x1879088 VA: 0x1879088
	private void OnStarBoardBottomFx(Vector3 worldPos, int score, int rank) { }

	// RVA: 0x187966C Offset: 0x187966C VA: 0x187966C
	private void ShowStarBoardScoreRank(int rank, int score) { }

	// RVA: 0x187976C Offset: 0x187976C VA: 0x187976C
	private static void PlayScoreRankSound(int rank) { }

	// RVA: 0x187917C Offset: 0x187917C VA: 0x187917C
	private void TryPlayCityLight() { }

	// RVA: 0x18798F8 Offset: 0x18798F8 VA: 0x18798F8
	private void HideCityLightPanel() { }

	// RVA: 0x18799C4 Offset: 0x18799C4 VA: 0x18799C4
	private void StopCityLightPanel() { }

	// RVA: 0x1877EFC Offset: 0x1877EFC VA: 0x1877EFC
	private void SetCityLightPanelActive(bool active) { }

	// RVA: 0x186D524 Offset: 0x186D524 VA: 0x186D524
	private void OnDestroyStarBoard() { }

	// RVA: 0x1878CA4 Offset: 0x1878CA4 VA: 0x1878CA4
	private UINIP26SYSStarBoardView LoadStarBoardView(Transform parent) { }

	// RVA: 0x1879328 Offset: 0x1879328 VA: 0x1879328
	private bool TryPlayStarScoreFly(Vector3 worldPos, int score, int rank) { }

	// RVA: 0x187A584 Offset: 0x187A584 VA: 0x187A584
	private void OnStarScoreFlyArrived(UINIP26SYSMainController.ScoreFlyTicket ticket) { }

	// RVA: 0x187A7B8 Offset: 0x187A7B8 VA: 0x187A7B8
	private void ApplyHeldStarScoreLabel() { }

	// RVA: 0x187ADA8 Offset: 0x187ADA8 VA: 0x187ADA8
	private bool WaitStarScoreFly(Action onArrived) { }

	// RVA: 0x187A9D4 Offset: 0x187A9D4 VA: 0x187A9D4
	private void NotifyStarScoreFlyArrived() { }

	// RVA: 0x1879A84 Offset: 0x1879A84 VA: 0x1879A84
	private void StopStarScoreFly(bool destroyPool) { }

	// RVA: 0x187A180 Offset: 0x187A180 VA: 0x187A180
	private bool BeginStarScoreFly(GameObject effect, Vector3 worldPos) { }

	// RVA: 0x1879DF0 Offset: 0x1879DF0 VA: 0x1879DF0
	private GameObject RentStarScoreFly() { }

	// RVA: 0x187B10C Offset: 0x187B10C VA: 0x187B10C
	private Transform GetStarScoreFlyParent() { }

	// RVA: 0x187A4B4 Offset: 0x187A4B4 VA: 0x187A4B4
	private static void ReturnStarScoreFlyEffect(GameObject effect) { }

	// RVA: 0x187A828 Offset: 0x187A828 VA: 0x187A828
	private void PlayStarScoreBoom() { }

	// RVA: 0x187B1FC Offset: 0x187B1FC VA: 0x187B1FC
	private void HideStarScoreBoom() { }

	// RVA: 0x18781D0 Offset: 0x18781D0 VA: 0x18781D0
	private void SetStarScoreBoomActive(bool active) { }

	// RVA: 0x187AEC8 Offset: 0x187AEC8 VA: 0x187AEC8
	private static void RestartScoreFlyVisual(GameObject effect) { }

	// RVA: 0x186E53C Offset: 0x186E53C VA: 0x186E53C
	private void InitStarPick() { }

	// RVA: 0x186D410 Offset: 0x186D410 VA: 0x186D410
	private void OnDestroyStarPick() { }

	// RVA: 0x186FB30 Offset: 0x186FB30 VA: 0x186FB30
	private void ResetStarPickPresentation() { }

	// RVA: 0x187C9CC Offset: 0x187C9CC VA: 0x187C9CC
	private void StartStarPick(int summonCount) { }

	// RVA: 0x187CFD4 Offset: 0x187CFD4 VA: 0x187CFD4
	private void BeginStarPickSession(int summonCount) { }

	// RVA: 0x187DA50 Offset: 0x187DA50 VA: 0x187DA50
	public bool CanShowStarPickBestRecord() { }

	// RVA: 0x187DABC Offset: 0x187DABC VA: 0x187DABC
	public void ShowStarPickBestRecord() { }

	// RVA: 0x187BADC Offset: 0x187BADC VA: 0x187BADC
	private void InitGameRecordEntrance() { }

	// RVA: 0x187C0FC Offset: 0x187C0FC VA: 0x187C0FC
	private void OnDestroyGameRecordEntrance() { }

	// RVA: 0x1870AAC Offset: 0x1870AAC VA: 0x1870AAC
	private void RefreshGameRecordEntrance() { }

	// RVA: 0x187DC84 Offset: 0x187DC84 VA: 0x187DC84
	private void OnClickGameRecordBtn() { }

	// RVA: 0x187C8BC Offset: 0x187C8BC VA: 0x187C8BC
	private void ReleaseStarPickProgressHold() { }

	// RVA: 0x187DD4C Offset: 0x187DD4C VA: 0x187DD4C
	public void OnStarPickSettle(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	// RVA: 0x186F330 Offset: 0x186F330 VA: 0x186F330
	private void ConfirmExitStarPick() { }

	// RVA: 0x187DE98 Offset: 0x187DE98 VA: 0x187DE98
	private void AbortStarPickAndRefund() { }

	// RVA: 0x187DF3C Offset: 0x187DF3C VA: 0x187DF3C
	private void SettleStarPickThenExit(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	// RVA: 0x187E428 Offset: 0x187E428 VA: 0x187E428
	private void DelayStarPickExit(int serial) { }

	// RVA: 0x187C634 Offset: 0x187C634 VA: 0x187C634
	private void CancelStarPickExitDelay() { }

	// RVA: 0x187E640 Offset: 0x187E640 VA: 0x187E640
	private void ScheduleMainBgmAfterStarPick(int serial, bool starReleased) { }

	// RVA: 0x187C718 Offset: 0x187C718 VA: 0x187C718
	private void CancelMainBgmDelay() { }

	// RVA: 0x187E2F0 Offset: 0x187E2F0 VA: 0x187E2F0
	private void ExitStarPickAfterSettle(int serial) { }

	// RVA: 0x187E0DC Offset: 0x187E0DC VA: 0x187E0DC
	private void SubmitStarPickSettlement(UINIP26SYSStarPickSimulator.StarPickRound round, Action onDone) { }

	// RVA: 0x187E850 Offset: 0x187E850 VA: 0x187E850
	private EventLogger.EventTypeNightPartyLeaveCollectStars BuildStarPickLeaveLog(UINIP26SYSStarPickSimulator.StarPickRound round, uint consumeNum) { }

	// RVA: 0x187D7C8 Offset: 0x187D7C8 VA: 0x187D7C8
	private void ExitStarPickToMain(bool refund, Action onReturned) { }

	// RVA: 0x187EDFC Offset: 0x187EDFC VA: 0x187EDFC
	private void ScheduleStarPickProgressFly(int serial) { }

	// RVA: 0x187F03C Offset: 0x187F03C VA: 0x187F03C
	private void CancelStarPickProgressFly() { }

	// RVA: 0x187F120 Offset: 0x187F120 VA: 0x187F120
	private void OnStarBoardSummonChanged() { }

	// RVA: 0x187F18C Offset: 0x187F18C VA: 0x187F18C
	private void OnStarBoardScoreChanged() { }

	// RVA: 0x187B2C8 Offset: 0x187B2C8 VA: 0x187B2C8
	private void BindStarPickHudFromMain() { }

	// RVA: 0x187BD28 Offset: 0x187BD28 VA: 0x187BD28
	private void UnbindStarPickHud() { }

	// RVA: 0x187F7B8 Offset: 0x187F7B8 VA: 0x187F7B8
	private void OnClickStarRuleBtn() { }

	// RVA: 0x187F830 Offset: 0x187F830 VA: 0x187F830
	private void OnClickStarCloseBtn() { }

	// RVA: 0x187F918 Offset: 0x187F918 VA: 0x187F918
	private void OnClickStarAllInBtn() { }

	// RVA: 0x187D1FC Offset: 0x187D1FC VA: 0x187D1FC
	private bool IsStarPickAutoOn() { }

	// RVA: 0x187FA94 Offset: 0x187FA94 VA: 0x187FA94
	private bool HasStarToLaunch() { }

	// RVA: 0x187FB48 Offset: 0x187FB48 VA: 0x187FB48
	private void OnClickStarSkipBtn() { }

	// RVA: 0x187FCB8 Offset: 0x187FCB8 VA: 0x187FCB8
	private void RefreshAutoSelectIcon() { }

	// RVA: 0x187F1E4 Offset: 0x187F1E4 VA: 0x187F1E4
	private void RefreshStarPickAutoHud() { }

	// RVA: 0x187DE0C Offset: 0x187DE0C VA: 0x187DE0C
	private bool CanOperateStarPickHud() { }

	// RVA: 0x187FDF4 Offset: 0x187FDF4 VA: 0x187FDF4
	private void SyncStarPickManualAim() { }

	// RVA: 0x187D67C Offset: 0x187D67C VA: 0x187D67C
	private void TryAutoShowScoreRuleOnEnter() { }

	// RVA: 0x187FED4 Offset: 0x187FED4 VA: 0x187FED4
	private void RefreshScoreRuleLabels() { }

	// RVA: 0x18800C8 Offset: 0x18800C8 VA: 0x18800C8
	private static string LocOrPlainNumber(string locKey, int value) { }

	// RVA: 0x187ECE4 Offset: 0x187ECE4 VA: 0x187ECE4
	private void SetScoreRulePanelVisible(bool visible, bool immediate = false) { }

	// RVA: 0x1880428 Offset: 0x1880428 VA: 0x1880428
	private void ShowScoreRulePanel() { }

	// RVA: 0x18805C8 Offset: 0x18805C8 VA: 0x18805C8
	private void HideScoreRulePanel(bool immediate) { }

	// RVA: 0x18808FC Offset: 0x18808FC VA: 0x18808FC
	private void ScheduleScoreRuleAutoHide() { }

	// RVA: 0x1880A44 Offset: 0x1880A44 VA: 0x1880A44
	private float PlayScoreRuleClip(string animName) { }

	// RVA: 0x1880AF4 Offset: 0x1880AF4 VA: 0x1880AF4
	private void StopScoreRuleClips() { }

	// RVA: 0x1880BA0 Offset: 0x1880BA0 VA: 0x1880BA0
	private void SetScoreRuleClipEnabled(string animName, bool enabled) { }

	// RVA: 0x1880344 Offset: 0x1880344 VA: 0x1880344
	private void CancelScoreRuleHideAnim() { }

	// RVA: 0x1880290 Offset: 0x1880290 VA: 0x1880290
	private void CancelScoreRuleAutoHide() { }

	// RVA: 0x187D254 Offset: 0x187D254 VA: 0x187D254
	private void RefreshStarPickHud() { }

	// RVA: 0x18811A4 Offset: 0x18811A4 VA: 0x18811A4
	private int GetStarScoreProgressBase() { }

	// RVA: 0x187BCCC Offset: 0x187BCCC VA: 0x187BCCC
	private void ClearStarScoreProgressBase() { }

	// RVA: 0x187AA58 Offset: 0x187AA58 VA: 0x187AA58
	private int ResolveShownStarScore(bool requireActiveSession, bool clampToDisplay) { }

	// RVA: 0x187ABE8 Offset: 0x187ABE8 VA: 0x187ABE8
	private void SetStarScoreLabel(int score, bool immediate) { }

	// RVA: 0x188152C Offset: 0x188152C VA: 0x188152C
	private void TickStarScoreAnim() { }

	// RVA: 0x187BC6C Offset: 0x187BC6C VA: 0x187BC6C
	private void StopStarScoreAnim() { }

	// RVA: 0x1881370 Offset: 0x1881370 VA: 0x1881370
	private void PlayStarScoreRollSound() { }

	// RVA: 0x188168C Offset: 0x188168C VA: 0x188168C
	private void StopStarScoreRollSound() { }

	// RVA: 0x1881248 Offset: 0x1881248 VA: 0x1881248
	private void ApplyStarScoreLabel(int score) { }

	// RVA: 0x1881084 Offset: 0x1881084 VA: 0x1881084
	private void PlayShotStarItemOnceUIFX() { }

	// RVA: 0x1880EA0 Offset: 0x1880EA0 VA: 0x1880EA0
	private void SetStarCacheBarVisible(bool visible) { }

	// RVA: 0x1880CF4 Offset: 0x1880CF4 VA: 0x1880CF4
	private void RefreshStarShotIcons(int remain, bool singleShot) { }

	// RVA: 0x1881BB0 Offset: 0x1881BB0 VA: 0x1881BB0
	private bool TryBeginStarShotSlide(int showCount) { }

	// RVA: 0x18829D0 Offset: 0x18829D0 VA: 0x18829D0
	private void TickStarShotSlide() { }

	// RVA: 0x1881974 Offset: 0x1881974 VA: 0x1881974
	private void CompleteStarShotSlide() { }

	// RVA: 0x1881750 Offset: 0x1881750 VA: 0x1881750
	private void ApplyStarShotIconsImmediate(int showCount) { }

	// RVA: 0x1882C8C Offset: 0x1882C8C VA: 0x1882C8C
	private void EnsureStarShotPool(int count) { }

	// RVA: 0x188271C Offset: 0x188271C VA: 0x188271C
	private GameObject TakeSpareStarShotItem() { }

	// RVA: 0x1882258 Offset: 0x1882258 VA: 0x1882258
	private void CollectActiveStarShotItems() { }

	// RVA: 0x188208C Offset: 0x188208C VA: 0x188208C
	private bool TryGetShotStarLocalPos(out Vector3 localPos) { }

	// RVA: 0x18824E0 Offset: 0x18824E0 VA: 0x18824E0
	private void AddStarShotSlide(GameObject item, Vector3 from, Vector3 to, bool hideOnComplete) { }

	// RVA: 0x1882BDC Offset: 0x1882BDC VA: 0x1882BDC
	private void StopStarShotSlide() { }

	// RVA: 0x1882F38 Offset: 0x1882F38 VA: 0x1882F38
	private void ResetStarShotSlide() { }

	// RVA: 0x187F5A4 Offset: 0x187F5A4 VA: 0x187F5A4
	private void ClearStarShotItems() { }

	// RVA: 0x187FD10 Offset: 0x187FD10 VA: 0x187FD10
	private bool IsStarPickHudVisible() { }

	// RVA: 0x187B718 Offset: 0x187B718 VA: 0x187B718
	private void SetStarPickHudVisible(bool visible) { }

	// RVA: 0x187EBF8 Offset: 0x187EBF8 VA: 0x187EBF8
	private void SetStarBoardCatcherEnabled(bool enabled) { }

	// RVA: 0x187C7FC Offset: 0x187C7FC VA: 0x187C7FC
	private void SetStarPickContainers(bool showStar, bool immediate) { }

	// RVA: 0x1883194 Offset: 0x1883194 VA: 0x1883194
	private bool TryDelayStarPickContainers(bool showStar) { }

	// RVA: 0x1883340 Offset: 0x1883340 VA: 0x1883340
	private void ApplyStarPickContainers(bool showStar) { }

	// RVA: 0x18833E8 Offset: 0x18833E8 VA: 0x18833E8
	private void SetUnshareContainerActive(bool active) { }

	// RVA: 0x18830B0 Offset: 0x18830B0 VA: 0x18830B0
	private void CancelIntegrationHudDelay() { }

	// RVA: 0x187C4D8 Offset: 0x187C4D8 VA: 0x187C4D8
	private void SetStageScrollInputEnabled(bool enabled) { }

	// RVA: 0x187CBFC Offset: 0x187CBFC VA: 0x187CBFC
	private void PlayStarPickLook(bool enterStarPick, bool noStarReleased, Action onDone) { }

	// RVA: 0x187C278 Offset: 0x187C278 VA: 0x187C278
	private void StopStarPickLook(bool snapToMain) { }

	// RVA: 0x187B9BC Offset: 0x187B9BC VA: 0x187B9BC
	private void SetStarPickLookMask(bool visible) { }

	// RVA: 0x1883508 Offset: 0x1883508 VA: 0x1883508
	private void SetStarPickLookStateEnabled(string animName, bool enabled) { }

	// RVA: 0x188365C Offset: 0x188365C VA: 0x188365C
	private void Update() { }

	// RVA: 0x187D724 Offset: 0x187D724 VA: 0x187D724
	private void RestartStarGuide() { }

	// RVA: 0x187022C Offset: 0x187022C VA: 0x187022C
	private void HideStarGuide() { }

	// RVA: 0x1883924 Offset: 0x1883924 VA: 0x1883924
	private bool CanShowStarGuide() { }

	// RVA: 0x1883DB8 Offset: 0x1883DB8 VA: 0x1883DB8
	private void OnStarBoardAimingChanged(bool aiming) { }

	// RVA: 0x1883C74 Offset: 0x1883C74 VA: 0x1883C74
	private void RequestStarGuideAfterIdle() { }

	// RVA: 0x18837C4 Offset: 0x18837C4 VA: 0x18837C4
	private void TryScheduleStarGuideAfterPresentation() { }

	// RVA: 0x1883EE0 Offset: 0x1883EE0 VA: 0x1883EE0
	private void ScheduleStarGuideIdle() { }

	// RVA: 0x1883870 Offset: 0x1883870 VA: 0x1883870
	private void TryShowStarGuideAfterIdle() { }

	// RVA: 0x1883D00 Offset: 0x1883D00 VA: 0x1883D00
	private void CancelStarGuideIdle() { }

	// RVA: 0x1883A54 Offset: 0x1883A54 VA: 0x1883A54
	private void SetStarGuideVisible(bool visible) { }

	// RVA: 0x1882FA0 Offset: 0x1882FA0 VA: 0x1882FA0
	private void SetShotContentVisible(bool visible, bool immediate = false) { }

	// RVA: 0x18840E4 Offset: 0x18840E4 VA: 0x18840E4
	private void ShowShotContent() { }

	// RVA: 0x18841EC Offset: 0x18841EC VA: 0x18841EC
	private void HideShotContent(bool immediate) { }

	// RVA: 0x1884458 Offset: 0x1884458 VA: 0x1884458
	private float PlayShotContentClip(string animName) { }

	// RVA: 0x1884580 Offset: 0x1884580 VA: 0x1884580
	private void StopShotContentClips() { }

	// RVA: 0x1884724 Offset: 0x1884724 VA: 0x1884724
	private void SetShotContentClipEnabled(string animName, bool enabled) { }

	// RVA: 0x188462C Offset: 0x188462C VA: 0x188462C
	private Animation GetShotContentAnim() { }

	// RVA: 0x1884000 Offset: 0x1884000 VA: 0x1884000
	private void CancelShotContentHideAnim() { }

	// RVA: 0x1884870 Offset: 0x1884870 VA: 0x1884870 Slot: 104
	protected override bool get_EnableTokenComplement() { }

	// RVA: 0x18848C8 Offset: 0x18848C8 VA: 0x18848C8 Slot: 105
	protected override Type GetTokenComplementWndType() { }

	// RVA: 0x1884988 Offset: 0x1884988 VA: 0x1884988 Slot: 106
	protected override bool CanShowTokenComplementWnd() { }

	// RVA: 0x186E34C Offset: 0x186E34C VA: 0x186E34C
	private void InitTokenComplement() { }

	// RVA: 0x18849E8 Offset: 0x18849E8 VA: 0x18849E8 Slot: 111
	protected override void OnTokenComplementVisibleCountChanged(int value) { }

	// RVA: 0x186E250 Offset: 0x186E250 VA: 0x186E250
	protected void InitTokenView() { }

	// RVA: 0x186D848 Offset: 0x186D848 VA: 0x186D848
	protected void OnDestroyTokenView() { }

	// RVA: 0x1884BA4 Offset: 0x1884BA4 VA: 0x1884BA4
	protected void OnClickComsumeTokenBtn() { }

	// RVA: 0x1885128 Offset: 0x1885128 VA: 0x1885128
	private void TryStartStarPick() { }

	// RVA: 0x1884FD0 Offset: 0x1884FD0 VA: 0x1884FD0
	protected void ShowSpecTipsBtnClickAnim() { }

	// RVA: 0x1871330 Offset: 0x1871330 VA: 0x1871330
	private void UpdateTipsNumState() { }

	// RVA: 0x18713AC Offset: 0x18713AC VA: 0x18713AC
	protected void RefreshTipsLabelState() { }

	// RVA: 0x1870A20 Offset: 0x1870A20 VA: 0x1870A20
	private void InitShowTipsState(bool force = false) { }

	// RVA: 0x18851E4 Offset: 0x18851E4 VA: 0x18851E4
	private void UpdateShowTipsNum() { }

	// RVA: 0x1884D50 Offset: 0x1884D50 VA: 0x1884D50
	public void ShowTokenTipsDetail() { }

	// RVA: 0x18853B8 Offset: 0x18853B8 VA: 0x18853B8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1885618 Offset: 0x1885618 VA: 0x1885618
	private void <PlayProgressSubmitAnimatiom>b__86_0() { }

	[CompilerGenerated]
	// RVA: 0x1885624 Offset: 0x1885624 VA: 0x1885624
	private void <PlayProgressSubmitAnimatiom>b__86_1() { }

	[CompilerGenerated]
	// RVA: 0x18856C8 Offset: 0x18856C8 VA: 0x18856C8
	private void <OnProgressFinishCallback>b__87_0() { }

	[CompilerGenerated]
	// RVA: 0x1885868 Offset: 0x1885868 VA: 0x1885868
	private void <PlayStageSwitchAnim>b__109_0() { }

	[CompilerGenerated]
	// RVA: 0x18858D0 Offset: 0x18858D0 VA: 0x18858D0
	private void <OnClickStageSkipBtn>b__113_0() { }

	[CompilerGenerated]
	// RVA: 0x1885948 Offset: 0x1885948 VA: 0x1885948
	private void <SetFirstInVideoTimeout>b__134_0() { }

	[CompilerGenerated]
	// RVA: 0x1885950 Offset: 0x1885950 VA: 0x1885950
	private void <PlayZoomInAnim>b__143_0() { }

	[CompilerGenerated]
	// RVA: 0x18859B8 Offset: 0x18859B8 VA: 0x18859B8
	private void <BeginStarPickSession>b__250_0(UINIP26SYSStarPickSimulator.StarPickRound round) { }

	[CompilerGenerated]
	// RVA: 0x18859BC Offset: 0x18859BC VA: 0x18859BC
	private void <HideScoreRulePanel>b__291_0() { }

	[CompilerGenerated]
	// RVA: 0x1885B08 Offset: 0x1885B08 VA: 0x1885B08
	private void <ScheduleScoreRuleAutoHide>b__292_0() { }

	[CompilerGenerated]
	// RVA: 0x1885BBC Offset: 0x1885BBC VA: 0x1885BBC
	private void <ScheduleStarGuideIdle>b__344_0() { }

	[CompilerGenerated]
	// RVA: 0x1885C70 Offset: 0x1885C70 VA: 0x1885C70
	private void <HideShotContent>b__350_0() { }

	[CompilerGenerated]
	// RVA: 0x1885DA8 Offset: 0x1885DA8 VA: 0x1885DA8
	private void <ShowSpecTipsBtnClickAnim>b__372_0() { }

	// RVA: 0x1885E34 Offset: 0x1885E34 VA: 0x1885E34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1885E3C Offset: 0x1885E3C VA: 0x1885E3C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1885E44 Offset: 0x1885E44 VA: 0x1885E44
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x1885E4C Offset: 0x1885E4C VA: 0x1885E4C
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x1885E54 Offset: 0x1885E54 VA: 0x1885E54
	public bool <>iFixBaseProxy_AutoOpenPeakDayWndEnabled() { }

	// RVA: 0x1885E5C Offset: 0x1885E5C VA: 0x1885E5C
	public bool <>iFixBaseProxy_NeedRefreshPeakDayBtn() { }

	// RVA: 0x1885E64 Offset: 0x1885E64 VA: 0x1885E64
	public UIModelBigEvent.EBigEventEntranceID <>iFixBaseProxy_GetEntranceId() { }

	// RVA: 0x1885E6C Offset: 0x1885E6C VA: 0x1885E6C
	public void <>iFixBaseProxy_RefreshView() { }

	// RVA: 0x1885E74 Offset: 0x1885E74 VA: 0x1885E74
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x1885E7C Offset: 0x1885E7C VA: 0x1885E7C
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x1885E84 Offset: 0x1885E84 VA: 0x1885E84
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1885E8C Offset: 0x1885E8C VA: 0x1885E8C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1885E94 Offset: 0x1885E94 VA: 0x1885E94
	public void <>iFixBaseProxy_OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID P0) { }

	// RVA: 0x1885E9C Offset: 0x1885E9C VA: 0x1885E9C
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1885EA4 Offset: 0x1885EA4 VA: 0x1885EA4
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x1885EAC Offset: 0x1885EAC VA: 0x1885EAC
	public void <>iFixBaseProxy_OnTokenChangedCallback() { }

	// RVA: 0x1885EB4 Offset: 0x1885EB4 VA: 0x1885EB4
	public uint <>iFixBaseProxy_get_TokenId() { }

	// RVA: 0x1885EBC Offset: 0x1885EBC VA: 0x1885EBC
	public bool <>iFixBaseProxy_IsTokenEnough() { }

	// RVA: 0x1885EC4 Offset: 0x1885EC4 VA: 0x1885EC4
	public string <>iFixBaseProxy_GetMissionTokenValLocKey() { }

	// RVA: 0x1885ECC Offset: 0x1885ECC VA: 0x1885ECC
	public UIBigEventPeakDayWndBaseController <>iFixBaseProxy_GetPeakDayWndCtrl() { }

	// RVA: 0x1885ED4 Offset: 0x1885ED4 VA: 0x1885ED4
	public void <>iFixBaseProxy_RefreshPeakDayBtnView() { }

	// RVA: 0x1885EDC Offset: 0x1885EDC VA: 0x1885EDC
	public bool <>iFixBaseProxy_get_EnableTokenComplement() { }

	// RVA: 0x1885EE4 Offset: 0x1885EE4 VA: 0x1885EE4
	public Type <>iFixBaseProxy_GetTokenComplementWndType() { }

	// RVA: 0x1885EEC Offset: 0x1885EEC VA: 0x1885EEC
	public bool <>iFixBaseProxy_CanShowTokenComplementWnd() { }

	// RVA: 0x1885EF4 Offset: 0x1885EF4 VA: 0x1885EF4
	public void <>iFixBaseProxy_OnTokenComplementVisibleCountChanged(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EMainViewStatus // TypeDefIndex: 15146
{

	// Fields
	public int value__; // 0x0
	public const UINIP26SYSMainController.EMainViewStatus Null = 0;
	public const UINIP26SYSMainController.EMainViewStatus FirstIn = 1;
	public const UINIP26SYSMainController.EMainViewStatus ZoomIn = 2;
	public const UINIP26SYSMainController.EMainViewStatus Normal = 3;
	public const UINIP26SYSMainController.EMainViewStatus ZoomOut = 4;
	public const UINIP26SYSMainController.EMainViewStatus StageSwitch = 5;
	public const UINIP26SYSMainController.EMainViewStatus Close = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ScoreFlyTicket // TypeDefIndex: 15147
{

	// Fields
	public GameObject Effect; // 0x10
	public uint DelayKey; // 0x18
	public int Score; // 0x1C
	public int Rank; // 0x20

	// Methods

	// RVA: 0x18977D4 Offset: 0x18977D4 VA: 0x18977D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class StarShotSlide // TypeDefIndex: 15148
{

	// Fields
	public GameObject Item; // 0x10
	public Vector3 From; // 0x18
	public Vector3 To; // 0x24
	public bool HideOnComplete; // 0x30

	// Methods

	// RVA: 0x18977DC Offset: 0x18977DC VA: 0x18977DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass144_0 // TypeDefIndex: 15149
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x18977E4 Offset: 0x18977E4 VA: 0x18977E4
	public void .ctor() { }

	// RVA: 0x18977EC Offset: 0x18977EC VA: 0x18977EC
	internal void <PlayZoomOutAnim>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass170_0 // TypeDefIndex: 15150
{

	// Fields
	public uint ticket; // 0x10
	public int index; // 0x14
	public UINIP26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1897820 Offset: 0x1897820 VA: 0x1897820
	public void .ctor() { }

	// RVA: 0x1897828 Offset: 0x1897828 VA: 0x1897828
	internal void <PreloadStarBoardResources>b__0(uint completedTicket, bool success, Object resource) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass184_0 // TypeDefIndex: 15151
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public UINIP26SYSMainController.ScoreFlyTicket ticket; // 0x18

	// Methods

	// RVA: 0x1897854 Offset: 0x1897854 VA: 0x1897854
	public void .ctor() { }

	// RVA: 0x189785C Offset: 0x189785C VA: 0x189785C
	internal void <TryPlayStarScoreFly>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass249_0 // TypeDefIndex: 15152
{

	// Fields
	public int serial; // 0x10
	public UINIP26SYSMainController <>4__this; // 0x18
	public int summonCount; // 0x20

	// Methods

	// RVA: 0x1897880 Offset: 0x1897880 VA: 0x1897880
	public void .ctor() { }

	// RVA: 0x1897888 Offset: 0x1897888 VA: 0x1897888
	internal void <StartStarPick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass261_0 // TypeDefIndex: 15153
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public int serial; // 0x18

	// Methods

	// RVA: 0x18978C0 Offset: 0x18978C0 VA: 0x18978C0
	public void .ctor() { }

	// RVA: 0x18978C8 Offset: 0x18978C8 VA: 0x18978C8
	internal void <SettleStarPickThenExit>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass262_0 // TypeDefIndex: 15154
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public int serial; // 0x18

	// Methods

	// RVA: 0x18978EC Offset: 0x18978EC VA: 0x18978EC
	public void .ctor() { }

	// RVA: 0x18978F4 Offset: 0x18978F4 VA: 0x18978F4
	internal void <DelayStarPickExit>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass264_0 // TypeDefIndex: 15155
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public int serial; // 0x18

	// Methods

	// RVA: 0x189791C Offset: 0x189791C VA: 0x189791C
	public void .ctor() { }

	// RVA: 0x1897924 Offset: 0x1897924 VA: 0x1897924
	internal void <ScheduleMainBgmAfterStarPick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass267_0 // TypeDefIndex: 15156
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public EventLogger.EventTypeNightPartyLeaveCollectStars leaveLog; // 0x18
	public Action onDone; // 0x20

	// Methods

	// RVA: 0x18979DC Offset: 0x18979DC VA: 0x18979DC
	public void .ctor() { }

	// RVA: 0x18979E4 Offset: 0x18979E4 VA: 0x18979E4
	internal void <SubmitStarPickSettlement>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass269_0 // TypeDefIndex: 15157
{

	// Fields
	public int serial; // 0x10
	public UINIP26SYSMainController <>4__this; // 0x18
	public bool refund; // 0x20
	public Action onReturned; // 0x28

	// Methods

	// RVA: 0x1897B10 Offset: 0x1897B10 VA: 0x1897B10
	public void .ctor() { }

	// RVA: 0x1897B18 Offset: 0x1897B18 VA: 0x1897B18
	internal void <ExitStarPickToMain>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass270_0 // TypeDefIndex: 15158
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public int serial; // 0x18

	// Methods

	// RVA: 0x1897C54 Offset: 0x1897C54 VA: 0x1897C54
	public void .ctor() { }

	// RVA: 0x1897C5C Offset: 0x1897C5C VA: 0x1897C5C
	internal void <ScheduleStarPickProgressFly>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass328_0 // TypeDefIndex: 15159
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public int serial; // 0x18
	public bool showStar; // 0x1C

	// Methods

	// RVA: 0x1897D14 Offset: 0x1897D14 VA: 0x1897D14
	public void .ctor() { }

	// RVA: 0x1897D1C Offset: 0x1897D1C VA: 0x1897D1C
	internal void <TryDelayStarPickContainers>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass333_0 // TypeDefIndex: 15160
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public Action onDone; // 0x18

	// Methods

	// RVA: 0x1897DD8 Offset: 0x1897DD8 VA: 0x1897DD8
	public void .ctor() { }

	// RVA: 0x1897DE0 Offset: 0x1897DE0 VA: 0x1897DE0
	internal void <PlayStarPickLook>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 15161
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public List<UINetworkTexture> loadTextures; // 0x18

	// Methods

	// RVA: 0x1897EA8 Offset: 0x1897EA8 VA: 0x1897EA8
	public void .ctor() { }

	// RVA: 0x1897EB0 Offset: 0x1897EB0 VA: 0x1897EB0
	internal void <LoadCDNTextureMainView>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass85_0 // TypeDefIndex: 15162
{

	// Fields
	public UINIP26SYSMainController <>4__this; // 0x10
	public uint delayKey; // 0x18
	public GameObject progressFlyEffect; // 0x20
	public uint nextProgress; // 0x28

	// Methods

	// RVA: 0x1897FAC Offset: 0x1897FAC VA: 0x1897FAC
	public void .ctor() { }

	// RVA: 0x1897FB4 Offset: 0x1897FB4 VA: 0x1897FB4
	internal void <PlayProgressSubmitFlyEffect>b__0() { }
}
