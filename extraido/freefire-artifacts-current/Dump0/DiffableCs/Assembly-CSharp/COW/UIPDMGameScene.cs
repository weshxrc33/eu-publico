// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIPDMGameScene : UITeamModeBaseGameScene // TypeDefIndex: 27719
{

	// Fields
	private UIHudPDMTimeScoreInfoController m_TimeScoreInfoCtrl; // 0x1180
	private UIHudTrainingDeadSummaryController m_DeadSummaryCtrl; // 0x1188
	private UIHudPDMRankController m_RankController; // 0x1190

	// Methods

	// RVA: 0x4F0B214 Offset: 0x4F0B214 VA: 0x4F0B214 Slot: 68
	protected override void OnOpenHudBeginFight() { }

	// RVA: 0x4F0B29C Offset: 0x4F0B29C VA: 0x4F0B29C Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4F0BA88 Offset: 0x4F0BA88 VA: 0x4F0BA88 Slot: 13
	protected override void OnDestory() { }

	[IteratorStateMachine]
	// RVA: 0x4F0C274 Offset: 0x4F0C274 VA: 0x4F0C274 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F0C350 Offset: 0x4F0C350 VA: 0x4F0C350 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F0C418 Offset: 0x4F0C418 VA: 0x4F0C418 Slot: 55
	protected override bool IsNeedDirectionRuler() { }

	// RVA: 0x4F0C474 Offset: 0x4F0C474 VA: 0x4F0C474 Slot: 74
	protected override bool ShowTeammateInfo() { }

	// RVA: 0x4F0C4D0 Offset: 0x4F0C4D0 VA: 0x4F0C4D0 Slot: 70
	protected override bool ShowChatBtn() { }

	// RVA: 0x4F0C52C Offset: 0x4F0C52C VA: 0x4F0C52C Slot: 71
	protected override bool ShowItemMarkBtn() { }

	// RVA: 0x4F0C588 Offset: 0x4F0C588 VA: 0x4F0C588 Slot: 90
	protected override void OnLocalPlayerRevive() { }

	// RVA: 0x4F0C5E4 Offset: 0x4F0C5E4 VA: 0x4F0C5E4 Slot: 91
	protected override bool CanAutoPopShop() { }

	// RVA: 0x4F0C6D8 Offset: 0x4F0C6D8 VA: 0x4F0C6D8 Slot: 75
	protected override void OnGameVoiceHudCreated() { }

	// RVA: 0x4F0C73C Offset: 0x4F0C73C VA: 0x4F0C73C
	private void OnDeadSummaryShow(JCOEHNLCBGF ctx) { }

	// RVA: 0x4F0C854 Offset: 0x4F0C854 VA: 0x4F0C854
	private void OnDeadSummaryHide() { }

	// RVA: 0x4F0C940 Offset: 0x4F0C940 VA: 0x4F0C940
	protected void OnKillCntChanged(uint playerId, int newKillCnt) { }

	// RVA: 0x4F0CB84 Offset: 0x4F0CB84 VA: 0x4F0CB84
	protected void OnLocalPlayerDead() { }

	// RVA: 0x4F0CC48 Offset: 0x4F0CC48 VA: 0x4F0CC48
	private void OnPDMGamePhaseChange(uint id) { }

	// RVA: 0x4F0CEBC Offset: 0x4F0CEBC VA: 0x4F0CEBC
	private void OnShowShopEntry(bool data) { }

	// RVA: 0x4F0D048 Offset: 0x4F0D048 VA: 0x4F0D048
	private void OnPlayerHpChanged(GEvent data) { }

	// RVA: 0x4F0D1E4 Offset: 0x4F0D1E4 VA: 0x4F0D1E4
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F0D2F4 Offset: 0x4F0D2F4 VA: 0x4F0D2F4
	private IEnumerator <>n__0() { }

	// RVA: 0x4F0D3A8 Offset: 0x4F0D3A8 VA: 0x4F0D3A8
	public void <>iFixBaseProxy_OnOpenHudBeginFight() { }

	// RVA: 0x4F0D3B0 Offset: 0x4F0D3B0 VA: 0x4F0D3B0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4F0D3B4 Offset: 0x4F0D3B4 VA: 0x4F0D3B4
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4F0D3B8 Offset: 0x4F0D3B8 VA: 0x4F0D3B8
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F0D3BC Offset: 0x4F0D3BC VA: 0x4F0D3BC
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4F0D3C4 Offset: 0x4F0D3C4 VA: 0x4F0D3C4
	public bool <>iFixBaseProxy_IsNeedDirectionRuler() { }

	// RVA: 0x4F0D3CC Offset: 0x4F0D3CC VA: 0x4F0D3CC
	public bool <>iFixBaseProxy_ShowTeammateInfo() { }

	// RVA: 0x4F0D3D4 Offset: 0x4F0D3D4 VA: 0x4F0D3D4
	public bool <>iFixBaseProxy_ShowChatBtn() { }

	// RVA: 0x4F0D3DC Offset: 0x4F0D3DC VA: 0x4F0D3DC
	public bool <>iFixBaseProxy_ShowItemMarkBtn() { }

	// RVA: 0x4F0D3E4 Offset: 0x4F0D3E4 VA: 0x4F0D3E4
	public void <>iFixBaseProxy_OnLocalPlayerRevive() { }

	// RVA: 0x4F0D59C Offset: 0x4F0D59C VA: 0x4F0D59C
	public bool <>iFixBaseProxy_CanAutoPopShop() { }

	// RVA: 0x4F0D65C Offset: 0x4F0D65C VA: 0x4F0D65C
	public void <>iFixBaseProxy_OnGameVoiceHudCreated() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27718
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPDMGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F0C324 Offset: 0x4F0C324 VA: 0x4F0C324
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F0D664 Offset: 0x4F0D664 VA: 0x4F0D664 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F0D668 Offset: 0x4F0D668 VA: 0x4F0D668 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F0DC34 Offset: 0x4F0DC34 VA: 0x4F0DC34 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F0DC3C Offset: 0x4F0DC3C VA: 0x4F0DC3C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F0DC7C Offset: 0x4F0DC7C VA: 0x4F0DC7C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
