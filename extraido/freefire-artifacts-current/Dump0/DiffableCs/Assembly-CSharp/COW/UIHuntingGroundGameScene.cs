// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHuntingGroundGameScene : UIInGameScene, IAIHPRecycler // TypeDefIndex: 27694
{

	// Fields
	public const uint VISIBILITY_STATE_EventMask = 268435456;
	private Dictionary<int, HuntingGroundRoundInfoData> m_RoundInfos; // 0x1160
	private HuntingGroundRoundInfoData m_CurRoundInfo; // 0x1168
	protected OAMPACIJBMB m_CurPhaseType; // 0x1170
	protected float m_CurPhaseEndTimeSec; // 0x1174
	private UIHudAvatarAttributeEntryController entryController; // 0x1178
	public UIHudAvatarAttributeController attributeCtrl; // 0x1180
	private UIHudHGRoundStartInfoController m_RoundStartUI; // 0x1188
	private UIHudHGRoundTopInfoController m_RoundTopUI; // 0x1190
	private UIHudHGRoundTopTwoBossInfoController m_RoundTwoBossTopUI; // 0x1198
	private UIHudHGArriveEndPointTopInfoController m_RoundEndPointTopUI; // 0x11A0
	private UIHudHGGatherController m_GatherUI; // 0x11A8
	private UIHudHGBuffTalentController m_BuffTalentUI; // 0x11B0
	private UIHudHGReviveWaitTipController m_WaitReviveTipUI; // 0x11B8
	private UIHUDHGReviveFinishTipController m_ReviveFinishUI; // 0x11C0
	private UIHudHGTokenFlyController m_TokenAnimUI; // 0x11C8
	private UIHudTokenController m_TokenUI; // 0x11D0
	private UIHudReviveConfirmPageController m_ReviveConfirmUI; // 0x11D8
	private UIHudHGRoundMinimapInfoController m_MiniMapRoundInfo; // 0x11E0
	private UIHudHGMarkPointController m_EndPointUI; // 0x11E8
	private HGEndPointEventParam m_EndPointUIEventParam; // 0x11F0
	private int m_TokenNum; // 0x11F8
	private uint m_DelayShowBuffTalentID; // 0x11FC
	public int m_CurRoundID; // 0x1200
	private bool m_IsShowingWaitingOtherPlayerUI; // 0x1204
	private bool m_TriggerShowCountDown; // 0x1205
	private Dictionary<HMGPJFPFGNN, UIBaseController> m_AIHPControllers; // 0x1208
	private uint m_DelayCallOpenAttributeHUD; // 0x1210
	private UIBaseController m_CurActiveRoundTopController; // 0x1218
	private UIBaseController m_CurEventHideRoundTopController; // 0x1220
	private List<UIBaseController> m_AllRountTopUIList; // 0x1228
	private UIHudHGEventTopInfoController m_EventTopUI; // 0x1230
	protected int m_LastHidedObjectCutsceneIndex; // 0x1238
	private UIBaseController m_CurOserverRevivePanle; // 0x1240
	private UIHUDHGReviveTeammateController m_ReviveTeammateCtrl; // 0x1248
	public bool m_HasRoundTargetEndPoint; // 0x1250
	public Vector3 m_CurRoundFinalTargetPointPos; // 0x1254
	private UIHudHGColdBarController m_ColdBarUI; // 0x1260

	// Properties
	public float PhaseEndTime { get; }
	public OAMPACIJBMB Phase { get; }

	// Methods

	// RVA: 0x4EF14B0 Offset: 0x4EF14B0 VA: 0x4EF14B0
	public float get_PhaseEndTime() { }

	// RVA: 0x4EF1510 Offset: 0x4EF1510 VA: 0x4EF1510
	public OAMPACIJBMB get_Phase() { }

	// RVA: 0x4EF1570 Offset: 0x4EF1570 VA: 0x4EF1570 Slot: 12
	protected override void OnInit() { }

	// RVA: 0x4EF19A0 Offset: 0x4EF19A0 VA: 0x4EF19A0 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EF21A4 Offset: 0x4EF21A4 VA: 0x4EF21A4 Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4EF28B0 Offset: 0x4EF28B0 VA: 0x4EF28B0 Slot: 25
	public override IEnumerator OpenHud() { }

	[IteratorStateMachine]
	// RVA: 0x4EF298C Offset: 0x4EF298C VA: 0x4EF298C Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EF2A68 Offset: 0x4EF2A68 VA: 0x4EF2A68 Slot: 31
	public override void OpenGameTokenUI() { }

	// RVA: 0x4EF2BEC Offset: 0x4EF2BEC VA: 0x4EF2BEC Slot: 60
	protected override bool IsNeedSafeZoneInfoController() { }

	// RVA: 0x4EF2C48 Offset: 0x4EF2C48 VA: 0x4EF2C48 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4EF2CA4 Offset: 0x4EF2CA4 VA: 0x4EF2CA4 Slot: 61
	protected override bool IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x4EF2D04 Offset: 0x4EF2D04 VA: 0x4EF2D04 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EF15DC Offset: 0x4EF15DC VA: 0x4EF15DC
	private void LoadRoundInfoConfig() { }

	// RVA: 0x4EF2E0C Offset: 0x4EF2E0C VA: 0x4EF2E0C
	private void OnShowGatherEnergy(bool showBuff) { }

	// RVA: 0x4EF2E80 Offset: 0x4EF2E80 VA: 0x4EF2E80
	private void OnGatherEnergyChange(UiPveGatherenergyChangedContext ctx) { }

	// RVA: 0x4EF2F10 Offset: 0x4EF2F10 VA: 0x4EF2F10 Slot: 90
	protected virtual void OnAvatarAttributeReceived() { }

	// RVA: 0x4EF2F98 Offset: 0x4EF2F98 VA: 0x4EF2F98 Slot: 91
	protected virtual void OnNewPhase(UiHuntingGroundNewPhaseContext ctx) { }

	// RVA: 0x4EF27B8 Offset: 0x4EF27B8 VA: 0x4EF27B8
	private void CancelDelayCall() { }

	// RVA: 0x4EF3830 Offset: 0x4EF3830 VA: 0x4EF3830
	private void ShowAvatarAttributeEntry(bool show) { }

	// RVA: 0x4EF3ACC Offset: 0x4EF3ACC VA: 0x4EF3ACC
	private void ShowAvatarAttribute(bool show) { }

	// RVA: 0x4EF4E58 Offset: 0x4EF4E58 VA: 0x4EF4E58
	private void ReOpenAvatarAttribute() { }

	// RVA: 0x4EF34E4 Offset: 0x4EF34E4 VA: 0x4EF34E4
	protected void OpenRoundStartUI() { }

	// RVA: 0x4EF4798 Offset: 0x4EF4798 VA: 0x4EF4798
	protected void UpdateGatherUI() { }

	// RVA: 0x4EF429C Offset: 0x4EF429C VA: 0x4EF429C
	protected void UpdateRoundTopUI() { }

	// RVA: 0x4EF5208 Offset: 0x4EF5208 VA: 0x4EF5208
	private void RefreshAllRoundTopControllerVisible() { }

	// RVA: 0x4EF53D4 Offset: 0x4EF53D4 VA: 0x4EF53D4
	private void SetUIShow(UIBaseController uiController, bool isShow) { }

	// RVA: 0x4EF50F8 Offset: 0x4EF50F8 VA: 0x4EF50F8
	private void AddNewRoundTopController(UIBaseController topController) { }

	// RVA: 0x4EF54C8 Offset: 0x4EF54C8 VA: 0x4EF54C8
	public string GetCurRoundStageName() { }

	// RVA: 0x4EF366C Offset: 0x4EF366C VA: 0x4EF366C
	protected void OpenWaitOtherPlayerJoinUI() { }

	// RVA: 0x4EF33B4 Offset: 0x4EF33B4 VA: 0x4EF33B4
	protected void CloseWaitOhterPlayerJoinUI() { }

	// RVA: 0x4EF55B4 Offset: 0x4EF55B4 VA: 0x4EF55B4
	private void OnLocalPlayerStartPendingRevive() { }

	// RVA: 0x4EF575C Offset: 0x4EF575C VA: 0x4EF575C
	private void OnLocalPlayerStopPendingRevive() { }

	// RVA: 0x4EF3EFC Offset: 0x4EF3EFC VA: 0x4EF3EFC
	protected void PlayBossCutscene(int index) { }

	// RVA: 0x4EF3D9C Offset: 0x4EF3D9C VA: 0x4EF3D9C
	protected void StopBossCutscene() { }

	// RVA: 0x4EF4D3C Offset: 0x4EF4D3C VA: 0x4EF4D3C
	protected void CheckShowObjectHidedInCutscene() { }

	// RVA: 0x4EF59C4 Offset: 0x4EF59C4 VA: 0x4EF59C4
	protected void InitDragonHeadType(GameObject cutSceneVfx) { }

	// RVA: 0x4EF5BA4 Offset: 0x4EF5BA4 VA: 0x4EF5BA4 Slot: 92
	protected virtual void OpenAvatarAttribute() { }

	// RVA: 0x4EF5D04 Offset: 0x4EF5D04 VA: 0x4EF5D04
	protected void OnNotify(uint id) { }

	// RVA: 0x4EF5E50 Offset: 0x4EF5E50 VA: 0x4EF5E50
	private void OpenRoundResultTipUI(bool isTimeOut) { }

	// RVA: 0x4EF5F5C Offset: 0x4EF5F5C VA: 0x4EF5F5C Slot: 93
	public virtual void OnGameUpdate() { }

	// RVA: 0x4EF6130 Offset: 0x4EF6130 VA: 0x4EF6130 Slot: 76
	public override string GetDefeatEndShowKey() { }

	// RVA: 0x4EF61B8 Offset: 0x4EF61B8 VA: 0x4EF61B8
	private void OnTokenChanged(int data) { }

	// RVA: 0x4EF6418 Offset: 0x4EF6418 VA: 0x4EF6418
	private void OnAIHPChanged(AiHpChangedContext ctx) { }

	// RVA: 0x4EF67B4 Offset: 0x4EF67B4 VA: 0x4EF67B4 Slot: 89
	public void RecycleAIHPHud(HMGPJFPFGNN id) { }

	// RVA: 0x4EF69E4 Offset: 0x4EF69E4 VA: 0x4EF69E4 Slot: 28
	protected override void OpenObserverHud(ObserverSwitchContext ctx) { }

	// RVA: 0x4EF6B80 Offset: 0x4EF6B80 VA: 0x4EF6B80
	protected void OnPlayreRequestHelpRevive(uint playerID, uint reviveLeftTimeMS) { }

	// RVA: 0x4EF6E40 Offset: 0x4EF6E40 VA: 0x4EF6E40
	protected void OnShowRevivePage(uint tokenCost, uint reviveType) { }

	// RVA: 0x4EF48C0 Offset: 0x4EF48C0 VA: 0x4EF48C0
	protected void UpdateMiniMapRoundInfo(OAMPACIJBMB phaseType) { }

	// RVA: 0x4EF4BCC Offset: 0x4EF4BCC VA: 0x4EF4BCC
	private void UpdateRoundTargetEndPoint() { }

	// RVA: 0x4EF7124 Offset: 0x4EF7124 VA: 0x4EF7124
	public void UpdateMarkPointControllerShowInfo(Vector3 pos) { }

	// RVA: 0x4EF74E8 Offset: 0x4EF74E8 VA: 0x4EF74E8
	public void HideMarkPointController() { }

	// RVA: 0x4EF7718 Offset: 0x4EF7718 VA: 0x4EF7718
	protected void OnCurRunningEventInfoCome(GEvent gEvent) { }

	// RVA: 0x4EF780C Offset: 0x4EF780C VA: 0x4EF780C
	private void ProcessCurRunningEventTopUI(IBGLCKIDCFF param) { }

	// RVA: 0x4EF7CB4 Offset: 0x4EF7CB4 VA: 0x4EF7CB4
	private void ProcessCurRunningEventMarkPoint(bool isEventEnable, bool isHideMarkPoint, Transform markPoint) { }

	// RVA: 0x4EF7EE4 Offset: 0x4EF7EE4 VA: 0x4EF7EE4
	protected void OnPlayerColdValueChange(float newValue) { }

	// RVA: 0x4EF8238 Offset: 0x4EF8238 VA: 0x4EF8238 Slot: 88
	protected override Type GetMiniMapInZoneStateUIType() { }

	// RVA: 0x4EF8300 Offset: 0x4EF8300 VA: 0x4EF8300 Slot: 69
	protected override Type GetMatchEndShowHUD() { }

	// RVA: 0x4EF83FC Offset: 0x4EF83FC VA: 0x4EF83FC Slot: 83
	protected override Type BRScoreBoardType() { }

	// RVA: 0x4EF84C4 Offset: 0x4EF84C4 VA: 0x4EF84C4
	public void .ctor() { }

	[CompilerGenerated]
	[DebuggerHidden]
	// RVA: 0x4EF86EC Offset: 0x4EF86EC VA: 0x4EF86EC
	private IEnumerator <>n__0() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4EF86F4 Offset: 0x4EF86F4 VA: 0x4EF86F4
	private IEnumerator <>n__1() { }

	[CompilerGenerated]
	// RVA: 0x4EF86FC Offset: 0x4EF86FC VA: 0x4EF86FC
	private void <OpenAvatarAttribute>b__71_0() { }

	// RVA: 0x4EF8728 Offset: 0x4EF8728 VA: 0x4EF8728
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x4EF8730 Offset: 0x4EF8730 VA: 0x4EF8730
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EF8738 Offset: 0x4EF8738 VA: 0x4EF8738
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EF8740 Offset: 0x4EF8740 VA: 0x4EF8740
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4EF8748 Offset: 0x4EF8748 VA: 0x4EF8748
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EF8750 Offset: 0x4EF8750 VA: 0x4EF8750
	public void <>iFixBaseProxy_OpenGameTokenUI() { }

	// RVA: 0x4EF8758 Offset: 0x4EF8758 VA: 0x4EF8758
	public bool <>iFixBaseProxy_IsNeedSafeZoneInfoController() { }

	// RVA: 0x4EF8760 Offset: 0x4EF8760 VA: 0x4EF8760
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4EF8768 Offset: 0x4EF8768 VA: 0x4EF8768
	public bool <>iFixBaseProxy_IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x4EF8770 Offset: 0x4EF8770 VA: 0x4EF8770
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4EF8778 Offset: 0x4EF8778 VA: 0x4EF8778
	public string <>iFixBaseProxy_GetDefeatEndShowKey() { }

	// RVA: 0x4EF8780 Offset: 0x4EF8780 VA: 0x4EF8780
	public void <>iFixBaseProxy_OpenObserverHud(ObserverSwitchContext P0) { }

	// RVA: 0x4EF8788 Offset: 0x4EF8788 VA: 0x4EF8788
	public Type <>iFixBaseProxy_GetMiniMapInZoneStateUIType() { }

	// RVA: 0x4EF8790 Offset: 0x4EF8790 VA: 0x4EF8790
	public Type <>iFixBaseProxy_GetMatchEndShowHUD() { }

	// RVA: 0x4EF8798 Offset: 0x4EF8798 VA: 0x4EF8798
	public Type <>iFixBaseProxy_BRScoreBoardType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27692
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHuntingGroundGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EF2A3C Offset: 0x4EF2A3C VA: 0x4EF2A3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EF87A0 Offset: 0x4EF87A0 VA: 0x4EF87A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EF87A4 Offset: 0x4EF87A4 VA: 0x4EF87A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EF88CC Offset: 0x4EF88CC VA: 0x4EF88CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EF88D4 Offset: 0x4EF88D4 VA: 0x4EF88D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EF8914 Offset: 0x4EF8914 VA: 0x4EF8914 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27693
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHuntingGroundGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EF2960 Offset: 0x4EF2960 VA: 0x4EF2960
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EF891C Offset: 0x4EF891C VA: 0x4EF891C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EF8920 Offset: 0x4EF8920 VA: 0x4EF8920 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EF8C98 Offset: 0x4EF8C98 VA: 0x4EF8C98 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EF8CA0 Offset: 0x4EF8CA0 VA: 0x4EF8CA0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EF8CE0 Offset: 0x4EF8CE0 VA: 0x4EF8CE0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
