// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UITKGameScene : UIInGameScene // TypeDefIndex: 27738
{

	// Fields
	private UIHudTKScoreInfoController m_UIHudTKScoreInfoController; // 0x1160
	private UIHudTKProgressBarController m_UIHudTKProgressBarController; // 0x1168

	// Methods

	[IteratorStateMachine]
	// RVA: 0x4F19058 Offset: 0x4F19058 VA: 0x4F19058 Slot: 30
	protected override IEnumerator OpenCommonHud() { }

	// RVA: 0x4F19134 Offset: 0x4F19134 VA: 0x4F19134 Slot: 66
	protected override void OnOpenHudInPregame() { }

	// RVA: 0x4F193FC Offset: 0x4F193FC VA: 0x4F193FC Slot: 68
	protected override void OnOpenHudBeginFight() { }

	// RVA: 0x4F194A8 Offset: 0x4F194A8 VA: 0x4F194A8 Slot: 35
	protected override Type GetMatchResultType() { }

	// RVA: 0x4F19570 Offset: 0x4F19570 VA: 0x4F19570
	public void .ctor() { }

	[DebuggerHidden]
	[CompilerGenerated]
	// RVA: 0x4F195F8 Offset: 0x4F195F8 VA: 0x4F195F8
	private IEnumerator <>n__0() { }

	[CompilerGenerated]
	// RVA: 0x4F19600 Offset: 0x4F19600 VA: 0x4F19600
	private void <OnOpenHudInPregame>b__3_0() { }

	// RVA: 0x4F196DC Offset: 0x4F196DC VA: 0x4F196DC
	public IEnumerator <>iFixBaseProxy_OpenCommonHud() { }

	// RVA: 0x4F196E4 Offset: 0x4F196E4 VA: 0x4F196E4
	public void <>iFixBaseProxy_OnOpenHudInPregame() { }

	// RVA: 0x4F196EC Offset: 0x4F196EC VA: 0x4F196EC
	public void <>iFixBaseProxy_OnOpenHudBeginFight() { }

	// RVA: 0x4F196F4 Offset: 0x4F196F4 VA: 0x4F196F4
	public Type <>iFixBaseProxy_GetMatchResultType() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OpenCommonHud>d__2 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 27737
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITKGameScene <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4F19108 Offset: 0x4F19108 VA: 0x4F19108
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4F196FC Offset: 0x4F196FC VA: 0x4F196FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4F19700 Offset: 0x4F19700 VA: 0x4F19700 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4F199EC Offset: 0x4F199EC VA: 0x4F199EC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4F199F4 Offset: 0x4F199F4 VA: 0x4F199F4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4F19A34 Offset: 0x4F19A34 VA: 0x4F19A34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
