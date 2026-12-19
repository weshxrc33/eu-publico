// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UITrainingGameScene : UIInGameScene // TypeDefIndex: 27743
{

	// Fields
	public static bool IsNeedRestoreReadyState; // 0x0
	private UIHudGameShowInfoController m_ShowInfoCtrl; // 0x1160
	private UIHudTrainingMiniGameController m_MiniGameCtrl; // 0x1168
	private UIHudHumanlikeTargetDamageResultController m_TrainingHumanTargetCtrl; // 0x1170
	private UIHudTrainingShootAreaSetController m_TrainingShootAreaSetController; // 0x1178
	private UIHudTokenComboController m_ComboCtrl; // 0x1180
	private UIHudServeMiniGameInviteController m_MiniGameInviteCtrl; // 0x1188
	private UIHudServerMiniGameReceiveController m_MiniGameReceiveCtrl; // 0x1190
	private UIHudMiniGameMarkController m_MiniGameMarkCtrl; // 0x1198
	private UIHudTrainingVehicleTimerController m_VehicleSpeedTimerCtrl; // 0x11A0
	private UIHudTrainingVehicleSpeedActionController m_VehilceSpeedActionCtrl; // 0x11A8
	private UIHudFerrisWheelTakePhotoController m_FerrisWheelTakePhotoCtrl; // 0x11B0
	private UIHudTrainingDeadSummaryController m_DeadSummaryCtrl; // 0x11B8
	private UIHudTrainingGameLineupEndController m_GameLineupEndController; // 0x11C0
	private UIHudTrainingGameQueueInfoController m_GameQueueInfoController; // 0x11C8
	private UIHudTrainingScoreController m_TrainingScoreCtrl; // 0x11D0
	private UIHudRacingShopController m_RacingShopCtrl; // 0x11D8
	private UIHudInGameQuitTimerController m_TrainingQuitEndCountDownCtrl; // 0x11E0
	private UIHudTrainingQuickSetButtonController m_quickSetBtnCtrl; // 0x11E8
	private UIHudTrainingQuickSetController m_quickSetCtrl; // 0x11F0
	private UIHudLobbyContainerController m_LobbyContainer; // 0x11F8
	private UIHudSocialModeGroupController m_SocialModeGroupController; // 0x1200
	private UIHudSocialChatController m_SocialChatController; // 0x1208
	private UILobbyV2TeamInfoController m_TeamInfoController; // 0x1210
	private UIHudTrainingBattleReviveShoppingController m_TrainingBattleReviveShoppingCtrl; // 0x1218
	private uint m_DelayID; // 0x1220
	private bool m_NeverReceiveMiniGame; // 0x1224
	private GameObject m_BoybandBZone; // 0x1228
	private int m_LastPortal; // 0x1230
	private byte MiniGameQueuePlayerCnt; // 0x1234
	private UIHudFootballGameTimeScoreInfoController m_FootballGameTimeScoreInfoCtrl; // 0x1238
	private UIHudFootballGameLeaderBoardController m_FootballGameLeaderBoardCtrl; // 0x1240
	private UIHudFootballGameMatchResultController m_FootballGameMatchResultCtrl; // 0x1248
	private UIHudFootballGameGoalScoreBannerController m_FootballGameGoalScoreBannerCtrl; // 0x1250
	private UIHudFootballGameCountDownController m_FootballGameCountDownCtrl; // 0x1258
	private UIHudFootballGameInviteController m_FootballGameInviteCtrl; // 0x1260
	private UIHudFootballGameReceiveInviteController m_FootballGameReceiveInviteCtrl; // 0x1268
	private UIHudFootballGameMiniMapController m_FootballGameMiniMapCtrl; // 0x1270
	private UIHudFootballGameTipsController m_FootballGameTips; // 0x1278
	private UIFootballSceneScoreBoardController m_FootballGameSceneScoreBoardCtrl; // 0x1280
	private string[] m_TrainingModeHideChatZoneType; // 0x1288
	private UIHudResetBigHeadController m_ResetBHController; // 0x1290
	private bool m_IsTargetPlayerInfoVisible; // 0x1298
	private bool m_IsActionUIVisible; // 0x1299
	private UIUGCBridgingGameScene m_UGCBridgingGameScene; // 0x12A0

	// Methods

	// RVA: 0x4F1A91C Offset: 0x4F1A91C VA: 0x4F1A91C Slot: 12
	protected override void OnInit() { }

	// RVA: 0x4F1B06C Offset: 0x4F1B06C VA: 0x4F1B06C
	private void InitTrainingBattleReviveShoppingCtrl() { }

	// RVA: 0x4F1AD98 Offset: 0x4F1AD98 VA: 0x4F1AD98
	protected Transform FindInGameRankBiliboardRoot() { }

	// RVA: 0x4F1AE94 Offset: 0x4F1AE94 VA: 0x4F1AE94
	private void OpenInGameRankBiliboard(Transform biliboardRoot) { }

	[IteratorStateMachine]
	// RVA: 0x4F1B26C Offset: 0x4F1B26C VA: 0x4F1B26C Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F1B320 Offset: 0x4F1B320 VA: 0x4F1B320
	public void ShowTeamInfoController() { }

	// RVA: 0x4F1B564 Offset: 0x4F1B564 VA: 0x4F1B564 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F1C518 Offset: 0x4F1C518 VA: 0x4F1C518 Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4F1D49C Offset: 0x4F1D49C VA: 0x4F1D49C Slot: 25
	public override IEnumerator OpenHud() { }

	// RVA: 0x4F1D550 Offset: 0x4F1D550 VA: 0x4F1D550
	private void OnShowKillDetail(UiHudTrainingKillDetailContext ctx) { }

	// RVA: 0x4F1D7B4 Offset: 0x4F1D7B4 VA: 0x4F1D7B4
	private void OnTrainingZoneChanged(int zoneType) { }

	// RVA: 0x4F1E094 Offset: 0x4F1E094 VA: 0x4F1E094
	private void CheckRetainQueueInfo() { }

	// RVA: 0x4F1E2AC Offset: 0x4F1E2AC VA: 0x4F1E2AC
	private void OnServerMiniGameInvite(UiHudServerMinigameInviteChangedContext ctx) { }

	// RVA: 0x4F1E498 Offset: 0x4F1E498 VA: 0x4F1E498
	private void OnPlayerLineupEndInfo(byte leftTime, byte gameType) { }

	// RVA: 0x4F1E86C Offset: 0x4F1E86C VA: 0x4F1E86C
	private void OnPlayerInQueueIdxChange(uint id) { }

	// RVA: 0x4F1EDAC Offset: 0x4F1EDAC VA: 0x4F1EDAC
	private void OnQueuePlayerCntChange(byte queuePlayerCnt) { }

	// RVA: 0x4F1EC98 Offset: 0x4F1EC98 VA: 0x4F1EC98
	private bool ShouldShowPlayerQueueInfo() { }

	// RVA: 0x4F1DC28 Offset: 0x4F1DC28 VA: 0x4F1DC28
	private void OnMiniGameMarkChanged(UiHudMinigameMarkChangedContext data) { }

	// RVA: 0x4F1F17C Offset: 0x4F1F17C VA: 0x4F1F17C
	private void OnServerMiniGameReceive(UiHudServerMinigameReceiveChangedContext data) { }

	// RVA: 0x4F1F44C Offset: 0x4F1F44C VA: 0x4F1F44C
	private void OnShowDamageInfo(UiHudShowhumantargethitinfoContext ctx) { }

	// RVA: 0x4F1AB50 Offset: 0x4F1AB50 VA: 0x4F1AB50
	private void SetMiniGameRanking() { }

	// RVA: 0x4F1F77C Offset: 0x4F1F77C VA: 0x4F1F77C
	private Transform FindMiniGameRoot(LCNFDJLBFAD t) { }

	// RVA: 0x4F1F8E8 Offset: 0x4F1F8E8 VA: 0x4F1F8E8
	private void OpenMiniGameRanking(Transform root, LCNFDJLBFAD t) { }

	// RVA: 0x4F1FAD8 Offset: 0x4F1FAD8 VA: 0x4F1FAD8
	private void OnTryStartOrQuitMiniGame(UiHudTryStartMinigameContext ctx) { }

	// RVA: 0x4F20390 Offset: 0x4F20390 VA: 0x4F20390
	private void OnShowCombo(UiHudShowKillComboContext ctx) { }

	// RVA: 0x4F20600 Offset: 0x4F20600 VA: 0x4F20600
	private void OnVehicleSpeedEnterStartPoint(bool shouldShow) { }

	// RVA: 0x4F20720 Offset: 0x4F20720 VA: 0x4F20720
	private void OnVehicleSpeedStart() { }

	// RVA: 0x4F20998 Offset: 0x4F20998 VA: 0x4F20998
	private void OnPlayerGetoffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x4F20D28 Offset: 0x4F20D28 VA: 0x4F20D28
	private void OnLPQuitVehicleSpeed() { }

	// RVA: 0x4F20F30 Offset: 0x4F20F30 VA: 0x4F20F30
	private void OnPlayerGetOnGetOffFerrisWheel(bool b) { }

	// RVA: 0x4F211BC Offset: 0x4F211BC VA: 0x4F211BC
	private void OnDeadSummaryShow(JCOEHNLCBGF ctx) { }

	// RVA: 0x4F213E8 Offset: 0x4F213E8 VA: 0x4F213E8
	private void OnLocalPlayerRevive() { }

	// RVA: 0x4F214D4 Offset: 0x4F214D4 VA: 0x4F214D4
	private void OpenFootballGameHud() { }

	// RVA: 0x4F221EC Offset: 0x4F221EC VA: 0x4F221EC
	public void ShowHideFootballGameHud(bool isShow) { }

	// RVA: 0x4F22680 Offset: 0x4F22680 VA: 0x4F22680
	public void OnFootballGameOpen() { }

	// RVA: 0x4F227E4 Offset: 0x4F227E4 VA: 0x4F227E4
	private void OnPlayerTrainingZoneChange(int curZoneType) { }

	// RVA: 0x4F22C3C Offset: 0x4F22C3C VA: 0x4F22C3C
	private void RefreshChatView(bool isHide) { }

	// RVA: 0x4F22DAC Offset: 0x4F22DAC VA: 0x4F22DAC
	protected void OnLocalPlayerBigHeadChange(bool isBigHead) { }

	// RVA: 0x4F2313C Offset: 0x4F2313C VA: 0x4F2313C
	private void RefreshResetBHShow() { }

	// RVA: 0x4F23274 Offset: 0x4F23274 VA: 0x4F23274
	private void OnTargetPlayerInfoUIShowChange(bool isShow) { }

	// RVA: 0x4F232E4 Offset: 0x4F232E4 VA: 0x4F232E4
	private void OnActionShowChange(bool isShow) { }

	// RVA: 0x4F23354 Offset: 0x4F23354 VA: 0x4F23354
	private void OnFootballGamePhaseChange(UihudFootballgamePhasechangeContext ctx) { }

	// RVA: 0x4F2360C Offset: 0x4F2360C VA: 0x4F2360C
	private void TryShowTeamTips() { }

	// RVA: 0x4F239FC Offset: 0x4F239FC VA: 0x4F239FC
	private void OnPortalUse(int value) { }

	// RVA: 0x4F1DE84 Offset: 0x4F1DE84 VA: 0x4F1DE84
	private void TryShowRacingShop() { }

	// RVA: 0x4F23A64 Offset: 0x4F23A64 VA: 0x4F23A64
	private void OnTrainingHideCountDown() { }

	// RVA: 0x4F23B3C Offset: 0x4F23B3C VA: 0x4F23B3C
	private void OnTrainingShowCountDown(UiHudTrainingShowcountdownContext ctx) { }

	// RVA: 0x4F23D8C Offset: 0x4F23D8C VA: 0x4F23D8C Slot: 42
	protected override void OnJoinMatchFinished() { }

	// RVA: 0x4F23F58 Offset: 0x4F23F58 VA: 0x4F23F58 Slot: 18
	public override UIUGCBridgingGameScene GetUIUGCScene() { }

	// RVA: 0x4F23FB8 Offset: 0x4F23FB8 VA: 0x4F23FB8
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F24040 Offset: 0x4F24040 VA: 0x4F24040
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4F24048 Offset: 0x4F24048 VA: 0x4F24048
	private IEnumerator <>n__1() { }

	// RVA: 0x4F24050 Offset: 0x4F24050 VA: 0x4F24050
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4F24058 Offset: 0x4F24058 VA: 0x4F24058
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F24060 Offset: 0x4F24060 VA: 0x4F24060
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F24068 Offset: 0x4F24068 VA: 0x4F24068
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F24070 Offset: 0x4F24070 VA: 0x4F24070
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4F24078 Offset: 0x4F24078 VA: 0x4F24078
	public void <>iFixBaseProxy_OnJoinMatchFinished() { }

	// RVA: 0x4F24080 Offset: 0x4F24080 VA: 0x4F24080
	public UIUGCBridgingGameScene <>iFixBaseProxy_GetUIUGCScene() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 27740
{

	// Fields
	public EIJPMNHLIFK currentGame; // 0x10
	public UITrainingGameScene <>4__this; // 0x18

	// Methods

	// RVA: 0x4F39D8C Offset: 0x4F39D8C VA: 0x4F39D8C
	public void .ctor() { }

	// RVA: 0x4F39D94 Offset: 0x4F39D94 VA: 0x4F39D94
	internal void <OnTryStartOrQuitMiniGame>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27741
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITrainingGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F39E14 Offset: 0x4F39E14 VA: 0x4F39E14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F39E40 Offset: 0x4F39E40 VA: 0x4F39E40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F39E44 Offset: 0x4F39E44 VA: 0x4F39E44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F3AC7C Offset: 0x4F3AC7C VA: 0x4F3AC7C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F3AC84 Offset: 0x4F3AC84 VA: 0x4F3AC84 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F3ACC4 Offset: 0x4F3ACC4 VA: 0x4F3ACC4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27742
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITrainingGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F3ACCC Offset: 0x4F3ACCC VA: 0x4F3ACCC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F3ACF8 Offset: 0x4F3ACF8 VA: 0x4F3ACF8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F3ACFC Offset: 0x4F3ACFC VA: 0x4F3ACFC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F3AF90 Offset: 0x4F3AF90 VA: 0x4F3AF90 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F3AF98 Offset: 0x4F3AF98 VA: 0x4F3AF98 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F3AFD8 Offset: 0x4F3AFD8 VA: 0x4F3AFD8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
