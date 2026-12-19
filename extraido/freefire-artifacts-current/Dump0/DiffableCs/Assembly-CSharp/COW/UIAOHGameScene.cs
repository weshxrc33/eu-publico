// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIAOHGameScene : UITeamModeBaseGameScene // TypeDefIndex: 27604
{

	// Fields
	private UIHudAOHTeamScoreController m_UIHUDTeamScoreBoardController; // 0x1180
	private UIHudGameShowInfoController m_ShowInfoCtrl; // 0x1188
	private UIHudAOHLevelUpHintController m_LevelUpHint; // 0x1190

	// Methods

	// RVA: 0x4E7272C Offset: 0x4E7272C VA: 0x4E7272C Slot: 68
	protected override void OnOpenHudBeginFight() { }

	[IteratorStateMachine]
	// RVA: 0x4E727B4 Offset: 0x4E727B4 VA: 0x4E727B4 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4E72890 Offset: 0x4E72890 VA: 0x4E72890 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4E729DC Offset: 0x4E729DC VA: 0x4E729DC Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4E72B28 Offset: 0x4E72B28 VA: 0x4E72B28 Slot: 89
	protected override void ShowTeamScore() { }

	// RVA: 0x4E72C14 Offset: 0x4E72C14 VA: 0x4E72C14
	private void OnShowEscortInfo(UiHudShowEscortInfoContext ctx) { }

	// RVA: 0x4E72D7C Offset: 0x4E72D7C VA: 0x4E72D7C Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4E72E44 Offset: 0x4E72E44 VA: 0x4E72E44
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4E72E4C Offset: 0x4E72E4C VA: 0x4E72E4C
	private IEnumerator <>n__0() { }

	// RVA: 0x4E72E54 Offset: 0x4E72E54 VA: 0x4E72E54
	public void <>iFixBaseProxy_OnOpenHudBeginFight() { }

	// RVA: 0x4E72E5C Offset: 0x4E72E5C VA: 0x4E72E5C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4E72E64 Offset: 0x4E72E64 VA: 0x4E72E64
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4E72E6C Offset: 0x4E72E6C VA: 0x4E72E6C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4E72E74 Offset: 0x4E72E74 VA: 0x4E72E74
	public void <>iFixBaseProxy_ShowTeamScore() { }

	// RVA: 0x4E72E7C Offset: 0x4E72E7C VA: 0x4E72E7C
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27603
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAOHGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4E72864 Offset: 0x4E72864 VA: 0x4E72864
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4E72E84 Offset: 0x4E72E84 VA: 0x4E72E84 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4E72E88 Offset: 0x4E72E88 VA: 0x4E72E88 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4E73280 Offset: 0x4E73280 VA: 0x4E73280 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4E73288 Offset: 0x4E73288 VA: 0x4E73288 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4E732C8 Offset: 0x4E732C8 VA: 0x4E732C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
