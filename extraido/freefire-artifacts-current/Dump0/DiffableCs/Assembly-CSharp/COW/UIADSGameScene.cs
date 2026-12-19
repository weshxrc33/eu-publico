// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIADSGameScene : UITeamModeBaseGameScene // TypeDefIndex: 27602
{

	// Fields
	private UIHudADSpaceHintController m_HintController; // 0x1180
	private UIHudADSBonusCountdownController m_BonusCountdownController; // 0x1188
	private UIHudADSTeamScoreController m_UIHUDTeamScoreBoardController; // 0x1190
	private uint showBlackMaskDelayCall; // 0x1198

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4E7102C Offset: 0x4E7102C VA: 0x4E7102C Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4E71108 Offset: 0x4E71108 VA: 0x4E71108 Slot: 68
	protected override void OnOpenHudBeginFight() { }

	// RVA: 0x4E71190 Offset: 0x4E71190 VA: 0x4E71190 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4E713F8 Offset: 0x4E713F8 VA: 0x4E713F8 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E71660 Offset: 0x4E71660 VA: 0x4E71660 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4E71728 Offset: 0x4E71728 VA: 0x4E71728
	private void OnADSShowHint(int value) { }

	// RVA: 0x4E7181C Offset: 0x4E7181C VA: 0x4E7181C
	private void OnADSBonusCountdown(UiAdsShowBonusCountdownContext ctx) { }

	// RVA: 0x4E71998 Offset: 0x4E71998 VA: 0x4E71998
	private void OnSyncBlackMask(UiSyncBlackmaskContext ctx) { }

	// RVA: 0x4E71E0C Offset: 0x4E71E0C VA: 0x4E71E0C Slot: 89
	protected override void ShowTeamScore() { }

	// RVA: 0x4E71EF8 Offset: 0x4E71EF8 VA: 0x4E71EF8
	public void OnMatchEnd() { }

	// RVA: 0x4E721B0 Offset: 0x4E721B0 VA: 0x4E721B0
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4E721B8 Offset: 0x4E721B8 VA: 0x4E721B8
	private IEnumerator <>n__0() { }

	// RVA: 0x4E721C0 Offset: 0x4E721C0 VA: 0x4E721C0
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4E721C8 Offset: 0x4E721C8 VA: 0x4E721C8
	public void <>iFixBaseProxy_OnOpenHudBeginFight() { }

	// RVA: 0x4E721D0 Offset: 0x4E721D0 VA: 0x4E721D0
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4E721D8 Offset: 0x4E721D8 VA: 0x4E721D8
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4E721E0 Offset: 0x4E721E0 VA: 0x4E721E0
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4E721E8 Offset: 0x4E721E8 VA: 0x4E721E8
	public void <>iFixBaseProxy_ShowTeamScore() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 27600
{

	// Fields
	public Player localPlayer; // 0x10
	public UIADSGameScene <>4__this; // 0x18

	// Methods

	// RVA: 0x4E71E04 Offset: 0x4E71E04 VA: 0x4E71E04
	public void .ctor() { }

	// RVA: 0x4E721F0 Offset: 0x4E721F0 VA: 0x4E721F0
	internal void <OnSyncBlackMask>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27601
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIADSGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4E710DC Offset: 0x4E710DC VA: 0x4E710DC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4E722BC Offset: 0x4E722BC VA: 0x4E722BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4E722C0 Offset: 0x4E722C0 VA: 0x4E722C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4E726DC Offset: 0x4E726DC VA: 0x4E726DC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4E726E4 Offset: 0x4E726E4 VA: 0x4E726E4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4E72724 Offset: 0x4E72724 VA: 0x4E72724 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
