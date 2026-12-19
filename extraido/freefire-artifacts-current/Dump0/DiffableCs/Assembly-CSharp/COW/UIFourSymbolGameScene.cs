// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIFourSymbolGameScene : UIInGameScene // TypeDefIndex: 27657
{

	// Fields
	private UIHUDHEXBRReviveCountdownController m_HEXBRReviveCountdownCtrl; // 0x1160
	private UIHudGB_GPGulagTimeController m_HEXBRPlayerReviveLastSecondsCtrl; // 0x1168

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4ECA7D4 Offset: 0x4ECA7D4 VA: 0x4ECA7D4 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4ECA8B0 Offset: 0x4ECA8B0 VA: 0x4ECA8B0 Slot: 13
	protected override void OnDestory() { }

	// RVA: 0x4ECA93C Offset: 0x4ECA93C VA: 0x4ECA93C
	public void ShowHEXBRAreaReviveCountdown(float leftTimeSec) { }

	// RVA: 0x4ECAA70 Offset: 0x4ECAA70 VA: 0x4ECAA70
	private UIHUDHEXBRReviveCountdownController GetOrCreateHEXBRReviveCountdownController() { }

	// RVA: 0x4ECAC84 Offset: 0x4ECAC84 VA: 0x4ECAC84
	public bool ShowHEXBRPlayerReviveLastSeconds(float leftTimeSec) { }

	// RVA: 0x4ECAF78 Offset: 0x4ECAF78 VA: 0x4ECAF78
	public void HideHEXBRPlayerReviveLastSeconds() { }

	// RVA: 0x4ECB048 Offset: 0x4ECB048 VA: 0x4ECB048 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4ECB160 Offset: 0x4ECB160 VA: 0x4ECB160 Slot: 83
	protected override Type BRScoreBoardType() { }

	// RVA: 0x4ECB278 Offset: 0x4ECB278 VA: 0x4ECB278 Slot: 44
	protected override void ReInitAndShowLeaderboard() { }

	// RVA: 0x4ECB3E8 Offset: 0x4ECB3E8 VA: 0x4ECB3E8
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4ECB470 Offset: 0x4ECB470 VA: 0x4ECB470
	private IEnumerator <>n__0() { }

	// RVA: 0x4ECB478 Offset: 0x4ECB478 VA: 0x4ECB478
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4ECB480 Offset: 0x4ECB480 VA: 0x4ECB480
	public void <>iFixBaseProxy_OnDestory() { }

	// RVA: 0x4ECB488 Offset: 0x4ECB488 VA: 0x4ECB488
	public Type <>iFixBaseProxy_GetMatchResultType() { }

	// RVA: 0x4ECB490 Offset: 0x4ECB490 VA: 0x4ECB490
	public Type <>iFixBaseProxy_BRScoreBoardType() { }

	// RVA: 0x4ECB498 Offset: 0x4ECB498 VA: 0x4ECB498
	public void <>iFixBaseProxy_ReInitAndShowLeaderboard() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__2 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27656
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFourSymbolGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4ECA884 Offset: 0x4ECA884 VA: 0x4ECA884
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4ECB4A0 Offset: 0x4ECB4A0 VA: 0x4ECB4A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4ECB4A4 Offset: 0x4ECB4A4 VA: 0x4ECB4A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4ECB5F8 Offset: 0x4ECB5F8 VA: 0x4ECB5F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4ECB600 Offset: 0x4ECB600 VA: 0x4ECB600 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4ECB640 Offset: 0x4ECB640 VA: 0x4ECB640 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
