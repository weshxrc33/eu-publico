// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIWL26SYSMainController : UIBigEventMainBaseController, UIModelWL26SYS.IWL26SYSContext, UIModelWL26SYS.IWL26SYSAnimation // TypeDefIndex: 15612
{

	// Fields
	private UIWL26SYSMainController.EMainViewStatus m_ViewStatus; // 0x25C
	private uint m_AnimDelayKey; // 0x260
	private bool m_IsFirstIn; // 0x264
	private UIWL26SYSCutSceneVideController m_CutSceneVideoController; // 0x268
	private bool m_IsCutSceneVideoPlaying; // 0x270
	private bool m_IsClearingCutSceneVideo; // 0x271
	private UIWL26SYSMainView m_View; // 0x278
	private UIModelWL26SYS m_ModelWL26SYS; // 0x280
	private bool m_InitData; // 0x288
	private bool m_Setting; // 0x289
	private int m_NavigationShowed; // 0x28C
	private bool m_TokenInit; // 0x290
	private bool m_IsAfterNewYear; // 0x291
	private UICommonGuideController m_FreeRollGuideController; // 0x298
	private int m_AmbienceLoopTicket; // 0x2A0
	private const string FREE_ROLL_GUIDE_LOC_KEY = "T_56_ZP_WL26_SYS_GUILD_ROLL";
	private bool m_EffectAsync; // 0x2A4
	[CompilerGenerated]
	private bool <IsPlaying>k__BackingField; // 0x2A5
	private List<UIWL26SYSBoardGridObject> m_BoardGridObjects; // 0x2A8
	private UIWL26SYSProgressStepObject m_ProgressStepObject; // 0x2B0
	private UIModelWL26SYS.WL26SYSBoardMap m_BoardMap; // 0x2B8
	private Queue<WL26SysRollResult> m_RollResultQueue; // 0x2C0
	private WL26SYSBoardMovemenResult m_PreviousBoardMovemenResult; // 0x2C8
	private WL26SYSBoardMovemenResult m_CurrentBoardMovemenResult; // 0x2D0
	private UIWL26SYSBoardDiceObject m_BoardDiceObject; // 0x2D8
	private UIWL26SYSSurplusDiceObject m_SurplusDiceObject; // 0x2E0
	private WL26SYSBoardFlowPlan m_BoardFlowPlan; // 0x2E8
	private uint m_CoreDelayKey; // 0x2F0
	private uint m_GoldenDicePromptDelayKey; // 0x2F4
	private List<IWL26SYSPromptObject> m_RunningPromptGo; // 0x2F8
	private List<UIModelWL26SYS.EffectBaseGo> m_EffectList; // 0x300
	private WL26SYSChessmanGo m_ChessmanGo; // 0x308
	private const float MOVING_DURATION = 0.15;
	private const float FAST_MOVING_SPEED = 2;
	private const float REWARD_FLY_DURATION = 0.3;
	private const float REWARD_FLY_DESTROY_DELAY = 0.1;
	private const float LAP_COMPLETE_UIFX_DURATION = 3;
	private uint m_CurrentFreeRollNum; // 0x310
	private uint m_TargetFreeRollNum; // 0x314
	private uint m_CurrentGoldenDice; // 0x318
	private bool m_IsFastMoving; // 0x31C
	private uint m_LuckyComboIndex; // 0x320
	private UIWL26SYSMainController.ESkipSettlementState m_SkipSettlementState; // 0x324
	private uint m_SkipSettlementVersion; // 0x328
	private uint m_SkipSettlementDelayKey; // 0x32C
	private uint m_SkipPendingLap; // 0x330
	private uint m_SkipPendingGoldenDice; // 0x334
	private bool m_IsTriggerEmptyGrid; // 0x338
	private List<WL26SYSYetiSpineGo> m_YetiSpines; // 0x340
	private GameObject m_YanhuaEffectGo; // 0x348
	private GameObject m_BackgroundEffectGo; // 0x350
	private ResourceID m_BackgroundEffectResId; // 0x358
	private bool m_IsFirstOpenSendGiftBtn; // 0x35C
	private List<UIWL26SYSMainController.ProgressRewardBoxGo> m_ProgressRewardBoxes; // 0x360
	private uint m_CurrentProgressVal; // 0x368
	private bool m_ShareReady; // 0x36C

	// Properties
	public bool isVaild { get; }
	protected override uint TokenId { get; }
	public bool IsFastMoving { get; }
	public bool IsPlaying { get; set; }
	protected override bool EnableTokenComplement { get; }

	// Methods

	// RVA: 0x1A11994 Offset: 0x1A11994 VA: 0x1A11994
	private void InitAnimView() { }

	// RVA: 0x1A11A98 Offset: 0x1A11A98 VA: 0x1A11A98
	private void TryShowMainPage() { }

	// RVA: 0x1A12030 Offset: 0x1A12030 VA: 0x1A12030
	private int IsNeedMainFirstInAnim() { }

	// RVA: 0x1A1234C Offset: 0x1A1234C VA: 0x1A1234C
	private void SaveMainFirstInAnim() { }

	// RVA: 0x1A11CB0 Offset: 0x1A11CB0 VA: 0x1A11CB0
	private bool PlayFristInAnim() { }

	// RVA: 0x1A12974 Offset: 0x1A12974 VA: 0x1A12974 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x1A11DE8 Offset: 0x1A11DE8 VA: 0x1A11DE8
	private float PlayZoomInAnim(string strAnim) { }

	// RVA: 0x1A12A64 Offset: 0x1A12A64 VA: 0x1A12A64
	private bool PlayZoomOutAnim(Action callback) { }

	// RVA: 0x1A133E0 Offset: 0x1A133E0 VA: 0x1A133E0
	private void OnViewZoomOutCallback() { }

	// RVA: 0x1A12C48 Offset: 0x1A12C48 VA: 0x1A12C48
	private void OnViewZoomInCallback() { }

	// RVA: 0x1A13BDC Offset: 0x1A13BDC VA: 0x1A13BDC
	private void ClearAnimationStatus() { }

	// RVA: 0x1A12720 Offset: 0x1A12720 VA: 0x1A12720
	private bool TryPlayFirstInVideo(bool canSkip) { }

	// RVA: 0x1A13D8C Offset: 0x1A13D8C VA: 0x1A13D8C
	private void OnCutSceneVideoStarted() { }

	// RVA: 0x1A13DE4 Offset: 0x1A13DE4 VA: 0x1A13DE4
	private void OnCutSceneVideoCompleted() { }

	// RVA: 0x1A13C98 Offset: 0x1A13C98 VA: 0x1A13C98
	private void ClearCutSceneVideo() { }

	// RVA: 0x1A12604 Offset: 0x1A12604 VA: 0x1A12604
	private bool CanPlayMainAnim(string strAnim) { }

	// RVA: 0x1A13EA8 Offset: 0x1A13EA8 VA: 0x1A13EA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A13F54 Offset: 0x1A13F54 VA: 0x1A13F54 Slot: 78
	public override ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x1A13FAC Offset: 0x1A13FAC VA: 0x1A13FAC Slot: 79
	public override EActivity.SubType GetActivitySubType() { }

	// RVA: 0x1A14004 Offset: 0x1A14004 VA: 0x1A14004 Slot: 80
	public override UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x1A14058 Offset: 0x1A14058 VA: 0x1A14058 Slot: 85
	public override UIBigEventPeakDayWndBaseController GetPeakDayWndCtrl() { }

	// RVA: 0x1A141C4 Offset: 0x1A141C4 VA: 0x1A141C4
	public bool get_isVaild() { }

	// RVA: 0x1A1424C Offset: 0x1A1424C VA: 0x1A1424C Slot: 98
	protected override uint get_TokenId() { }

	// RVA: 0x1A142BC Offset: 0x1A142BC VA: 0x1A142BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A145E8 Offset: 0x1A145E8 VA: 0x1A145E8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1A14D60 Offset: 0x1A14D60 VA: 0x1A14D60 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x1A14DE0 Offset: 0x1A14DE0 VA: 0x1A14DE0 Slot: 84
	protected override bool AutoOpenPeakDayWndEnabled() { }

	// RVA: 0x1A14E34 Offset: 0x1A14E34 VA: 0x1A14E34 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1A15110 Offset: 0x1A15110 VA: 0x1A15110 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1A146DC Offset: 0x1A146DC VA: 0x1A146DC
	private void StopAmbienceLoop() { }

	// RVA: 0x1A154B8 Offset: 0x1A154B8 VA: 0x1A154B8 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x1A1358C Offset: 0x1A1358C VA: 0x1A1358C
	public bool OpenBigEventEntranceID(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x1A155D4 Offset: 0x1A155D4 VA: 0x1A155D4
	private UIPopupWindowController OpenEntranceController(Type type) { }

	// RVA: 0x1A11B74 Offset: 0x1A11B74 VA: 0x1A11B74
	private void ShowDefaultView(bool isDefault) { }

	// RVA: 0x1A14554 Offset: 0x1A14554 VA: 0x1A14554
	private void InitView() { }

	// RVA: 0x1A11C14 Offset: 0x1A11C14 VA: 0x1A11C14
	private void OnStartShowMainPageCallback() { }

	// RVA: 0x1A12DD0 Offset: 0x1A12DD0 VA: 0x1A12DD0
	private void RefreshBgCDN() { }

	// RVA: 0x1A170D8 Offset: 0x1A170D8 VA: 0x1A170D8 Slot: 97
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1A17174 Offset: 0x1A17174 VA: 0x1A17174 Slot: 96
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1A1746C Offset: 0x1A1746C VA: 0x1A1746C
	private void OnSettingCallback() { }

	// RVA: 0x1A17574 Offset: 0x1A17574 VA: 0x1A17574
	private void OnInfoCallback() { }

	// RVA: 0x1A13880 Offset: 0x1A13880 VA: 0x1A13880
	private void TryShowFreeRollGuide() { }

	// RVA: 0x1A14784 Offset: 0x1A14784 VA: 0x1A14784
	private void ClearFreeRollGuide() { }

	// RVA: 0x1A175EC Offset: 0x1A175EC VA: 0x1A175EC
	private void OnProgressCallback() { }

	// RVA: 0x1A17644 Offset: 0x1A17644 VA: 0x1A17644
	private void OnProgressRewardCallback() { }

	// RVA: 0x1A1769C Offset: 0x1A1769C VA: 0x1A1769C
	private void OnRedCallback() { }

	// RVA: 0x1A18AFC Offset: 0x1A18AFC VA: 0x1A18AFC Slot: 102
	protected override void OnTokenChangedCallback() { }

	// RVA: 0x1A18FC4 Offset: 0x1A18FC4 VA: 0x1A18FC4 Slot: 122
	public bool get_IsFastMoving() { }

	[CompilerGenerated]
	// RVA: 0x1A1901C Offset: 0x1A1901C VA: 0x1A1901C Slot: 121
	public bool get_IsPlaying() { }

	[CompilerGenerated]
	// RVA: 0x1A19024 Offset: 0x1A19024 VA: 0x1A19024
	private void set_IsPlaying(bool value) { }

	// RVA: 0x1A16DB8 Offset: 0x1A16DB8 VA: 0x1A16DB8
	private void InitYetiSpines() { }

	// RVA: 0x1A134A0 Offset: 0x1A134A0 VA: 0x1A134A0
	private void StartYetiSpecialLoops() { }

	// RVA: 0x1A19330 Offset: 0x1A19330 VA: 0x1A19330
	private void ClearYetiSpines() { }

	// RVA: 0x1A19488 Offset: 0x1A19488 VA: 0x1A19488
	private void UpdateYetiSpines(float deltaTime) { }

	// RVA: 0x1A12F58 Offset: 0x1A12F58 VA: 0x1A12F58
	private void RefreshBackgroundEffect() { }

	// RVA: 0x1A1958C Offset: 0x1A1958C VA: 0x1A1958C
	private void DestroyBackgroundEffect() { }

	// RVA: 0x1A131C8 Offset: 0x1A131C8 VA: 0x1A131C8
	private void CreateYanhuaEffect() { }

	// RVA: 0x1A196B0 Offset: 0x1A196B0 VA: 0x1A196B0
	private bool IsAfterNewYearFirstIn() { }

	// RVA: 0x1A19778 Offset: 0x1A19778 VA: 0x1A19778
	private void SaveAfterNewYearFirstIn() { }

	// RVA: 0x1A1983C Offset: 0x1A1983C VA: 0x1A1983C
	private string GetAfterNewYearFirstInKey() { }

	// RVA: 0x1A19AC8 Offset: 0x1A19AC8 VA: 0x1A19AC8
	private void DestroyYanhuaEffect() { }

	// RVA: 0x1A1902C Offset: 0x1A1902C VA: 0x1A1902C
	private Transform GetYetiSpineRoot(int index) { }

	// RVA: 0x1A19118 Offset: 0x1A19118 VA: 0x1A19118
	private ResourceID GetYetiResourceID(int index) { }

	// RVA: 0x1A16910 Offset: 0x1A16910 VA: 0x1A16910
	private void InitCoreView() { }

	// RVA: 0x1A17FE0 Offset: 0x1A17FE0 VA: 0x1A17FE0
	private void CreateBoardMapView() { }

	// RVA: 0x1A14F94 Offset: 0x1A14F94 VA: 0x1A14F94
	private void ResetBoardMapData() { }

	// RVA: 0x1A19BC4 Offset: 0x1A19BC4 VA: 0x1A19BC4
	private void ResetProgressStepView() { }

	// RVA: 0x1A15224 Offset: 0x1A15224 VA: 0x1A15224
	private void ClearCoreView(bool cancelGridPresentation = true) { }

	// RVA: 0x1A14868 Offset: 0x1A14868 VA: 0x1A14868
	private void DestroyCoreView() { }

	// RVA: 0x1A1A494 Offset: 0x1A1A494 VA: 0x1A1A494
	private void Update() { }

	// RVA: 0x1A1A8A4 Offset: 0x1A1A8A4 VA: 0x1A1A8A4 Slot: 113
	public void PlayBoardFlow(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A1B0A8 Offset: 0x1A1B0A8 VA: 0x1A1B0A8
	private void PlayDiceFlow(WL26SYSRollDiceFlowData flow) { }

	// RVA: 0x1A1B28C Offset: 0x1A1B28C VA: 0x1A1B28C
	private void PlayDicePromptFlow(WL26SYSDicePromptFlowData flow) { }

	// RVA: 0x1A1C144 Offset: 0x1A1C144 VA: 0x1A1C144
	private IWL26SYSPromptObject GetDicePromptObject(WL26SYSDicePromptFlowData flow) { }

	// RVA: 0x1A1AE68 Offset: 0x1A1AE68 VA: 0x1A1AE68
	private void PlayLuckyComboRoundFlow(WL26SYSLuckyComboRoundFlowData flow) { }

	// RVA: 0x1A1C93C Offset: 0x1A1C93C VA: 0x1A1C93C
	private void PlayChessmanReachEffect(WL26SYSChessmanReachGridFlowData flow) { }

	// RVA: 0x1A1B4A4 Offset: 0x1A1B4A4 VA: 0x1A1B4A4
	private void PlayChessmanMoving(WL26SYSChessmanPassGridFlowData flow) { }

	// RVA: 0x1A1D078 Offset: 0x1A1D078 VA: 0x1A1D078
	private void PlaySnowOwlDisappearAnimation(WL26SYSChessmanPassGridFlowData flow) { }

	// RVA: 0x1A1B6BC Offset: 0x1A1B6BC VA: 0x1A1B6BC
	private void PlayChessmanReachGridFlow(WL26SYSChessmanReachGridFlowData flow) { }

	// RVA: 0x1A1B948 Offset: 0x1A1B948 VA: 0x1A1B948
	private void PlayRewardGainFlow(WL26SYSRewardGainFlowData flow) { }

	// RVA: 0x1A1BB40 Offset: 0x1A1BB40 VA: 0x1A1BB40
	private void PlayRewardCollapseFlow(WL26SYSRewardCollapseFlowData flow) { }

	// RVA: 0x1A1BD14 Offset: 0x1A1BD14 VA: 0x1A1BD14
	private void PlayGuaranteeRewardCollapseFlow(WL26SYSGuaranteeRewardCollapseFlowData flow) { }

	// RVA: 0x1A1D2F8 Offset: 0x1A1D2F8 VA: 0x1A1D2F8
	private float StartGuaranteeRewardCollapse(WL26SYSGuaranteeRewardCollapseFlowData flow) { }

	// RVA: 0x1A1CE00 Offset: 0x1A1CE00 VA: 0x1A1CE00
	private void PlayGridObjectReachEffect(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A1D454 Offset: 0x1A1D454 VA: 0x1A1D454
	private bool TryPlayGridObjectFlow(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A1D904 Offset: 0x1A1D904 VA: 0x1A1D904
	private void OnGridObjectFlowPresentationFinished(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A1D844 Offset: 0x1A1D844 VA: 0x1A1D844
	private static int GetFlowGridIndex(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A1D9DC Offset: 0x1A1D9DC VA: 0x1A1D9DC Slot: 114
	public void CompleteBoardFlow(IWL26SYSBoardFlowData flow, EWL26SYSBoardFlowFinishReason reason) { }

	// RVA: 0x1A176F8 Offset: 0x1A176F8 VA: 0x1A176F8
	private void OnRollDiceCallback(CSConsumeWL26SysTokenRes res) { }

	// RVA: 0x1A17ADC Offset: 0x1A17ADC VA: 0x1A17ADC
	private void OnEmptyGridCallback() { }

	// RVA: 0x1A137FC Offset: 0x1A137FC VA: 0x1A137FC
	private void OnGoldenDiceCallback() { }

	[IDTag(1)]
	// RVA: 0x1A1D268 Offset: 0x1A1D268 VA: 0x1A1D268
	private bool OpenRollRewardWnd(Action closeAction) { }

	[IDTag(0)]
	// RVA: 0x1A1DD68 Offset: 0x1A1DD68 VA: 0x1A1DD68
	private bool OpenRollRewardWnd(ExchangeChangeData rewards, Action closeAction) { }

	// RVA: 0x1A1DE4C Offset: 0x1A1DE4C VA: 0x1A1DE4C
	private void ExecuteRollFailed() { }

	// RVA: 0x1A1DB7C Offset: 0x1A1DB7C VA: 0x1A1DB7C
	private void StartRollDice() { }

	// RVA: 0x1A1E028 Offset: 0x1A1E028 VA: 0x1A1E028
	private void OnBoardFlowPlanCompleted() { }

	// RVA: 0x1A1E0E4 Offset: 0x1A1E0E4 VA: 0x1A1E0E4
	private void OnClickConsumeTokenBtn() { }

	// RVA: 0x1A1E5AC Offset: 0x1A1E5AC VA: 0x1A1E5AC
	private void OnToggleAllIn() { }

	// RVA: 0x1A1E674 Offset: 0x1A1E674 VA: 0x1A1E674
	private void OnClickSkipBtn() { }

	// RVA: 0x1A1DA70 Offset: 0x1A1DA70 VA: 0x1A1DA70
	private void RefreshSkipView() { }

	// RVA: 0x1A18B7C Offset: 0x1A18B7C VA: 0x1A18B7C
	private void RefreshConsumeTokenView(bool forceRefresh = false) { }

	// RVA: 0x1A19DDC Offset: 0x1A19DDC VA: 0x1A19DDC
	private void RefreshGoldenDiceView(bool forceRefresh = false, bool forcePrompt = false) { }

	// RVA: 0x1A1CBB0 Offset: 0x1A1CBB0 VA: 0x1A1CBB0
	private UIWL26SYSBoardGridObject GetBoardGridObject(IWL26SYSBoardGridData data) { }

	// RVA: 0x1A1BFC0 Offset: 0x1A1BFC0 VA: 0x1A1BFC0
	private void Schedule(float delay, Action callback) { }

	// RVA: 0x1A1A0DC Offset: 0x1A1A0DC VA: 0x1A1A0DC
	private void CancelCorePresentation(bool cancelGridPresentation = true, bool resetPlayingState = true) { }

	// RVA: 0x1A1E6EC Offset: 0x1A1E6EC VA: 0x1A1E6EC
	public bool TrySkipCorePresentation() { }

	// RVA: 0x1A1EBB0 Offset: 0x1A1EBB0 VA: 0x1A1EBB0
	private void BeginSkipSettlement() { }

	// RVA: 0x1A1EC54 Offset: 0x1A1EC54 VA: 0x1A1EC54
	private void BeginSkipLapSettlement(uint version) { }

	// RVA: 0x1A1F3A4 Offset: 0x1A1F3A4 VA: 0x1A1F3A4
	private void OnSkipGoldenDiceFlyEffectCallback(uint version, uint val) { }

	// RVA: 0x1A1F54C Offset: 0x1A1F54C VA: 0x1A1F54C
	private void OnSkipLapProgressFlyEffectCallback(uint version, uint val) { }

	// RVA: 0x1A1EF00 Offset: 0x1A1EF00 VA: 0x1A1EF00
	private bool IsSkipSettlementActive(uint version, UIWL26SYSMainController.ESkipSettlementState state) { }

	// RVA: 0x1A1EFA8 Offset: 0x1A1EFA8 VA: 0x1A1EFA8
	private void FinishSkipSettlement(uint version) { }

	// RVA: 0x1A1EAE4 Offset: 0x1A1EAE4 VA: 0x1A1EAE4
	private void ClearSkipSettlement() { }

	// RVA: 0x1A1DEAC Offset: 0x1A1DEAC VA: 0x1A1DEAC
	private void FinishRollPresentation() { }

	// RVA: 0x1A1BEA4 Offset: 0x1A1BEA4 VA: 0x1A1BEA4
	private float RefreshEmptyGrids() { }

	// RVA: 0x1A19C94 Offset: 0x1A19C94 VA: 0x1A19C94
	private void RefreshChessmanPosition() { }

	// RVA: 0x1A1CF20 Offset: 0x1A1CF20 VA: 0x1A1CF20
	private float MoveChessmanTo(UIWL26SYSBoardGridObject grid, float duration) { }

	// RVA: 0x1A1F83C Offset: 0x1A1F83C VA: 0x1A1F83C Slot: 115
	public float PlayFriendGirdEffect(Vector3 position, uint freeRollNum, uint goldenDice) { }

	// RVA: 0x1A1FEFC Offset: 0x1A1FEFC VA: 0x1A1FEFC
	private void OnFreeRollFlyEffectCallback(uint val) { }

	// RVA: 0x1A1F4D8 Offset: 0x1A1F4D8 VA: 0x1A1F4D8
	private void OnGoldenDiceFlyEffectCallback(uint val) { }

	// RVA: 0x1A1FF6C Offset: 0x1A1FF6C VA: 0x1A1FF6C Slot: 117
	public float PlaySnowOwlAppearEffect(Vector3 position, EWL26SYSChessmanMovementDirection direction, out float catchDelay) { }

	// RVA: 0x1A2004C Offset: 0x1A2004C VA: 0x1A2004C Slot: 118
	public float PlayAuroraEffect(string animationName, float duration) { }

	// RVA: 0x1A200F4 Offset: 0x1A200F4 VA: 0x1A200F4 Slot: 119
	public void ShowChessman(Vector3 position, EWL26SYSChessmanMovementDirection direction) { }

	// RVA: 0x1A201AC Offset: 0x1A201AC VA: 0x1A201AC Slot: 120
	public void HideChessman() { }

	// RVA: 0x1A1C460 Offset: 0x1A1C460 VA: 0x1A1C460 Slot: 128
	public IWL26SYSPromptObject GetPromptObject(EWL26SYSPromptType type) { }

	// RVA: 0x1A20214 Offset: 0x1A20214 VA: 0x1A20214
	private bool IsExclusivePrompt(EWL26SYSPromptType type) { }

	// RVA: 0x1A2027C Offset: 0x1A2027C VA: 0x1A2027C
	private void StopOtherExclusivePromptObjects(EWL26SYSPromptType type) { }

	[IDTag(1)]
	// RVA: 0x1A205BC Offset: 0x1A205BC VA: 0x1A205BC Slot: 116
	public float PlayCompletedLapPrompt(uint completedLap) { }

	[IDTag(0)]
	// RVA: 0x1A1F1A4 Offset: 0x1A1F1A4 VA: 0x1A1F1A4
	private float PlayCompletedLapPrompt(uint completedLap, uint goldenDice, Action<uint> goldenDiceCallback, Action<uint> progressCallback) { }

	// RVA: 0x1A20844 Offset: 0x1A20844 VA: 0x1A20844
	private void PlayCompletedLapFlyEffect(uint completedLap, uint goldenDice, Vector3 lapPosition, Vector3 dicePosition, Action<uint> goldenDiceCallback, Action<uint> progressCallback) { }

	// RVA: 0x1A20CF8 Offset: 0x1A20CF8 VA: 0x1A20CF8
	private void PlayCompletedLapProgressFlyEffect(Vector3 position, uint completedLap, Action<uint> callback) { }

	// RVA: 0x1A1A690 Offset: 0x1A1A690 VA: 0x1A1A690
	private void UpdatePromptObjects() { }

	// RVA: 0x1A1E8B0 Offset: 0x1A1E8B0 VA: 0x1A1E8B0
	private void ClearPromptObjects() { }

	// RVA: 0x1A211CC Offset: 0x1A211CC VA: 0x1A211CC Slot: 123
	public bool PlayFlyCallbackEffect4Progress(ResourceID resId, Vector3 from, float delay, float duration, float destroyDelay, bool isCallback, uint val) { }

	// RVA: 0x1A216E8 Offset: 0x1A216E8 VA: 0x1A216E8
	private void OnProgressFlyEffectLoaded(GameObject effectGo) { }

	// RVA: 0x1A1F634 Offset: 0x1A1F634 VA: 0x1A1F634
	private void OnCompletdLapFlyEffectCallback(uint val) { }

	// RVA: 0x1A21938 Offset: 0x1A21938 VA: 0x1A21938 Slot: 124
	public void PlayFlyLinearEffect(ResourceID resId, Vector3 from, Vector3 to, float delay, float duration, float destroyDelay) { }

	// RVA: 0x1A21CC4 Offset: 0x1A21CC4 VA: 0x1A21CC4 Slot: 125
	public void PlayFlyBezierEffect(ResourceID resId, Vector3 from, Vector3 to, float height, float delay, float duration, float destroyDelay) { }

	// RVA: 0x1A1FE80 Offset: 0x1A1FE80 VA: 0x1A1FE80
	private float GetPresentationDuration(float duration) { }

	[IDTag(0)]
	// RVA: 0x1A20638 Offset: 0x1A20638 VA: 0x1A20638 Slot: 126
	public void PlayUIFXEffect(ResourceID resId, float delay, float duration, Transform parent) { }

	[IDTag(1)]
	// RVA: 0x1A22064 Offset: 0x1A22064 VA: 0x1A22064 Slot: 127
	public void PlayUIFXEffect(ResourceID resId, float delay, float duration, Transform parent, Vector3 localPosition) { }

	// RVA: -1 Offset: -1 Slot: 129
	public T OpenChildController<T>(Transform parent, Vector3 localPosition) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79EAA7C Offset: 0x79EAA7C VA: 0x79EAA7C
	|-UIWL26SYSMainController.OpenChildController<object>
	*/

	// RVA: 0x1A16034 Offset: 0x1A16034 VA: 0x1A16034
	private void InitEntranceView() { }

	// RVA: 0x1A22918 Offset: 0x1A22918 VA: 0x1A22918 Slot: 99
	protected override bool IsTokenEnough() { }

	// RVA: 0x1A14BD4 Offset: 0x1A14BD4 VA: 0x1A14BD4
	private void DestroyEntranceView() { }

	// RVA: 0x1A222BC Offset: 0x1A222BC VA: 0x1A222BC
	private void SetEntranceCdnAndBubbleView() { }

	// RVA: 0x1A2259C Offset: 0x1A2259C VA: 0x1A2259C
	private void InitCommonEntranceView() { }

	// RVA: 0x1A229D4 Offset: 0x1A229D4 VA: 0x1A229D4 Slot: 94
	protected override void OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x1A22A60 Offset: 0x1A22A60 VA: 0x1A22A60 Slot: 89
	protected override void OnBtnPeakDayClick() { }

	// RVA: 0x1A22B28 Offset: 0x1A22B28 VA: 0x1A22B28 Slot: 90
	protected override void RefreshPeakDayBtnView() { }

	// RVA: 0x1A22D28 Offset: 0x1A22D28 VA: 0x1A22D28
	private void OnClickMissionBtn() { }

	// RVA: 0x1A22E78 Offset: 0x1A22E78 VA: 0x1A22E78
	private void OnClickGameplayBtn() { }

	// RVA: 0x1A22FC8 Offset: 0x1A22FC8 VA: 0x1A22FC8
	private void OnClickSendGiftBtn() { }

	// RVA: 0x1A1646C Offset: 0x1A1646C VA: 0x1A1646C
	private void InitProgressView() { }

	// RVA: 0x1A2324C Offset: 0x1A2324C VA: 0x1A2324C
	private void OnProgressRewardBoxClick(int index, Vector3 position) { }

	// RVA: 0x1A14A9C Offset: 0x1A14A9C VA: 0x1A14A9C
	private void DestroyProgressView() { }

	// RVA: 0x1A1537C Offset: 0x1A1537C VA: 0x1A1537C
	private void ClearProgressView() { }

	// RVA: 0x1A17CF8 Offset: 0x1A17CF8 VA: 0x1A17CF8
	private void InitProgressInfo() { }

	// RVA: 0x1A16CB0 Offset: 0x1A16CB0 VA: 0x1A16CB0
	private void RefreshProgressInfo() { }

	// RVA: 0x1A21830 Offset: 0x1A21830 VA: 0x1A21830
	private void SetProgressValue(uint val) { }

	// RVA: 0x1A18A14 Offset: 0x1A18A14 VA: 0x1A18A14
	private void SetProgressStatus() { }

	// RVA: 0x1A233E4 Offset: 0x1A233E4 VA: 0x1A233E4
	private void RefreshProgressValue(uint progress) { }

	// RVA: 0x1A1579C Offset: 0x1A1579C VA: 0x1A1579C
	private void InitTopLeftView() { }

	// RVA: 0x1A14D0C Offset: 0x1A14D0C VA: 0x1A14D0C
	private void DestroyTopLeftView() { }

	// RVA: 0x1A17CA4 Offset: 0x1A17CA4 VA: 0x1A17CA4
	private void RefreshTopLeftView() { }

	// RVA: 0x1A234AC Offset: 0x1A234AC VA: 0x1A234AC
	private void OnClickRuleBtn() { }

	// RVA: 0x1A236A8 Offset: 0x1A236A8 VA: 0x1A236A8 Slot: 104
	protected override bool get_EnableTokenComplement() { }

	// RVA: 0x1A23700 Offset: 0x1A23700 VA: 0x1A23700 Slot: 105
	protected override Type GetTokenComplementWndType() { }

	// RVA: 0x1A237C0 Offset: 0x1A237C0 VA: 0x1A237C0 Slot: 106
	protected override bool CanShowTokenComplementWnd() { }

	// RVA: 0x1A15AAC Offset: 0x1A15AAC VA: 0x1A15AAC
	private void InitTopRightView() { }

	// RVA: 0x1A15E78 Offset: 0x1A15E78 VA: 0x1A15E78
	private void InitTokenComplement() { }

	// RVA: 0x1A23820 Offset: 0x1A23820 VA: 0x1A23820
	private void OnShareCdnSuccessCallback() { }

	// RVA: 0x1A14C28 Offset: 0x1A14C28 VA: 0x1A14C28
	private void DestroyTopRightView() { }

	// RVA: 0x1A15464 Offset: 0x1A15464 VA: 0x1A15464
	private void ClearTopRightView() { }

	// RVA: 0x1A17B70 Offset: 0x1A17B70 VA: 0x1A17B70
	private void RefreshTopRightView() { }

	// RVA: 0x1A23984 Offset: 0x1A23984 VA: 0x1A23984
	private void OnClickCloseBtn() { }

	// RVA: 0x1A23A3C Offset: 0x1A23A3C VA: 0x1A23A3C
	private void OnClickTokenBtn() { }

	// RVA: 0x1A1E37C Offset: 0x1A1E37C VA: 0x1A1E37C
	private void OpenTokenTipsWnd() { }

	// RVA: 0x1A23B4C Offset: 0x1A23B4C VA: 0x1A23B4C
	private void OnClickShareBtn() { }

	// RVA: 0x1A23D44 Offset: 0x1A23D44 VA: 0x1A23D44 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1A23EC0 Offset: 0x1A23EC0 VA: 0x1A23EC0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1A2403C Offset: 0x1A2403C VA: 0x1A2403C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1A240C4 Offset: 0x1A240C4 VA: 0x1A240C4
	private void <PlayZoomInAnim>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x1A240CC Offset: 0x1A240CC VA: 0x1A240CC
	private void <TryShowFreeRollGuide>b__61_0() { }

	[CompilerGenerated]
	// RVA: 0x1A240DC Offset: 0x1A240DC VA: 0x1A240DC
	private void <RefreshGoldenDiceView>b__159_0() { }

	// RVA: 0x1A2410C Offset: 0x1A2410C VA: 0x1A2410C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }

	// RVA: 0x1A24114 Offset: 0x1A24114 VA: 0x1A24114
	public ELimitedEvent.EventID <>iFixBaseProxy_GetBigEventId() { }

	// RVA: 0x1A2411C Offset: 0x1A2411C VA: 0x1A2411C
	public EActivity.SubType <>iFixBaseProxy_GetActivitySubType() { }

	// RVA: 0x1A24124 Offset: 0x1A24124 VA: 0x1A24124
	public UIModelBigEvent.EBigEventEntranceID <>iFixBaseProxy_GetEntranceId() { }

	// RVA: 0x1A2412C Offset: 0x1A2412C VA: 0x1A2412C
	public UIBigEventPeakDayWndBaseController <>iFixBaseProxy_GetPeakDayWndCtrl() { }

	// RVA: 0x1A24134 Offset: 0x1A24134 VA: 0x1A24134
	public uint <>iFixBaseProxy_get_TokenId() { }

	// RVA: 0x1A2413C Offset: 0x1A2413C VA: 0x1A2413C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A24144 Offset: 0x1A24144 VA: 0x1A24144
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1A2414C Offset: 0x1A2414C VA: 0x1A2414C
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x1A24154 Offset: 0x1A24154 VA: 0x1A24154
	public bool <>iFixBaseProxy_AutoOpenPeakDayWndEnabled() { }

	// RVA: 0x1A2415C Offset: 0x1A2415C VA: 0x1A2415C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1A24164 Offset: 0x1A24164 VA: 0x1A24164
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1A2416C Offset: 0x1A2416C VA: 0x1A2416C
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x1A24174 Offset: 0x1A24174 VA: 0x1A24174
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x1A2417C Offset: 0x1A2417C VA: 0x1A2417C
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x1A24184 Offset: 0x1A24184 VA: 0x1A24184
	public void <>iFixBaseProxy_OnTokenChangedCallback() { }

	// RVA: 0x1A2418C Offset: 0x1A2418C VA: 0x1A2418C
	public bool <>iFixBaseProxy_IsTokenEnough() { }

	// RVA: 0x1A24194 Offset: 0x1A24194 VA: 0x1A24194
	public void <>iFixBaseProxy_OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID P0) { }

	// RVA: 0x1A2419C Offset: 0x1A2419C VA: 0x1A2419C
	public void <>iFixBaseProxy_OnBtnPeakDayClick() { }

	// RVA: 0x1A241A4 Offset: 0x1A241A4 VA: 0x1A241A4
	public void <>iFixBaseProxy_RefreshPeakDayBtnView() { }

	// RVA: 0x1A241AC Offset: 0x1A241AC VA: 0x1A241AC
	public bool <>iFixBaseProxy_get_EnableTokenComplement() { }

	// RVA: 0x1A241B4 Offset: 0x1A241B4 VA: 0x1A241B4
	public Type <>iFixBaseProxy_GetTokenComplementWndType() { }

	// RVA: 0x1A241BC Offset: 0x1A241BC VA: 0x1A241BC
	public bool <>iFixBaseProxy_CanShowTokenComplementWnd() { }

	// RVA: 0x1A241C4 Offset: 0x1A241C4 VA: 0x1A241C4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1A241CC Offset: 0x1A241CC VA: 0x1A241CC
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EMainViewStatus // TypeDefIndex: 15590
{

	// Fields
	public int value__; // 0x0
	public const UIWL26SYSMainController.EMainViewStatus Null = 0;
	public const UIWL26SYSMainController.EMainViewStatus FirstIn = 1;
	public const UIWL26SYSMainController.EMainViewStatus ZoomIn = 2;
	public const UIWL26SYSMainController.EMainViewStatus Normal = 3;
	public const UIWL26SYSMainController.EMainViewStatus ZoomOut = 4;
	public const UIWL26SYSMainController.EMainViewStatus Close = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ESkipSettlementState // TypeDefIndex: 15591
{

	// Fields
	public int value__; // 0x0
	public const UIWL26SYSMainController.ESkipSettlementState None = 0;
	public const UIWL26SYSMainController.ESkipSettlementState WaitingReward = 1;
	public const UIWL26SYSMainController.ESkipSettlementState PlayingLap = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private abstract class ProgressRewardBoxGo // TypeDefIndex: 15593
{

	// Fields
	protected GameObject gameObject; // 0x10
	protected UIModelWL26SYS.Status m_Status; // 0x18
	protected UILabel m_ProgressLabel; // 0x20
	protected UIButton m_BoxBtn; // 0x28
	protected GameObject m_NormalBoxGo; // 0x30
	protected GameObject m_OpenBoxGo; // 0x38
	protected GameObject m_ClaimableGo; // 0x40
	protected GameObject m_NormalBoxAnimationGo; // 0x48
	protected Action<int, Vector3> m_OnClickCallback; // 0x50
	protected int m_Index; // 0x58
	protected uint m_Progress; // 0x5C

	// Methods

	// RVA: 0x1A241D4 Offset: 0x1A241D4 VA: 0x1A241D4
	public void .ctor(UIBigEventPorgressRewardBoxView view, int index) { }

	// RVA: 0x1A2439C Offset: 0x1A2439C VA: 0x1A2439C
	public UIWL26SYSMainController.ProgressRewardBoxGo AddCallback(Action<int, Vector3> onClickCallback) { }

	//  Slot: 4
	public abstract void Init(UIModelWL26SYS.IProgress data);

	// RVA: 0x1A2440C Offset: 0x1A2440C VA: 0x1A2440C Slot: 5
	public virtual void Init(UIModelWL26SYS.Status status, uint progress) { }

	//  Slot: 6
	public abstract void Refersh();

	//  Slot: 7
	public abstract bool Refersh(uint val);

	// RVA: 0x1A24528 Offset: 0x1A24528 VA: 0x1A24528 Slot: 8
	protected virtual void RefershView() { }

	// RVA: 0x1A2474C Offset: 0x1A2474C VA: 0x1A2474C Slot: 9
	public virtual void Clear() { }

	// RVA: 0x1A247A0 Offset: 0x1A247A0 VA: 0x1A247A0 Slot: 10
	public virtual void Destroy() { }

	// RVA: 0x1A248F8 Offset: 0x1A248F8 VA: 0x1A248F8
	private void OnClickBoxBtn() { }

	// RVA: 0x1A24A08 Offset: 0x1A24A08 VA: 0x1A24A08 Slot: 11
	public virtual void OnProgressRewardBoxClick(int index, Vector3 position) { }

	// RVA: 0x1A25B60 Offset: 0x1A25B60 VA: 0x1A25B60
	public bool GetItemBoxShowData(uint originalItemId, out List<BaseItemInfo> itemList, out string desc) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15592
{

	// Fields
	public static readonly UIWL26SYSMainController.ProgressRewardBoxGo.<>c <>9; // 0x0
	public static Converter<BundleShowData, BaseItemInfo> <>9__22_0; // 0x8
	public static Converter<OptionalBundleShowData, BaseItemInfo> <>9__22_1; // 0x10
	public static Converter<TreasureBoxShowData, BaseItemInfo> <>9__22_2; // 0x18

	// Methods

	// RVA: 0x1A26014 Offset: 0x1A26014 VA: 0x1A26014
	private static void .cctor() { }

	// RVA: 0x1A26078 Offset: 0x1A26078 VA: 0x1A26078
	public void .ctor() { }

	// RVA: 0x1A26080 Offset: 0x1A26080 VA: 0x1A26080
	internal BaseItemInfo <GetItemBoxShowData>b__22_0(BundleShowData temp) { }

	// RVA: 0x1A26108 Offset: 0x1A26108 VA: 0x1A26108
	internal BaseItemInfo <GetItemBoxShowData>b__22_1(OptionalBundleShowData temp) { }

	// RVA: 0x1A26190 Offset: 0x1A26190 VA: 0x1A26190
	internal BaseItemInfo <GetItemBoxShowData>b__22_2(TreasureBoxShowData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class NormalRewardBoxGo : UIWL26SYSMainController.ProgressRewardBoxGo // TypeDefIndex: 15594
{

	// Fields
	protected GameObject m_NormalBoxIcon; // 0x60
	protected UINetworkTexture m_NormalBoxTexture; // 0x68
	protected GameObject m_OpenlBoxIcon; // 0x70
	protected UINetworkTexture m_OpenlBoxTexture; // 0x78
	protected GameObject m_IconUIFXTrans; // 0x80
	protected bool isNormal; // 0x88
	protected UIModelWL26SYS.INormalProgress m_ProgressData; // 0x90

	// Methods

	// RVA: 0x1A26218 Offset: 0x1A26218 VA: 0x1A26218
	public void .ctor(UIBigEventNormalProgressRewardBoxView view, int index) { }

	// RVA: 0x1A26298 Offset: 0x1A26298 VA: 0x1A26298 Slot: 4
	public override void Init(UIModelWL26SYS.IProgress data) { }

	// RVA: 0x1A269DC Offset: 0x1A269DC VA: 0x1A269DC Slot: 9
	public override void Clear() { }

	[IDTag(0)]
	// RVA: 0x1A26A50 Offset: 0x1A26A50 VA: 0x1A26A50 Slot: 6
	public override void Refersh() { }

	[IDTag(1)]
	// RVA: 0x1A26B70 Offset: 0x1A26B70 VA: 0x1A26B70 Slot: 7
	public override bool Refersh(uint val) { }

	// RVA: 0x1A26E70 Offset: 0x1A26E70 VA: 0x1A26E70 Slot: 8
	protected override void RefershView() { }

	// RVA: 0x1A26EFC Offset: 0x1A26EFC VA: 0x1A26EFC
	public void <>iFixBaseProxy_Clear() { }

	// RVA: 0x1A26F50 Offset: 0x1A26F50 VA: 0x1A26F50
	public void <>iFixBaseProxy_RefershView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CycleRewardBoxGo : UIWL26SYSMainController.ProgressRewardBoxGo // TypeDefIndex: 15595
{

	// Fields
	private UILabel m_CycleBoxRedCountLabel; // 0x60
	private UIModelWL26SYS.ICycleProgress m_ProgressData; // 0x68
	private uint m_CurrentProgressVal; // 0x70

	// Methods

	// RVA: 0x1A26F54 Offset: 0x1A26F54 VA: 0x1A26F54
	public void .ctor(UIBigEventCycleProgressRewardBoxView view, int index) { }

	// RVA: 0x1A26F8C Offset: 0x1A26F8C VA: 0x1A26F8C Slot: 4
	public override void Init(UIModelWL26SYS.IProgress data) { }

	// RVA: 0x1A27218 Offset: 0x1A27218 VA: 0x1A27218 Slot: 8
	protected override void RefershView() { }

	[IDTag(0)]
	// RVA: 0x1A27640 Offset: 0x1A27640 VA: 0x1A27640 Slot: 6
	public override void Refersh() { }

	[IDTag(1)]
	// RVA: 0x1A277A8 Offset: 0x1A277A8 VA: 0x1A277A8 Slot: 7
	public override bool Refersh(uint val) { }

	// RVA: 0x1A2799C Offset: 0x1A2799C VA: 0x1A2799C
	public void <>iFixBaseProxy_RefershView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass128_0 // TypeDefIndex: 15596
{

	// Fields
	public IWL26SYSBoardFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A279A0 Offset: 0x1A279A0 VA: 0x1A279A0
	public void .ctor() { }

	// RVA: 0x1A279A8 Offset: 0x1A279A8 VA: 0x1A279A8
	internal void <PlayBoardFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass129_0 // TypeDefIndex: 15597
{

	// Fields
	public WL26SYSRollDiceFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A27A70 Offset: 0x1A27A70 VA: 0x1A27A70
	public void .ctor() { }

	// RVA: 0x1A27A78 Offset: 0x1A27A78 VA: 0x1A27A78
	internal void <PlayDiceFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass130_0 // TypeDefIndex: 15598
{

	// Fields
	public WL26SYSDicePromptFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A27AA0 Offset: 0x1A27AA0 VA: 0x1A27AA0
	public void .ctor() { }

	// RVA: 0x1A27AA8 Offset: 0x1A27AA8 VA: 0x1A27AA8
	internal void <PlayDicePromptFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass132_0 // TypeDefIndex: 15599
{

	// Fields
	public WL26SYSLuckyComboRoundFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A27AD0 Offset: 0x1A27AD0 VA: 0x1A27AD0
	public void .ctor() { }

	// RVA: 0x1A27AD8 Offset: 0x1A27AD8 VA: 0x1A27AD8
	internal void <PlayLuckyComboRoundFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 15600
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public WL26SYSChessmanReachGridFlowData flow; // 0x18

	// Methods

	// RVA: 0x1A27B00 Offset: 0x1A27B00 VA: 0x1A27B00
	public void .ctor() { }

	// RVA: 0x1A27B08 Offset: 0x1A27B08 VA: 0x1A27B08
	internal void <PlayChessmanReachEffect>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass134_0 // TypeDefIndex: 15601
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public WL26SYSChessmanPassGridFlowData flow; // 0x18
	public UIWL26SYSBoardGridObject grid; // 0x20

	// Methods

	// RVA: 0x1A27B2C Offset: 0x1A27B2C VA: 0x1A27B2C
	public void .ctor() { }

	// RVA: 0x1A27B34 Offset: 0x1A27B34 VA: 0x1A27B34
	internal void <PlayChessmanMoving>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass135_0 // TypeDefIndex: 15602
{

	// Fields
	public WL26SYSChessmanPassGridFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A27C70 Offset: 0x1A27C70 VA: 0x1A27C70
	public void .ctor() { }

	// RVA: 0x1A27C78 Offset: 0x1A27C78 VA: 0x1A27C78
	internal void <PlaySnowOwlDisappearAnimation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass136_0 // TypeDefIndex: 15603
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public WL26SYSChessmanReachGridFlowData flow; // 0x18

	// Methods

	// RVA: 0x1A27CA0 Offset: 0x1A27CA0 VA: 0x1A27CA0
	public void .ctor() { }

	// RVA: 0x1A27CA8 Offset: 0x1A27CA8 VA: 0x1A27CA8
	internal void <PlayChessmanReachGridFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass137_0 // TypeDefIndex: 15604
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public WL26SYSBoardFlowPlan plan; // 0x18
	public WL26SYSRewardGainFlowData flow; // 0x20

	// Methods

	// RVA: 0x1A27D30 Offset: 0x1A27D30 VA: 0x1A27D30
	public void .ctor() { }

	// RVA: 0x1A27D38 Offset: 0x1A27D38 VA: 0x1A27D38
	internal void <PlayRewardGainFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass138_0 // TypeDefIndex: 15605
{

	// Fields
	public WL26SYSRewardCollapseFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A27D88 Offset: 0x1A27D88 VA: 0x1A27D88
	public void .ctor() { }

	// RVA: 0x1A27D90 Offset: 0x1A27D90 VA: 0x1A27D90
	internal void <PlayRewardCollapseFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass139_0 // TypeDefIndex: 15606
{

	// Fields
	public WL26SYSGuaranteeRewardCollapseFlowData flow; // 0x10
	public UIWL26SYSMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x1A27DB8 Offset: 0x1A27DB8 VA: 0x1A27DB8
	public void .ctor() { }

	// RVA: 0x1A27DC0 Offset: 0x1A27DC0 VA: 0x1A27DC0
	internal void <PlayGuaranteeRewardCollapseFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass142_0 // TypeDefIndex: 15607
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public WL26SYSChessmanReachGridFlowData reachFlow; // 0x18
	public IWL26SYSBoardFlowData flow; // 0x20

	// Methods

	// RVA: 0x1A27DE8 Offset: 0x1A27DE8 VA: 0x1A27DE8
	public void .ctor() { }

	// RVA: 0x1A27DF0 Offset: 0x1A27DF0 VA: 0x1A27DF0
	internal void <TryPlayGridObjectFlow>b__1() { }

	// RVA: 0x1A27E14 Offset: 0x1A27E14 VA: 0x1A27E14
	internal void <TryPlayGridObjectFlow>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 15608
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x1A27EF0 Offset: 0x1A27EF0 VA: 0x1A27EF0
	public void .ctor() { }

	// RVA: 0x1A27EF8 Offset: 0x1A27EF8 VA: 0x1A27EF8
	internal void <PlayZoomOutAnim>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass161_0 // TypeDefIndex: 15609
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x1A27F2C Offset: 0x1A27F2C VA: 0x1A27F2C
	public void .ctor() { }

	// RVA: 0x1A27F34 Offset: 0x1A27F34 VA: 0x1A27F34
	internal void <Schedule>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass163_0 // TypeDefIndex: 15610
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public uint version; // 0x18

	// Methods

	// RVA: 0x1A27F7C Offset: 0x1A27F7C VA: 0x1A27F7C
	public void .ctor() { }

	// RVA: 0x1A27F84 Offset: 0x1A27F84 VA: 0x1A27F84
	internal void <TrySkipCorePresentation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass165_0 // TypeDefIndex: 15611
{

	// Fields
	public UIWL26SYSMainController <>4__this; // 0x10
	public uint version; // 0x18

	// Methods

	// RVA: 0x1A27FA8 Offset: 0x1A27FA8 VA: 0x1A27FA8
	public void .ctor() { }

	// RVA: 0x1A27FB0 Offset: 0x1A27FB0 VA: 0x1A27FB0
	internal void <BeginSkipLapSettlement>b__0(uint val) { }

	// RVA: 0x1A27FD8 Offset: 0x1A27FD8 VA: 0x1A27FD8
	internal void <BeginSkipLapSettlement>b__1(uint val) { }

	// RVA: 0x1A28000 Offset: 0x1A28000 VA: 0x1A28000
	internal void <BeginSkipLapSettlement>b__2() { }
}
