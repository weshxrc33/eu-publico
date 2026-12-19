// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFootballGameScene : UIInGameScene // TypeDefIndex: 27652
{

	// Fields
	private bool m_ShowSkillSelectWhenReady; // 0x1160
	private bool m_UILoadingReady; // 0x1161
	private bool m_IsReconnect; // 0x1162
	private UIHudGameIntroPopWindowController m_IntroController; // 0x1168
	private UIHudFootballGameTimeScoreInfoController m_FootballGameTimeScoreInfoCtrl; // 0x1170
	private UIHudArenaFootballLeaderboardController m_FootballGameLeaderBoardCtrl; // 0x1178
	private UIHudFootballGameMatchResultController m_FootballGameMatchResultCtrl; // 0x1180
	private UIHudArenaFootballGameGoalScoreBannerController m_FootballGameGoalScoreBannerCtrl; // 0x1188
	private UIHudFootballGameCountDownController m_FootballGameCountDownCtrl; // 0x1190
	private UIHudFootballGameInviteController m_FootballGameInviteCtrl; // 0x1198
	private UIHudFootballGameReceiveInviteController m_FootballGameReceiveInviteCtrl; // 0x11A0
	private UIHudFootballMatchMiniMapController m_FootballMatchMiniMapCtrl; // 0x11A8
	private UIFootballSceneScoreBoardController m_FootballGameSceneScoreBoardCtrl; // 0x11B0
	private UIHudGameShowInfoController m_ShowInfoCtrl; // 0x11B8
	private UIHudFootballGameRoundTransitionController m_FootballGameRoundTransitionCtrl; // 0x11C0
	private UIFootballSkillSelectController m_FootballGameSkillSelectCtrl; // 0x11C8
	private uint m_DelayID; // 0x11D0
	private uint m_GameIntroDelayID; // 0x11D4

	// Methods

	// RVA: 0x4EC371C Offset: 0x4EC371C VA: 0x4EC371C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EC38E0 Offset: 0x4EC38E0 VA: 0x4EC38E0 Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4EC3AE8 Offset: 0x4EC3AE8 VA: 0x4EC3AE8 Slot: 25
	public override IEnumerator OpenHud() { }

	// RVA: 0x4EC3BC4 Offset: 0x4EC3BC4 VA: 0x4EC3BC4 Slot: 61
	protected override bool IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x4EC3C24 Offset: 0x4EC3C24 VA: 0x4EC3C24 Slot: 59
	protected override bool IsNeedPlayerStats() { }

	// RVA: 0x4EC3C84 Offset: 0x4EC3C84 VA: 0x4EC3C84 Slot: 72
	public override ResourceID GetIntroInfoUIResID() { }

	// RVA: 0x4EC3D38 Offset: 0x4EC3D38 VA: 0x4EC3D38
	private void OpenFootballGameHud() { }

	// RVA: 0x4EC4D34 Offset: 0x4EC4D34 VA: 0x4EC4D34
	private void ShowHideFootballGameHud(bool isShow) { }

	// RVA: 0x4EC4F90 Offset: 0x4EC4F90 VA: 0x4EC4F90
	private void OnFootballGamePhaseChange(UihudFootballgamePhasechangeContext ctx) { }

	// RVA: 0x4EC563C Offset: 0x4EC563C VA: 0x4EC563C Slot: 73
	protected override void OnGamePaused(int stateValue, byte time) { }

	// RVA: 0x4EC5724 Offset: 0x4EC5724 VA: 0x4EC5724
	private void OnGameLoadingOver() { }

	// RVA: 0x4EC59B8 Offset: 0x4EC59B8 VA: 0x4EC59B8 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EC5A80 Offset: 0x4EC5A80 VA: 0x4EC5A80 Slot: 69
	protected override Type GetMatchEndShowHUD() { }

	// RVA: 0x4EC5B7C Offset: 0x4EC5B7C VA: 0x4EC5B7C
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4EC5C04 Offset: 0x4EC5C04 VA: 0x4EC5C04
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4EC5C0C Offset: 0x4EC5C0C VA: 0x4EC5C0C
	private void <OnGameLoadingOver>b__28_0() { }

	// RVA: 0x4EC5C2C Offset: 0x4EC5C2C VA: 0x4EC5C2C
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EC5C34 Offset: 0x4EC5C34 VA: 0x4EC5C34
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EC5C3C Offset: 0x4EC5C3C VA: 0x4EC5C3C
	public IEnumerator <>iFixBaseProxy_OpenHud() { }

	// RVA: 0x4EC5C44 Offset: 0x4EC5C44 VA: 0x4EC5C44
	public bool <>iFixBaseProxy_IsNeedShowGamePhaseCountdownUI() { }

	// RVA: 0x4EC5C4C Offset: 0x4EC5C4C VA: 0x4EC5C4C
	public bool <>iFixBaseProxy_IsNeedPlayerStats() { }

	// RVA: 0x4EC5C54 Offset: 0x4EC5C54 VA: 0x4EC5C54
	public ResourceID <>iFixBaseProxy_GetIntroInfoUIResID() { }

	// RVA: 0x4EC5C5C Offset: 0x4EC5C5C VA: 0x4EC5C5C
	public void <>iFixBaseProxy_OnGamePaused(int P0, byte P1) { }

	// RVA: 0x4EC5C64 Offset: 0x4EC5C64 VA: 0x4EC5C64
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4EC5C6C Offset: 0x4EC5C6C VA: 0x4EC5C6C
	public Type <>iFixBaseProxy_GetMatchEndShowHUD() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 27650
{

	// Fields
	public UIFootballGameScene <>4__this; // 0x10
	public EGameShowStyle style; // 0x18
	public string key; // 0x20

	// Methods

	// RVA: 0x4EC5634 Offset: 0x4EC5634 VA: 0x4EC5634
	public void .ctor() { }

	// RVA: 0x4EC5C74 Offset: 0x4EC5C74 VA: 0x4EC5C74
	internal void <OnFootballGamePhaseChange>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenHud>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27651
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFootballGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EC3B98 Offset: 0x4EC3B98 VA: 0x4EC3B98
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EC5DB8 Offset: 0x4EC5DB8 VA: 0x4EC5DB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EC5DBC Offset: 0x4EC5DBC VA: 0x4EC5DBC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EC5EA8 Offset: 0x4EC5EA8 VA: 0x4EC5EA8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EC5EB0 Offset: 0x4EC5EB0 VA: 0x4EC5EB0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EC5EF0 Offset: 0x4EC5EF0 VA: 0x4EC5EF0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
