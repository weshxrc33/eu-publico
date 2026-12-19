// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UILobbySocialAreaSubGameLobbyLWScene : UIInGameScene // TypeDefIndex: 27709
{

	// Fields
	private UIHudFightClubMatchInfoController m_MatchInfoInfoCtrl; // 0x1160
	private UIHudFightClubRoundTransitionController m_RoundTransitionCtrl; // 0x1168

	// Methods

	// RVA: 0x4EFC844 Offset: 0x4EFC844 VA: 0x4EFC844 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4EFC90C Offset: 0x4EFC90C VA: 0x4EFC90C Slot: 69
	protected override Type GetMatchEndShowHUD() { }

	[IteratorStateMachine]
	// RVA: 0x4EFC9D4 Offset: 0x4EFC9D4 VA: 0x4EFC9D4 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4EFCAB0 Offset: 0x4EFCAB0 VA: 0x4EFCAB0 Slot: 23
	public override void RegisterGameEventHandler() { }

	// RVA: 0x4EFCD18 Offset: 0x4EFCD18 VA: 0x4EFCD18 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4EFCF80 Offset: 0x4EFCF80 VA: 0x4EFCF80 Slot: 71
	protected override bool ShowItemMarkBtn() { }

	// RVA: 0x4EFCFDC Offset: 0x4EFCFDC VA: 0x4EFCFDC Slot: 70
	protected override bool ShowChatBtn() { }

	// RVA: 0x4EFD038 Offset: 0x4EFD038 VA: 0x4EFD038
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x4EFD2DC Offset: 0x4EFD2DC VA: 0x4EFD2DC
	private void ShowRoundResult(UiHudShowCsroundresultContext ctx) { }

	// RVA: 0x4EFD46C Offset: 0x4EFD46C VA: 0x4EFD46C
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4EFD4F4 Offset: 0x4EFD4F4 VA: 0x4EFD4F4
	private IEnumerator <>n__0() { }

	// RVA: 0x4EFD4FC Offset: 0x4EFD4FC VA: 0x4EFD4FC
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4EFD504 Offset: 0x4EFD504 VA: 0x4EFD504
	public Type <>iFixBaseProxy_GetMatchEndShowHUD() { }

	// RVA: 0x4EFD50C Offset: 0x4EFD50C VA: 0x4EFD50C
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4EFD514 Offset: 0x4EFD514 VA: 0x4EFD514
	public void <>iFixBaseProxy_RegisterGameEventHandler() { }

	// RVA: 0x4EFD51C Offset: 0x4EFD51C VA: 0x4EFD51C
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4EFD524 Offset: 0x4EFD524 VA: 0x4EFD524
	public bool <>iFixBaseProxy_ShowItemMarkBtn() { }

	// RVA: 0x4EFD52C Offset: 0x4EFD52C VA: 0x4EFD52C
	public bool <>iFixBaseProxy_ShowChatBtn() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27708
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbySocialAreaSubGameLobbyLWScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4EFCA84 Offset: 0x4EFCA84 VA: 0x4EFCA84
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4EFD534 Offset: 0x4EFD534 VA: 0x4EFD534 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4EFD538 Offset: 0x4EFD538 VA: 0x4EFD538 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4EFDD04 Offset: 0x4EFDD04 VA: 0x4EFDD04 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4EFDD0C Offset: 0x4EFDD0C VA: 0x4EFDD0C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4EFDD4C Offset: 0x4EFDD4C VA: 0x4EFDD4C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
